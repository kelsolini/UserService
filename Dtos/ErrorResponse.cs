using System.Text.Json.Serialization;
using Microsoft.AspNetCore.WebUtilities;

namespace UserService.Dtos;

public record ErrorResponse(
    int Status, string Error, string Message, DateTime Timestamp,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    Dictionary<string, string>? FieldErrors = null)
{
    public static ErrorResponse Of(int status, string message, Dictionary<string, string>? fields = null) =>
        new(status, ReasonPhrases.GetReasonPhrase(status), message, DateTime.UtcNow, fields);
}