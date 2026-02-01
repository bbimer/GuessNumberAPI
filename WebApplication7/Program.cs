var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

const int secretNumber = 7;
const string secretKey = "letmein";

app.MapGet("/guess", (HttpContext context) =>
{
    if (!context.Request.Headers.TryGetValue("X-Secret-Key", out var headerValue) || 
        headerValue != secretKey)
    {
        return Results.Unauthorized();
    }

    if (!context.Request.Query.TryGetValue("guess", out var guessValue))
    {
        return Results.BadRequest("Параметр 'guess' обязателен");
    }

    if (!int.TryParse(guessValue, out var guessedNumber))
    {
        return Results.BadRequest("Параметр 'guess' должен быть числом");
    }

    if (guessedNumber == secretNumber)
    {
        return Results.Ok("Поздравляем! Вы угадали число!");
    }
    else
    {
        return Results.BadRequest("Неверное число. Попробуйте еще раз.");
    }
});

app.MapFallback(() => Results.NotFound());

app.Run();
