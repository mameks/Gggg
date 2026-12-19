using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5000");
builder.Services.AddHttpClient();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/api/chat", async (
    HttpContext context,
    IHttpClientFactory factory) =>
{
    using var client = factory.CreateClient();
    using var request = new HttpRequestMessage(
        HttpMethod.Post,
        "http://localhost:11434/api/chat");

    request.Content = new StreamContent(context.Request.Body);
    request.Content.Headers.ContentType =
        new MediaTypeHeaderValue("application/json");

    try
    {
        using var response = await client.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();

        return Results.Content(
            body,
            response.Content.Headers.ContentType?.ToString()
                ?? "application/json",
            statusCode: (int)response.StatusCode);
    }
    catch (HttpRequestException)
    {
        return Results.Problem(
            "Ollama недоступна. Запусти Ollama и проверь подключение.");
    }
});

app.Run();
