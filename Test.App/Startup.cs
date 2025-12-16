
using System.Collections.Concurrent;
using Test.App;

namespace Test
{
    public partial class Startup
    {

        record ItemCreateDto(string Name, string? Description);


        public WebApplication ConfigureServices(WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<Repo>();

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerDocument(config =>
            {
                config.Title = "Test";
                config.Version = "v1";
            });

            return builder.Build();

        }
        public void Configure(WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerUi();
            }

            app.MapGet("/", () => Results.Ok(new { message = "Hello from minimal REST API (.NET 8)" }));

            app.MapGet("/items", (Repo repo) => Results.Ok(repo.GetItems()));

            app.MapGet("/items/{id:int}", (int id, Repo repo) =>
                repo.GetItem(id) is Item item ? Results.Ok(item) : Results.NotFound()
            );

            app.MapPost("/items", (ItemCreateDto dto, Repo repo) =>
            {
                var item = repo.AddItem(dto.Name, dto.Description);
                return Results.Created($"/items/{item.Id}", item);
            });

            app.MapPut("/items/{id:int}", (int id, ItemCreateDto dto, Repo repo) =>
            {
                var updated = repo.UpdateItem(id, dto.Name, dto.Description);
                return updated is Item item ? Results.Ok(item) : Results.NotFound();
            });

            app.MapDelete("/items/{id:int}", (int id, Repo repo) =>
                repo.DeleteItem(id) ? Results.NoContent() : Results.NotFound()
            );
        }
    }
}
