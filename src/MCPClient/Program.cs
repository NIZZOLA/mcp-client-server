using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Microsoft.Extensions.Configuration;
using Azure;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
    .Build();

string openaiUrl = configuration["AzureOpenAi:Url"] ?? "";
string openaiKey = configuration["AzureOpenAi:Key"] ?? "";
string mcpServerUrl = configuration["MCPServer:Url"] ?? "http://localhost:5000/mcp";

//local
/*
var clientTransport = new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "RetailMCPS",
    Command = "dotnet",
    Arguments = new[] { "run", "--project", @"..\Ciandt.Retail.MCP" }
});
*/

var clientTransport = new SseClientTransport(
    new SseClientTransportOptions
    {
        Name = "MCPServer",
        Endpoint = new Uri(mcpServerUrl)
    });

var mcpClient = await McpClientFactory.CreateAsync(clientTransport);

// Get available functions.
IList<McpClientTool> tools = await mcpClient.ListToolsAsync();

// Print the list of tools available from the server.
foreach (var tool in tools)
{
    Console.WriteLine($"Name: {tool.Name}");
    Console.WriteLine($"Descripton: {tool.Description}");
    Console.WriteLine($"Schema: {tool.JsonSchema}");
    Console.WriteLine(new string('-', 30));
}

// Create an IChatClient using Azure OpenAI.
IChatClient client =
    new ChatClientBuilder(
        new AzureOpenAIClient(new Uri(openaiUrl),
        new AzureKeyCredential(openaiKey))
        .GetChatClient("gpt-4o").AsIChatClient())
    .UseFunctionInvocation()
    .Build();

// Conversational loop that can utilize the tools via prompts.
List<ChatMessage> messages = [];
while (true)
{
    Console.Write("Digite o nome da cidade:");
    var question = Console.ReadLine()?.Trim();
    messages.Add(new(ChatRole.User, $"Qual a temperatura em:{question}"));

    List<ChatResponseUpdate> updates = [];
    await foreach (ChatResponseUpdate update in client
        .GetStreamingResponseAsync(messages, new() { Tools = [.. tools] }))
    {
        Console.Write(update);
        updates.Add(update);
    }
    Console.WriteLine();

    messages.AddMessages(updates);
}
