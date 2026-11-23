using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RoomBooking.Helpers;
using RoomBooking.Service;

namespace RoomBooking.Controllers;

/* The base for the API's controllers, between ControllerBase and each controller. It gives them [ApiController] behaviour
   and the two error answers in the API contract's Errors section, so every refusal and every field error looks the same
   to the client. */
[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    // A refusal or failure: ProblemDetails with the result's status from ResultStatus and its name in "result".
    protected ObjectResult Refused(Enum result) =>
        WithResult(ProblemDetailsFactory.CreateProblemDetails(HttpContext, ResultStatus.For(result)), result.ToString());

    /* Invalid fields (400): Subapp 1's message under each field's JSON name, such as "email".
       The services name fields the C# way ("Email"), so the names are converted to camelCase here. */
    protected ObjectResult FieldErrors(Enum result, IReadOnlyDictionary<string, string> errors) =>
        FieldErrors(result.ToString(), errors);

    /* Invalid fields found by the controller itself, before any service runs, such as sign-in's empty email.
       Result "InvalidFields", the same as for a request that doesn't fit its DTO (InvalidFieldsResponse). */
    protected ObjectResult FieldErrors(IReadOnlyDictionary<string, string> errors) => FieldErrors("InvalidFields", errors);

    /* A booking the student may not use, answered the same way on every endpoint (the API contract's access rows):
       404 BookingNotFound when it's hidden from them, so they can't tell it exists, and 403 AccessDenied when they can
       see it but may not use it this way. */
    protected ObjectResult AccessRefused(BookingAccess access) => access == BookingAccess.Hidden
        ? WithResult(ProblemDetailsFactory.CreateProblemDetails(HttpContext, StatusCodes.Status404NotFound), "BookingNotFound")
        : WithResult(ProblemDetailsFactory.CreateProblemDetails(HttpContext, StatusCodes.Status403Forbidden), "AccessDenied");

    private ObjectResult FieldErrors(string result, IReadOnlyDictionary<string, string> errors)
    {
        var fields = new ModelStateDictionary();
        foreach (var (field, message) in errors)
            fields.AddModelError(JsonNamingPolicy.CamelCase.ConvertName(field), message);
        return WithResult(ProblemDetailsFactory.CreateValidationProblemDetails(HttpContext, fields, StatusCodes.Status400BadRequest), result);
    }

    private static ObjectResult WithResult(ProblemDetails problem, string result)
    {
        problem.Extensions["result"] = result;
        return new ObjectResult(problem) { StatusCode = problem.Status, ContentTypes = { "application/problem+json" } };
    }
}
