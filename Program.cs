using Microsoft.AspNetCore.StaticFiles;
using System.IO;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Ruta del recurso compartido montado
const string sharePath = "/mnt/compartido";

// Servir archivos estáticos
app.UseStaticFiles();

// Endpoint raíz: servir index.html
app.MapGet("/", () => Results.Redirect("/index.html"));

// Método POST para guardar texto
app.MapPost("/save-text", async (HttpRequest request) => 
{
    try
    {
        var form = await request.ReadFormAsync();
        string filename = form["filename"];
        string content = form["content"];
        
        if (string.IsNullOrEmpty(filename) || string.IsNullOrEmpty(content))
            return Results.BadRequest("Nombre de archivo y contenido son requeridos");
        
        if (!Directory.Exists(sharePath))
            return Results.Problem("Error: El recurso SMB no está montado");
        
        var filePath = Path.Combine(sharePath, filename);
        
        // Actualización clave: Agregar contenido al final del archivo
        await File.AppendAllTextAsync(filePath, content + Environment.NewLine); // Usar AppendAllTextAsync
        
        return Results.Ok($"Texto actualizado en {filename}");
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error: {ex.Message}");
    }
});

// Método GET para leer texto
app.MapGet("/read-text/{filename}", async (string filename) =>
{
    try
    {
        var filePath = Path.Combine(sharePath, filename);
        
        // Verificar que el recurso compartido está montado
        if (!Directory.Exists(sharePath))
            return Results.Problem("Error: El recurso SMB no está montado");
        
        if (!File.Exists(filePath))
            return Results.NotFound("Archivo no encontrado");
        
        // Leer contenido del archivo
        string content = await File.ReadAllTextAsync(filePath);
        return Results.Text(content, "text/plain");
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error: {ex.Message}");
    }
});

app.Run();