using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModels;

namespace E_Commerce.Web.Factories
{
    public static class ApiResponseFactory
    {
        public static IActionResult GenerateApiValidationErrorsResponse(ActionContext context)
        {
            var errors = context.ModelState
                .Where(m => m.Value?.Errors.Any() ?? false)
                .Select(m => new ValidationError
                {
                    Field = m.Key,
                    Errors = m.Value!.Errors.Select(e => e.ErrorMessage)
                });

            var response = new ValidationErrorsToReturn
            {
                ValidationErrors = errors
            };

            return new BadRequestObjectResult(response);
        }
    }
}
