# Kamsoft C# Task - Parse Content API

Endpoint REST API w ASP.NET Core do parsowania zawartości CSV i JSON zakodowanej w Base64.

Wymagania
- **.NET 10** lub nowszy
- **Visual Studio 2022**, **Rider** lub **VS Code** (opcjonalnie)
- **Git**

Krok 1: Klonowanie repozytorium

```bash
git clone https://github.com/Konradiii/kamsoft-csharp-task.git
cd kamsoft-csharp-task
```

Krok 2: Przywracanie zależności

```bash
cd test
dotnet restore
```

Krok 3: Uruchomienie aplikacji

```bash
dotnet run
```

**Wynik:**
```
Now listening on: https://localhost:5001
Now listening on: http://localhost:5000
Application started. Press Ctrl+C to shut down.
```

Krok 4: Otwarcie w przeglądarce

- **Swagger UI**: `https://localhost:5001/swagger`
- **API Health Check**: `https://localhost:5001/health`

---

Alternatywnie: Uruchomienie z Visual Studio / Rider

1. Otwórz `test.sln` w IDE
2. Ustaw `test` jako projekt startowy
3. Naciśnij `F5` lub kliknij Run

---

Uruchomienie testów

```bash
cd KamsoftCSharpTask.Tests
dotnet test
```

Lub ze wszystkich testów:
```bash
dotnet test
```

---

Zatrzymanie aplikacji

```bash
# W terminalu: Ctrl + C
```

---
Endpoint API

**POST** `/api/v1/parse-content`

Request

```json
{
  "type": "CSV" | "INTERNAL_JSON",
  "content": "<base64-encoded-data>"
}
```

Response (200 OK)

```json
{
  "status": "success",
  "message": "Zawartość CSV została pomyślnie sparsowana",
  "rowCount": 2,
  "data": [
    {"name": "John", "age": "30", "city": "Warsaw"},
    {"name": "Jane", "age": "25", "city": "Krakow"}
  ]
}
```

Error Response (400 Bad Request)

```json
{
  "status": "error",
  "message": "Zawartość nie jest prawidłowo zakodowana w Base64",
  "error": "..."
}
```

---

## 🧪 Testowanie

Swagger UI

Otwórz w przeglądarce: `https://localhost:5001/swagger`

Unit Tests

```bash
dotnet test
```

Przykład: CSV Parsing

**Data:**
```
name,age,city
John,30,Warsaw
Jane,25,Krakow
```

**Base64:** `bmFtZSxhZ2UsY2l0eQpKb2huLDMwLFdhcnNhdwpKYW5lLDI1LEtyYWtvdw==`

**cURL:**
```bash
curl -X POST https://localhost:5001/api/v1/parse-content \
  -H "Content-Type: application/json" \
  -d '{"type":"CSV","content":"bmFtZSxhZ2UsY2l0eQpKb2huLDMwLFdhcnNhdwpKYW5lLDI1LEtyYWtvdw=="}' \
  --insecure
```

Przykład: JSON Parsing

**Data:**
```json
[
  {"name": "John", "age": 30},
  {"name": "Jane", "age": 25}
]
```

**Base64:** `W3sibmFtZSI6IkpvaG4iLCJhZ2UiOjMwfSx7Im5hbWUiOiJKYW5lIiwiYWdlIjoyNX1d`

**PowerShell:**
```powershell
$json = '[{"name":"John","age":30},{"name":"Jane","age":25}]'
$base64 = [System.Convert]::ToBase64String([System.Text.Encoding]::UTF8.GetBytes($json))
$body = @{type="INTERNAL_JSON"; content=$base64} | ConvertTo-Json

Invoke-WebRequest -Uri "https://localhost:5001/api/v1/parse-content" `
  -Method POST -ContentType "application/json" -Body $body -SkipCertificateCheck
```

---

Struktura projektu

```
test/
├── Controllers/
│   └── ParseController.cs
├── Models/
│   └── Models.cs
├── Services/
│   ├── IContentParser.cs
│   └── ContentParser.cs
├── Program.cs
├── appsettings.json
└── test.csproj

KamsoftCSharpTask.Tests/
├── ContentParserTests.cs
└── KamsoftCSharpTask.Tests.csproj
```

---

Funkcjonalność

CSV Parser
- Obsługa nagłówków
- Cytowane wartości i escaped quotes
- Puste wiersze (ignorowane)
- Wiele separatorów linii

JSON Parser
- Tablice obiektów
- Pojedyncze obiekty
- Zachowanie typów (int, decimal, bool, null)

Obsługa błędów
- ✅ Walidacja typu
- ✅ Walidacja Base64
- ✅ Walidacja JSON/CSV
- ✅ Logowanie operacji
- ✅ Odpowiednie kody HTTP (200, 400, 500)

---
Notatki

- CSV wartości zwracane jako **string**
- JSON zachowuje **oryginalne typy**
- Puste wiersze CSV pomijane
- Logowanie na konsolę i debug
