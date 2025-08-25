# MyFirstCopilot

A modular .NET 9.0 application demonstrating plugin-based architecture with Semantic Kernel, Dapper, and OpenAI integration.

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Usage](#usage)
- [Plugins](#plugins)
- [Contributing](#contributing)
- [License](#license)

## Overview

**MyFirstCopilot** is a .NET 9.0 application thatages [Semantic Kernel](https://github.com/microsoft/semantic-kernel) for prompt engineering, [Dapper](https://github.com/DapperLib/Dapper) for data access, and OpenAI for natural language processing. It supports both native and semantic plugins for extensibility.

## Features

- Plugin-based architecture (Native and Semantic plugins)
- Semantic Kernel integration for prompt templates
- Dapper-based SQL data access
- OpenAI-powered natural language to SQL translation
- Extensible and modular codebase

## Project Structure

```
MyFirstCopilot.csproj
MyFirstCopilot.sln
Program.cs
Entities/
  LocationInfo.cs
  SpaceStationInfo.cs
Infra/
  DapperConnectionProvider.cs
Plugins/
  Native/
    BrowserPlugin.cs
    SpaceStationPlugin.cs
    SqlPlugin.cs
  Semantic/
    nl2tsqlTranslator.prompt.yaml
bin/
obj/
```

## Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- An OpenAI API key (for OpenAI features)
- SQL Server (for database features)

### Build and Run

```sh
dotnet build
dotnet run
```

## Configuration

- User secrets are supported for sensitive configuration (see `UserSecretsId` in [MyFirstCopilot.csproj](MyFirstCopilot.csproj)).
- Database connection strings and API keys should be set in `appsettings.json` or user secrets.

## Usage

1. Clone the repository.
2. Configure your environment (API keys, connection strings).
3. Build and run the application.
4. Use the CLI or UI (if available) to interact with plugins.

## Plugins

### Native Plugins

- [`Plugins/Native/BrowserPlugin.cs`](Plugins/Native/BrowserPlugin.cs): Provides browser automation features.
- [`Plugins/Native/SpaceStationPlugin.cs`](Plugins/Native/SpaceStationPlugin.cs): Handles space station data.
- [`Plugins/Native/SqlPlugin.cs`](Plugins/Native/SqlPlugin.cs): Executes SQL queries using Dapper.

### Semantic Plugins

- [`Plugins/Semantic/nl2tsqlTranslator.prompt.yaml`](Plugins/Semantic/nl2tsqlTranslator.prompt.yaml): Converts natural language requests to T-SQL using prompt templates.


