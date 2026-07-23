namespace KamsoftCSharpTask.Services;

/// <summary>
/// Interface dla parsera zawartości
/// </summary>
public interface IContentParser
{
    /// <summary>
    /// Parsuje zawartość w zależności od typu
    /// </summary>
    /// <param name="type">Typ zawartości</param>
    /// <param name="decodedContent">Zawartość zdekodowana z Base64</param>
    /// <returns>Lista słowników reprezentujących sparsowane dane</returns>
    /// <exception cref="ArgumentException">Jeśli typ nie jest obsługiwany</exception>
    Task<List<Dictionary<string, object?>>> ParseAsync(Models.ContentType type, string decodedContent);
}
