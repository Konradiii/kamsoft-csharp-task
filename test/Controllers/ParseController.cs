using Microsoft.AspNetCore.Mvc;
using KamsoftCSharpTask.Models;
using KamsoftCSharpTask.Services;

namespace KamsoftCSharpTask.Controllers;

/// <summary>
/// Kontroler dla endpointa parsowania zawartości
/// </summary>
[ApiController]
[Route("api/v1")]
[Produces("application/json")]
[Consumes("application/json")]
public class ParseController : ControllerBase
{
    private readonly IContentParser _contentParser;
    private readonly ILogger<ParseController> _logger;

    public ParseController(IContentParser contentParser, ILogger<ParseController> logger)
    {
        _contentParser = contentParser;
        _logger = logger;
    }

    /// <summary>
    /// Parsuje zawartość CSV lub JSON zakodowaną w Base64
    /// </summary>
    /// <param name="request">Żądanie zawierające typ i zawartość zakodowaną w Base64</param>
    /// <returns>Wynik parsowania z liczbą przetworzonych wierszy i sparsowanymi danymi</returns>
    [HttpPost("parse-content")]
    [ProducesResponseType(typeof(ParseContentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ParseContentResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ParseContentResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ParseContentResponse>> ParseContent([FromBody] ParseContentRequest request)
    {
        try
        {
            // Walidacja żądania
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));

                _logger.LogWarning($"Żądanie zawiera błędy walidacji: {errors}");

                return BadRequest(new ParseContentResponse
                {
                    Status = "error",
                    Message = "Żądanie zawiera błędy walidacji",
                    Error = errors
                });
            }

            if (!request.Type.HasValue)
            {
                _logger.LogWarning("Typ zawartości nie jest obsługiwany");
                return BadRequest(new ParseContentResponse
                {
                    Status = "error",
                    Message = "Typ zawartości nie jest obsługiwany",
                    Error = $"Obsługiwane typy: {string.Join(", ", Enum.GetNames(typeof(ContentType)))}"
                });
            }

            // Dekodowanie Base64
            string decodedContent;
            try
            {
                var contentBytes = Convert.FromBase64String(request.Content);
                decodedContent = System.Text.Encoding.UTF8.GetString(contentBytes);
                _logger.LogInformation("Pomyślnie zdekodowano zawartość z Base64");
            }
            catch (FormatException ex)
            {
                _logger.LogWarning($"Błąd dekodowania Base64: {ex.Message}");
                return BadRequest(new ParseContentResponse
                {
                    Status = "error",
                    Message = "Zawartość nie jest prawidłowo zakodowana w Base64",
                    Error = ex.Message
                });
            }

            // Parsowanie zawartości
            var parsedData = await _contentParser.ParseAsync(request.Type.Value, decodedContent);

            _logger.LogInformation($"Operacja parsowania zakończona sukcesem. Liczba wierszy: {parsedData.Count}");

            return Ok(new ParseContentResponse
            {
                Status = "success",
                Message = $"Zawartość {request.Type} została pomyślnie sparsowana",
                RowCount = parsedData.Count,
                Data = parsedData
            });
        }
        catch (ArgumentException ex)
        {
            _logger.LogError($"Błąd argumentu: {ex.Message}");
            return BadRequest(new ParseContentResponse
            {
                Status = "error",
                Message = "Błąd parsowania zawartości",
                Error = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Nieoczekiwany błąd: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new ParseContentResponse
            {
                Status = "error",
                Message = "Wewnętrzny błąd serwera",
                Error = ex.Message
            });
        }
    }
}
