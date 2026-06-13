using System.Net.Http.Json;
using System.Text.Json;
using CrearCheckListConIA1.Models;

namespace CrearCheckListConIA1.Services;

public class ChecklistService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;

    public ChecklistService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    public async Task<(ChecklistResponse? Result, string? ErrorMessage)> GenerarChecklistChatAsync(
        string perfil, string rubro, string localizacion, int superficie, int empleados, string descripcion = "")
    {
        var apiKey = _config["GeminiApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey)) return (null, "Error: API Key no configurada.");

        var apiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3-flash-preview:generateContent?key={apiKey}";

        // Prompt basado en el Manual de Edificio Seguro (CPIC)
        string prompt = $@"
        Actúa como un Auditor ingeniero civil con Licenciatura en Higiene y Seguridad Laboral experto en el manual 'Edificio Seguro' del CPIC.
        DATOS: Rubro: {rubro}, Ciudad: {localizacion}, Superficie: {superficie}m2, Empleados: {empleados}, Usuario: {perfil}.
        DESCRIPCIÓN DEL ESTABLECIMIENTO: {(string.IsNullOrWhiteSpace(descripcion) ? "Sin descripción adicional" : descripcion)}

        TAREA: Genera un checklist técnico basado estrictamente en los 9 Protocolos del CPIC:
        1. Eléctrica, 2. Sanitaria, 3. Gas, 4. Estructura, 5. Arquitectura, 6. Elevación, 7. H&S, 8. Incendio, 9. Ambiente.

        REGLAS DE SEVERIDAD:
        - Crítica: Riesgo inminente que requiere resolución inmediata.
        - Mayor: Riesgo acotado con plazo perentorio.
        - Menor: Discrepancia reglamentaria o riesgo mínimo.

        Responde exclusivamente en JSON:
        {{
          ""titulo"": ""Auditoría Edificio Seguro - {rubro}"",
          ""items"": [
            {{
              ""requisito"": ""string"",
              ""prioridad"": ""Crítica | Mayor | Menor"",
              ""protocolo"": ""Nombre del Protocolo"",
              ""aplica"": true,
              ""referenciaLegal"": ""string"",
              ""tipEducativo"": ""string"",
              ""accionSencilla"": ""string""
            }}
          ]
        }}";

        try
        {
            var requestBody = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
            var response = await _http.PostAsJsonAsync(apiUrl, requestBody);
            
            if (!response.IsSuccessStatusCode) return (null, "Error de conexión con Gemini.");

            var jsonContent = await response.Content.ReadFromJsonAsync<JsonElement>();
            var rawJson = jsonContent.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();

            // Limpieza de Markdown si existe
            int start = rawJson.IndexOf('{');
            int end = rawJson.LastIndexOf('}');
            string cleanJson = rawJson.Substring(start, end - start + 1);

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return (JsonSerializer.Deserialize<ChecklistResponse>(cleanJson, options), null);
        }
        catch (Exception ex) { return (null, ex.Message); }
    }
}