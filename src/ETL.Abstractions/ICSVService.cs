using Microsoft.AspNetCore.Http;

namespace ETL.Abstractions;

public interface ICSVService
{
    Task ImportTaxiTripsAsync(IFormFile file, int batchSize = 5000);

    Task<MemoryStream> RemoveDuplicatesAndExportFile();
}
