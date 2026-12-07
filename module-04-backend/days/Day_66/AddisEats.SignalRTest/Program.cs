using Microsoft.AspNetCore.SignalR.Client;
using System.Text.Json;

Console.WriteLine("Enter API URL:");
var apiUrl = Console.ReadLine();

if(string.IsNullOrWhiteSpace(apiUrl))
{
    Console.WriteLine("API URL cannot be empty.");
    return;
}

Console.WriteLine("Enter your JWT token:");
var token = Console.ReadLine();

if (string.IsNullOrWhiteSpace(token))
{
    Console.WriteLine("JWT token cannot be empty.");
    return;
}

Console.WriteLine("Enter Order ID:");
var orderIdText = Console.ReadLine();

if (!int.TryParse(orderIdText, out var orderId))
{
    Console.WriteLine("Invalid Order ID.");
    return;
}

var connection = new HubConnectionBuilder()
    .WithUrl($"{apiUrl.Trim('/')}/hubs/orders", options =>
    {
        options.AccessTokenProvider = () => Task.FromResult<string?>(token);
    })
    .WithAutomaticReconnect()
    .Build();

connection.On<JsonElement>("OrderStatusChanged", update =>
{
    var receivedOrderId = update.GetProperty("orderId").GetInt32();
    var status = update.GetProperty("status").GetString();

    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine("LIVE ORDER STATUS UPDATE RECEIVED");
    Console.WriteLine($"Order ID: {receivedOrderId}");
    Console.WriteLine($"New Status: {status}");
    Console.WriteLine("=============================");
});

connection.Reconnecting += async connectionId =>
{
    Console.WriteLine("Connection lost. Attempting to reconnect...");
    await connection.InvokeAsync("Watch", orderId);
    Console.WriteLine($"Watch Order: {orderId} again");
};

try
{
    Console.WriteLine("Connecting to AddisEats...");
    await connection.StartAsync();
    Console.WriteLine("Connected Successfully!");

    await connection.InvokeAsync("Watch", orderId);
    Console.WriteLine($"Now Watching Order: {orderId}.");
    Console.WriteLine("Waiting for updates...");
    Console.WriteLine("Press Enter to Stop.");

    Console.ReadLine();
    await connection.StopAsync();
}
catch (Exception ex)
{
    Console.WriteLine($"Conection Error: {ex.Message}");
}
finally
{
    await connection.DisposeAsync();
}