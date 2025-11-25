using ETL.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ETLDemo.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ETLImportController : ControllerBase
{
    private readonly ICSVService _CSVService;

    public ETLImportController(ICSVService CSVService)
    {
        _CSVService = CSVService;
    }

    [HttpPost("import")]
    public async Task<IActionResult> ImportCSV(IFormFile csv)
    {
        await _CSVService.ImportTaxiTripsAsync(csv);
        return Ok();
    }

    [HttpGet("removed-duplicates")]
    public async Task<IActionResult> RemoveDuplicatesAndExportFile()
    {
        var file = await _CSVService.RemoveDuplicatesAndExportFile();

        return File(file.ToArray(), "text/csv", $"duplicates_{DateTime.UtcNow}.csv");
    }
}
