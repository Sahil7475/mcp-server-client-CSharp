using MCP.Client.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;


var builder = Host.CreateApplicationBuilder(args);


builder.Configuration
    .AddEnvironmentVariables()
    .AddUserSecrets<Program>();

var (command, arguments) = GetCommandAndArguments(args);

//var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

//var gemini = new GeminiPromptHandler(apiKey!);

//var samplingCapability = new SamplingCapability
//{
//    SamplingHandler = async (request, progress, ct) =>
//    {
//        var texts = new List<string>();

//        foreach (var message in request?.Messages ?? [])
//        {
//            if (message.Content is TextContentBlock textContent)
//            {
//                Console.WriteLine($"\n📩 Server prompt: {textContent.Text}");

//                // Stub JSON — replace with AI-generated response if needed
//                var generated = """
//                {
//                  "name": "Jane Doe",
//                  "email": "jane.doe@example.com",
//                  "address": "42 Galaxy Way, Andromeda",
//                  "phone": "+1-555-0123"
//                }
//                """;

//                texts.Add(generated);
//            }
//        }

//        return new CreateMessageResult
//        {
//            Role = Role.User,
//            Model = "gemini-2.0-flash",
//            StopReason = "endTurn",
//            Content = new TextContentBlock
//            {
//                Type = "text",
//                Text = string.Join("\n", texts)
//            }
//        };
//    }
//};

//var options = new McpClientOptions
//{
//    Capabilities = new ClientCapabilities
//    {
//        Sampling = samplingCapability
//    }
//};

var clientTransport = new StdioClientTransport(new()
{
    Name = "Demo MCP Server",
    Command = command,
    Arguments = arguments,
});

await using var mcpClient = await McpClientFactory.CreateAsync(clientTransport);


var tools = await mcpClient.ListToolsAsync();
var resources = await mcpClient.ListResourcesAsync();
var resourceTemplates = await mcpClient.ListResourceTemplatesAsync();
var prompts = await mcpClient.ListPromptsAsync();

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("MCP Client Started!");
Console.ResetColor();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("What do you want to access?");
    Console.WriteLine("1. Tools");
    Console.WriteLine("2. Resources");
    Console.WriteLine("3. Resource Templates");
    Console.WriteLine("4. Prompts");
    Console.WriteLine("Type 'exit' to quit.");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("> ");
    Console.ResetColor();

    var choice = Console.ReadLine()?.Trim().ToLower();

    if (choice == "exit") break;

    if (choice == "1" || choice == "tools")
    {
        Console.WriteLine("\nAvailable Tools:");
        foreach (var tool in tools)
        {
            Console.WriteLine($"- {tool.Name} → {tool.Description}");
        }

        Console.Write("\nEnter tool name to execute: ");
        var toolName = Console.ReadLine();

        var selectedTool = tools.FirstOrDefault(t =>
            string.Equals(t.Name, toolName, StringComparison.OrdinalIgnoreCase));

        if (selectedTool == null)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Tool '{toolName}' not found.");
            Console.ResetColor();
            continue;
        }

        var schema = selectedTool.ProtocolTool.InputSchema;
        var toolArguments = new Dictionary<string, object>();
        var required = new HashSet<string>();

        if (schema.TryGetProperty("required", out var requiredJson))
        {
            foreach (var r in requiredJson.EnumerateArray())
                required.Add(r.GetString()!);
        }

        if (schema.TryGetProperty("properties", out var properties))
        {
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
            var output = result.Content.FirstOrDefault() as TextContentBlock;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nResult:\n" + (output?.Text ?? "[No content returned]"));
            Console.ResetColor();
        }
    }
    else if (choice == "2" || choice == "resources")
    {
        Console.WriteLine("\nAvailable Resources:");

        foreach (var resource in resources)
        {
            Console.WriteLine($"-{resource.Uri} -> {resource.Name} → {resource.Description}");
        }

        Console.Write("\nEnter resource name to read: ");

        var resourceName = Console.ReadLine();

        var selectedResource = resources.FirstOrDefault(r =>
            string.Equals(r.Name, resourceName, StringComparison.OrdinalIgnoreCase));

        if (selectedResource == null)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Resource '{resourceName}' not found.");
            Console.ResetColor();
            continue;
        }

        var result = await mcpClient.ReadResourceAsync(selectedResource.Uri.ToString());
        var content = result.Contents.FirstOrDefault();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nResource Content (MIME: {content?.MimeType}):\n");


        switch (content)
        {
            case TextResourceContents text:
                Console.WriteLine(text.Text);
                break;

            case BlobResourceContents blob:
                Console.WriteLine($"Blob Data (base64 or string): {blob.Blob}");
                break;

            default:
                Console.WriteLine("⚠️ Unsupported or empty content.");
                break;
        }

        Console.ResetColor();
    }
    else if (choice == "3" || choice == "resourcestemplates")
    {
        Console.WriteLine("\nAvailable Resources:");

        foreach (var resource in resourceTemplates)
        {
            Console.WriteLine($"-{resource.UriTemplate} -> {resource.Name} → {resource.Description}");
        }

        Console.Write("\nEnter resource name to read: ");


        var resourceName = Console.ReadLine();

        var selectedResource = resourceTemplates.FirstOrDefault(r =>
            string.Equals(r.Name, resourceName, StringComparison.OrdinalIgnoreCase));

        if (selectedResource == null)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Resource '{resourceName}' not found.");
            Console.ResetColor();
            continue;
        }

        var finalUri = selectedResource.UriTemplate.ToString();

        var matches = Regex.Matches(finalUri, @"{([^}]+)}");

        foreach (Match match in matches)
        {
            var paramName = match.Groups[1].Value;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"Enter value for {paramName}: ");
            Console.ResetColor();

            var inputValue = Console.ReadLine();
            finalUri = finalUri.Replace(match.Value, inputValue ?? string.Empty);
        }

        var result = await mcpClient.ReadResourceAsync(finalUri);
        var content = result.Contents.FirstOrDefault();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nResource Content (MIME: {content?.MimeType}):\n");


        switch (content)
        {
            case TextResourceContents text:
                Console.WriteLine(text.Text);
                break;

            case BlobResourceContents blob:
                Console.WriteLine($"Blob Data (base64 or string): {blob.Blob}");
                break;

            default:
                Console.WriteLine("⚠️ Unsupported or empty content.");
                break;
        }

        Console.ResetColor();

    }
    else if (choice == "4" || choice == "prompts")
    {
        Console.WriteLine("\nAvailable Prompts:");

        foreach (var prompt in prompts)
        {
            Console.WriteLine($"-{prompt.Name} → {prompt.Description}");
        }

        Console.Write("\nEnter prompt name: ");

        var promptName = Console.ReadLine();

        var selectedPrompt = prompts.FirstOrDefault(r =>
         string.Equals(r.Name, promptName, StringComparison.OrdinalIgnoreCase));

        if (selectedPrompt == null)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Prompt '{promptName}' not found.");
            Console.ResetColor();
            continue;
        }

        var promptToGet = selectedPrompt.Name;

        var promptArguments = new Dictionary<string, object>();

        if (selectedPrompt.ProtocolPrompt.Arguments?.Any() == true)
        {
            foreach (var param in selectedPrompt.ProtocolPrompt.Arguments)
            {
                Console.Write($"Enter value for {param.Name} ({param.Description}): ");
                var value = Console.ReadLine();
                promptArguments[param.Name] = value!;
            }
        }

        var result = await mcpClient.GetPromptAsync(promptToGet,promptArguments);

        var content = result.Messages.FirstOrDefault();

        switch (content.Content)
        {
            case TextContentBlock text:
                Console.WriteLine(text.Text);
                break;
        }

    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Invalid choice. Please type '1' for Tools or '2' for Resources.");
        Console.ResetColor();
    }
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

