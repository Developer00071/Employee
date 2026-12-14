using System.Net;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebApi.Extensions;

public static class ApiResponseExtensions
{
    private const string ValidationFailedMessage = "Validation failed.";

    // Makes the HTTP status code match ApiResponse.StatusCode.
    public static ObjectResult ToActionResult<T>(this ApiResponse<T> response)
    {
        return new ObjectResult(response) { StatusCode = response.StatusCode };
    }

    public static ObjectResult ToValidationErrorResult(this ModelStateDictionary modelState)
    {
        var errors = modelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .SelectMany(entry => entry.Value!.Errors.Select(error => $"{entry.Key}: {error.ErrorMessage}"))
            .ToList();

        return ApiResponse<object>
            .Fail(HttpStatusCode.BadRequest, ValidationFailedMessage, errors)
            .ToActionResult();
    }
}
