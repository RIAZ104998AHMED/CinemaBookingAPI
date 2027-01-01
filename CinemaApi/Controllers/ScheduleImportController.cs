
using System.Text;
using System.Text.Json;
using CinemaApi.DTOs;
using CinemaApi.Patterns.TemplateMethod;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApi.Controllers
{
    [ApiController]
    [Route("api/schedule")]
    public class ScheduleImportController : ControllerBase
    {
        private readonly JsonScheduleImporter _jsonImporter;
        private readonly CsvScheduleImporter _csvImporter;

        public ScheduleImportController(
            JsonScheduleImporter jsonImporter,
            CsvScheduleImporter csvImporter)
        {
            _jsonImporter = jsonImporter;
            _csvImporter = csvImporter;
        }

        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(
            typeof(ScheduleImportResult),
            StatusCodes.Status200OK)]
        [ProducesResponseType(
            StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ImportSchedule(
            [FromQuery] string format,
            [FromForm] ScheduleUploadRequest request)
        {
            var file = request.File;

            // Check whether a file was uploaded.
            if (file == null || file.Length == 0)
            {
                return BadRequest(new
                {
                    error = "Please upload a non-empty file."
                });
            }

            // Maximum allowed file size: 2 MB.
            const long maxFileSize = 2 * 1024 * 1024;

            if (file.Length > maxFileSize)
            {
                return BadRequest(new
                {
                    error = "File size must not exceed 2 MB."
                });
            }

            // Select the appropriate importer.
            ScheduleImporterBase importer;

            switch (format?.Trim().ToLowerInvariant())
            {
                case "json":
                    importer = _jsonImporter;
                    break;

                case "csv":
                    importer = _csvImporter;
                    break;

                default:
                    return BadRequest(new
                    {
                        error = "Supported formats are json and csv."
                    });
            }

            try
            {
                // Read the uploaded file as UTF-8 text.
                using var reader = new StreamReader(
                    file.OpenReadStream(),
                    new UTF8Encoding(false),
                    detectEncodingFromByteOrderMarks: true);

                string content = await reader.ReadToEndAsync();

                // Execute the Template Method workflow.
                ScheduleImportResult result =
                    await importer.ImportAsync(content);

                return Ok(result);
            }
            catch (JsonException ex)
            {
                return BadRequest(new
                {
                    error = $"Invalid JSON: {ex.Message}"
                });
            }
            catch (FormatException ex)
            {
                return BadRequest(new
                {
                    error = $"Invalid schedule format: {ex.Message}"
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    error = ex.Message
                });
            }
        }
    }
}
