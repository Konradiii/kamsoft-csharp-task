using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace KamsoftCSharpTask.Models;

/// <summary>
/// Enum określający typ zawartości do parsowania
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ContentType
{
    CSV,
    INTERNAL_JSON
}

/// <summary>
/// Model żądania dla endpoint'u parse-content
/// </summary>
public class ParseContentRequest
{
    [Required(ErrorMessage = "Pole 'type' jest wymagane")]
    public ContentType? Type { get; set; }

    [Required(ErrorMessage = "Pole 'content' jest wymagane")]
    [MinLength(1, ErrorMessage = "Pole 'content' nie może być puste")]
    public string Content { get; set; } = string.Empty;
}

/// <summary>
/// Model odpowiedzi dla endpoint'u parse-content
/// </summary>
public class ParseContentResponse
{
    /// <summary>
    /// Status operacji (success, error)
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = "success";

    /// <summary>
    /// Wiadomość opisująca wynik operacji
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Liczba przetworzonych wierszy/obiektów
    /// </summary>
    [JsonPropertyName("rowCount")]
    public int RowCount { get; set; }

    /// <summary>
    /// Sparsowane dane w ujednoliconej strukturze
    /// </summary>
    [JsonPropertyName("data")]
    public List<Dictionary<string, object?>> Data { get; set; } = new();

    /// <summary>
    /// Szczegóły błędu (jeśli status = error)
    /// </summary>
    [JsonPropertyName("error")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Error { get; set; }
}
