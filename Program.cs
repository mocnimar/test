using System.Collections.Concurrent;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocument();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUi();
}

// In-memory store
var items = new ConcurrentDictionary<int, Item>();
var idCounter = 0;

// Health / root
app.MapGet("/", () => Results.Ok(new { message = "Hello from minimal REST API (.NET 8)" }));

// CRUD endpoints
app.MapGet("/items", () => Results.Ok(items.Values));

app.MapGet("/items/{id:int}", (int id) =>
    items.TryGetValue(id, out var item) ? Results.Ok(item) : Results.NotFound()
);

app.MapPost("/items", (ItemCreateDto dto) =>
{
    var id = Interlocked.Increment(ref idCounter);
    var item = new Item(id, dto.Name, dto.Description);
    items[id] = item;
    return Results.Created($"/items/{id}", item);
});

app.MapPut("/items/{id:int}", (int id, ItemCreateDto dto) =>
{
    if (!items.ContainsKey(id))
        return Results.NotFound();

    var updated = new Item(id, dto.Name, dto.Description);
    items[id] = updated;
    return Results.NoContent();
});

app.MapDelete("/items/{id:int}", (int id) =>
    items.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound()
);

app.Run();

record Item(int Id, string Name, string? Description);
record ItemCreateDto(string Name, string? Description);

