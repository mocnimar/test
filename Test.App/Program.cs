using System.Collections.Concurrent;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Test;


var builder = WebApplication.CreateBuilder(args);
Startup startup = new();
var app = startup.ConfigureServices(builder);

startup.Configure(app);

await app.RunAsync();

