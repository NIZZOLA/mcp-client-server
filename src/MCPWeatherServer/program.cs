using McpWeatherServer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Adiciona suporte à leitura de configurações dos arquivos appsettings.json e appsettings.Development.json
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.Development.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AddHttpClient();
// Injeta IConfiguration para ser usado nas dependências
builder.Services.AddSingleton<WeatherTools>();

// 1. Register the MCP server in the service container
builder.Services.AddMcpServer()
    .WithStdioServerTransport() // Use Stdio transport for the MCP server
    .WithHttpTransport()           // Use HTTP transport for the MCP server
    .WithToolsFromAssembly();      // Automatically discoer and register MCP tools from this assembly

builder.WebHost.UseUrls("http://localhost:5000");

var app = builder.Build();

// 2. Map root route to a welcome message
app.MapGet("/", () => "Welcome to .NET MCP Server !!");
// 3. Map the "/mcp" endpoint to the MCP server
app.MapMcp("/mcp");
// 4. Start the server
app.Run();

Console.WriteLine("Finish MCP Server");