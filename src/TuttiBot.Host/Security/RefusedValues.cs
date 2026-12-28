using TuttiBot.Domain;

namespace TuttiBot.Host.Security;

/// <summary>A refused value answers 400 problem details that name the field.</summary>
public sealed class RefusedValues(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (DomainException refused)
        {
            var errors = refused.Errors.ToDictionary(field => field.Key, field => new[] { field.Value });
            await Results.ValidationProblem(errors).ExecuteAsync(context);
        }
        catch (BadHttpRequestException bad)
        {
            await Results.Problem(statusCode: bad.StatusCode).ExecuteAsync(context);
        }
    }
}
