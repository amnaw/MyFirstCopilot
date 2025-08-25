using Microsoft.SemanticKernel;
using System.ComponentModel;
using System.Diagnostics;
namespace MyFirstCopilot.Plugins.Native;
internal class BrowserPlugin
{
  [KernelFunction, Description("Given a specific url, this function will open a browser window displaying the actual URL")]
  public string OpenBrowser([Description("The url that should be opened in the browser")] string url)
  {
    try
    {
      // Use the default browser's executable to open the URL
      Process.Start(new ProcessStartInfo
      {
        FileName = url,
        UseShellExecute = true // Necessary for .NET Core and .NET 5/6+
      });
      return "Browser should have opened";
    }
    catch (Exception ex)
    {
      return $"An error occurred: {ex.Message}";
    }
  }
}
