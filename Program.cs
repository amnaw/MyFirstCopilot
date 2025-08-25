using Azure.AI.OpenAI;
using Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using MyFirstCopilot.Plugins.Native;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.Extensions.DependencyInjection;
using MyFirstCopilot.Infra;
using System.Reflection;
using Microsoft.SemanticKernel.PromptTemplates.Handlebars;
// Loading configuration

IConfigurationRoot config = new ConfigurationBuilder()
.AddUserSecrets<Program>()
.Build();


// Create a kernel instance and 
// configure Azure OpenAI for the chat completion service

IKernelBuilder builder = Kernel.CreateBuilder();

// register the plugins
builder.Plugins.AddFromType<SpaceStationPlugin>();
builder.Plugins.AddFromType<BrowserPlugin>();
builder.Plugins.AddFromType<SqlPlugin>();

builder.Services.AddAzureOpenAIChatCompletion(
endpoint: config["AzureOpenAI:Endpoint"]!,
apiKey: config["AzureOpenAI:AzureKeyCredential"]!,
deploymentName: config["AzureOpenAI:DeploymentName"]!);


//Register the DapperConnectionProvider in the IServiceCollection of the IKernelBuilder as well as the configuration.
builder.Services.AddSingleton<DapperConnectionProvider>();
builder.Services.AddSingleton<IConfiguration>(config);

Kernel kernel = builder.Build();


// Load prompt from YAML
var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("MyFirstCopilot.Plugins.Semantic.nl2tsqlTranslator.prompt.yaml")!;

using StreamReader reader = new(stream);

KernelFunction nl2TsqlTranslator = kernel.CreateFunctionFromPromptYaml(
    reader.ReadToEnd(),
    promptTemplateFactory: new HandlebarsPromptTemplateFactory()
);


// Create chat history
ChatHistory history = [];
history.AddSystemMessage("You are a helpfull assitant");


// Retrieve the chat completion service from the kernel
IChatCompletionService chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();


// Enable auto function calling
OpenAIPromptExecutionSettings openAIPromptExecutionSettings = new()
{
    ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
};


//// Start the conversation
while (true)
{
    // Get user input
    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("User > ");
    history.AddUserMessage(Console.ReadLine()!);

    // Get the response from the AI
    var result = chatCompletionService.GetStreamingChatMessageContentsAsync(history, kernel: kernel, executionSettings: openAIPromptExecutionSettings);

    // Stream the results
    string fullMessage = "";
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("Assistant > ");

    await foreach (var content in result)
    {
        Console.Write(content.Content);
        fullMessage += content.Content;
    }
    Console.WriteLine();
    // Add the message from the agent to the chat history
    history.AddAssistantMessage(fullMessage);
}