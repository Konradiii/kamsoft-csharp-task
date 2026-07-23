using System.Text.Json;
using KamsoftCSharpTask.Models;

namespace KamsoftCSharpTask.Services;

/// <summary>
/// Implementacja parsera dla CSV i JSON
/// </summary>
public class ContentParser : IContentParser
{
    private readonly ILogger<ContentParser> _logger;

    public ContentParser(ILogger<ContentParser> logger)
    {
        _logger = logger;
    }

    public Task<List<Dictionary<string, object?>>> ParseAsync(ContentType type, string decodedContent)
    {
        return type switch
        {
            ContentType.CSV => ParseCsvAsync(decodedContent),
            ContentType.INTERNAL_JSON => ParseJsonAsync(decodedContent),
            _ => throw new ArgumentException($"Typ zawartości '{type}' nie jest obsługiwany", nameof(type))
        };
    }

    /// <summary>
    /// Parsuje zawartość CSV
    /// </summary>
    private Task<List<Dictionary<string, object?>>> ParseCsvAsync(string csvContent)
    {
        _logger.LogInformation("Parsowanie zawartości CSV");

        var result = new List<Dictionary<string, object?>>();
        var lines = csvContent.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

        if (lines.Length == 0)
        {
            _logger.LogWarning("Zawartość CSV jest pusta");
            return Task.FromResult(result);
        }

        // Pierwszy wiersz to nagłówki
        var headers = ParseCsvLine(lines[0]);

        if (headers.Count == 0)
        {
            _logger.LogWarning("Brak nagłówków w pliku CSV");
            return Task.FromResult(result);
        }

        // Parsuj pozostałe wiersze
        for (int i = 1; i < lines.Length; i++)
        {
            var line = lines[i].Trim();

            // Pomiń puste wiersze
            if (string.IsNullOrEmpty(line))
                continue;

            var values = ParseCsvLine(line);

            // Jeśli liczba wartości nie zgadza się z liczbą nagłówków, pomijamy wiersz
            if (values.Count != headers.Count)
            {
                _logger.LogWarning($"Wiersz {i} ma nieprawidłową liczbę kolumn. Oczekiwano {headers.Count}, otrzymano {values.Count}");
                continue;
            }

            var row = new Dictionary<string, object?>();
            for (int j = 0; j < headers.Count; j++)
            {
                row[headers[j]] = values[j];
            }

            result.Add(row);
        }

        _logger.LogInformation($"Pomyślnie sparsowano {result.Count} wierszy CSV");
        return Task.FromResult(result);
    }

    /// <summary>
    /// Parsuje zawartość JSON
    /// </summary>
    private Task<List<Dictionary<string, object?>>> ParseJsonAsync(string jsonContent)
    {
        _logger.LogInformation("Parsowanie zawartości JSON");

        try
        {
            var jsonElement = JsonSerializer.Deserialize<JsonElement>(jsonContent);

            var result = new List<Dictionary<string, object?>>();

            // Jeśli to tablica obiektów
            if (jsonElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in jsonElement.EnumerateArray())
                {
                    if (item.ValueKind == JsonValueKind.Object)
                    {
                        result.Add(ConvertJsonElementToDict(item));
                    }
                }
            }
            // Jeśli to pojedynczy obiekt
            else if (jsonElement.ValueKind == JsonValueKind.Object)
            {
                result.Add(ConvertJsonElementToDict(jsonElement));
            }
            else
            {
                throw new JsonException("Oczekiwano obiektu JSON lub tablicy obiektów");
            }

            _logger.LogInformation($"Pomyślnie sparsowano {result.Count} obiektów JSON");
            return Task.FromResult(result);
        }
        catch (JsonException ex)
        {
            _logger.LogError($"Błąd podczas parsowania JSON: {ex.Message}");
            throw new ArgumentException("Zawartość nie jest prawidłowym JSON'em", nameof(jsonContent), ex);
        }
    }

    /// <summary>
    /// Parsuje jeden wiersz CSV (obsługuje cytowane wartości)
    /// </summary>
    private List<string> ParseCsvLine(string line)
    {
        var result = new List<string>();
        var current = new System.Text.StringBuilder();
        var inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            var c = line[i];

            if (c == '"')
            {
                // Sprawdzanie escaped quotes ("")
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++; // Pomiń następny quote
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(current.ToString().Trim());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        result.Add(current.ToString().Trim());
        return result;
    }

    /// <summary>
    /// Konwertuje JsonElement na słownik
    /// </summary>
    private Dictionary<string, object?> ConvertJsonElementToDict(JsonElement element)
    {
        var dict = new Dictionary<string, object?>();

        if (element.ValueKind != JsonValueKind.Object)
            return dict;

        foreach (var property in element.EnumerateObject())
        {
            dict[property.Name] = property.Value.ValueKind switch
            {
                JsonValueKind.String => property.Value.GetString(),
                JsonValueKind.Number => property.Value.GetDecimal(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Null => null,
                _ => property.Value.GetRawText()
            };
        }

        return dict;
    }
}
