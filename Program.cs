using Microsoft.AspNetCore.StaticFiles;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<AzureBlobService>();
builder.Services.AddSingleton<AzureDocumentIntelligenceService>();


var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


// Permitir arquivos estáticos (HTML)
app.UseStaticFiles();


#region ENDPOINTS API

// ===============================
// Upload mockado para Azure Blob
// ===============================
app.MapPost("/uploadFileAzureBlob",
    async (IFormFile file, AzureBlobService blobService) =>
{
    if (file == null || file.Length == 0)
        return Results.BadRequest(new { message = "Imagem não informada." });

    if (!file.ContentType.StartsWith("image/"))
        return Results.BadRequest(new { message = "O arquivo deve ser uma imagem." });

    var blobUrl = await blobService.UploadAsync(file);

    return Results.Ok(new
    {
        fileName = file.FileName,
        blobUrl
    });
})
.DisableAntiforgery(); // Desabilitar antiforgery para simplificar o exemplo


// ===============================
// Validação mockada
// ===============================
app.MapPost("/validateDocumentAzure",
    async (DocumentValidationRequest request,
           AzureDocumentIntelligenceService documentService) =>
{
    if (string.IsNullOrWhiteSpace(request.BlobUrl))
        return Results.BadRequest(new { message = "BlobUrl é obrigatório." });

    var result = await documentService.AnalyzeCreditCardAsync(request.BlobUrl);

    return Results.Ok(result);
})
.DisableAntiforgery();





#endregion

// ===============================
// Root → Interface Web
// ===============================
app.MapGet("/", async context =>
{
    context.Response.ContentType = "text/html";
    await context.Response.SendFileAsync("wwwroot/index.html");
});

app.Run();