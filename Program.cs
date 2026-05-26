using Microsoft.EntityFrameworkCore;
using biblioteca.EndPoint;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<biblioteca.BibliotecaContext>();

builder.Services.AddAuthorization();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Biblioteca API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapUsuarioEndpoints();
app.MapLivroEndpoints();
app.MapAutorEndpoints();
app.MapCategoriaEndpoints();
app.MapEmprestimoEndpoints();

app.Run();