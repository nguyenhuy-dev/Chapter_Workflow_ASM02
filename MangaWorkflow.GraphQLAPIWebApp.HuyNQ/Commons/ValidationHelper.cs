using System.ComponentModel.DataAnnotations;

namespace MangaWorkflow.GraphQLAPIWebApp.HuyNQ.Commons;

/// <summary>
/// Runs DataAnnotations validation for GraphQL input arguments.
/// Unlike MVC's <c>[ApiController]</c>, HotChocolate does not validate
/// DataAnnotations automatically, so resolvers call this explicitly and a
/// failed check surfaces to the client as a GraphQL error.
/// </summary>
public static class ValidationHelper
{
    public static void Validate(object model)
    {
        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();

        if (Validator.TryValidateObject(model, context, results, validateAllProperties: true))
            return;

        var errors = results
            .Where(r => !string.IsNullOrWhiteSpace(r.ErrorMessage))
            .Select(r => r.ErrorMessage!)
            .ToArray();

        throw new GraphQLException(
            ErrorBuilder.New()
                .SetMessage("Validation failed: " + string.Join(" ", errors))
                .SetCode("VALIDATION_ERROR")
                .SetExtension("errors", errors)
                .Build());
    }
}
