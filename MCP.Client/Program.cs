using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Client;
using System.Diagnostics;
using System.Runtime.CompilerServices;


var builder = Host.CreateApplicationBuilder(args);


builder.Configuration
    .AddEnvironmentVariables()
    .AddUserSecrets<Program>();

var (command, arguments) = GetCommandAndArguments(args);

var clientTransport = new StdioClientTransport(new()
{
    Name = "Demo MCP Server",
    Command = command,
    Arguments = arguments,
});

await using var mcpClient = await McpClientFactory.CreateAsync(clientTransport);

var tools = await mcpClient.ListToolsAsync();


foreach (var tool in tools)
{
    Console.WriteLine($"Connected to server with tools: {tool.Name}");
}

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("MCP Client Started!");
Console.ResetColor();

PromptForInput();

while (Console.ReadLine() is string query && !"exit".Equals(query, StringComparison.OrdinalIgnoreCase))
{
    if (string.IsNullOrWhiteSpace(query))
    {
        PromptForInput();
        continue;
    }

    var selectedTool = tools.FirstOrDefault(t =>
        string.Equals(t.Name, query, StringComparison.OrdinalIgnoreCase));

    if (selectedTool is null)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Tool '{query}' not found.");
        Console.ResetColor();
        PromptForInput();
        continue;
    }

    var schema = selectedTool.ProtocolTool.InputSchema;

    if (schema.TryGetProperty("properties", out var properties))
    {
        var toolArguments = new Dictionary<string, object>();

        var required = new HashSet<string>();

        if (schema.TryGetProperty("required", out var requiredJson))
        {
            foreach (var r in requiredJson.EnumerateArray())
            {
                required.Add(r.GetString()!);
            }
        }

        foreach (var prop in properties.EnumerateObject())
        {
            var propName = prop.Name;
            var propType = prop.Value.GetProperty("type").GetString();
            var isRequired = required.Contains(propName);

            Console.Write($"{propName} ({propType}){(isRequired ? " [required]" : "")}: ");
            var input = Console.ReadLine();

            toolArguments[propName] = input ?? "";
        }

        var result = await mcpClient.CallToolAsync(selectedTool.Name, toolArguments);

     

        // 🖨️ Print the result
        foreach (var content in result.Content)
        {
            Console.WriteLine($"{content.Type}: {content.Annotations}");
        }
    }


    Console.WriteLine();

    PromptForInput();
}

static void PromptForInput()
{
    Console.WriteLine("Enter a command (or 'exit' to quit):");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("> ");
    Console.ResetColor();
}


static (string command, string[] arguments) GetCommandAndArguments(string[] args)
{
    return args switch
    {
    [var script] when script.EndsWith(".py") => ("python", args),
    [var script] when script.EndsWith(".js") => ("node", args),
    [var script] when Directory.Exists(script) || (File.Exists(script) && script.EndsWith(".csproj")) => ("dotnet", ["run", "--project", script]),
        _ => ("dotnet", ["run", "--project", Path.Combine(GetCurrentSourceDirectory(), "../MCP.Server")])
    };
}

static string GetCurrentSourceDirectory([CallerFilePath] string? currentFile = null)
{
    Debug.Assert(!string.IsNullOrWhiteSpace(currentFile));
    return Path.GetDirectoryName(currentFile) ?? throw new InvalidOperationException("Unable to determine source directory.");
}

