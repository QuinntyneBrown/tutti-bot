using TuttiBot.Domain;

namespace TuttiBot.Host.Security;

/// <summary>A refused value answers 400 problem details that name the field, and a refused body says why.</summary>
public sealed class RefusedValues(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
            if (context.Response is { StatusCode: StatusCodes.Status413PayloadTooLarge, HasStarted: false })
            {
                await SayAsync(context, StatusCodes.Status413PayloadTooLarge);
            }
        }
        catch (DomainException refused)
        {
            var errors = refused.Errors.ToDictionary(field => field.Key, field => new[] { field.Value });
            await Results.ValidationProblem(errors).ExecuteAsync(context);
        }
        catch (BadHttpRequestException bad)
        {
            // Its own message names types and parameters of the code.
            await SayAsync(context, bad.StatusCode);
        }
    }

    private static Task SayAsync(HttpContext context, int status) => Results.Problem(statusCode: status, detail: status switch
    {
        StatusCodes.Status413PayloadTooLarge => "That is more than can be sent at once.",
        StatusCodes.Status415UnsupportedMediaType => "Only JSON can be sent here.",
        _ => "The request could not be read.",
    }).ExecuteAsync(context);
}
