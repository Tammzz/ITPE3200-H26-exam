using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace RoomBooking.Helpers;

/* [ApiController] answers a request that doesn't fit its DTO before the action runs, such as a missing field or a
   time without Z. This gives that answer the same shape as the services' field errors: result "InvalidFields", and
   field names without the "$." that the JSON reader puts in front of them. */
public static class InvalidFieldsResponse
{
    public static IActionResult Create(ActionContext context)
    {
        // ASP.NET's standard 400, with each problem it found listed under "errors".
        var problem = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>()
            .CreateValidationProblemDetails(context.HttpContext, context.ModelState, StatusCodes.Status400BadRequest);

        // The JSON reader names a field "$.startUtc", but the client sent "startUtc", so the "$." is removed.
        // Messages that end up under the same name are kept together.
        var cleaned = new Dictionary<string, string[]>();
        foreach (var (name, messages) in problem.Errors)
        {
            var field = name.StartsWith("$.") ? name[2..] : name;
            cleaned[field] = cleaned.TryGetValue(field, out var earlier) ? [.. earlier, .. messages] : messages;
        }
        problem.Errors = cleaned;

        problem.Extensions["result"] = "InvalidFields";
        return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
    }
}
