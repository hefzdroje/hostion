using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using BlazorServerAplikace.Data;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;

namespace BlazorServerAplikace.Services;

Console.WriteLine(" !  !  ! jsme na službě AssetStorageService ");
/*
public class AssetStorageService
{
    private readonly BlobContainerClient _containerClient;
    private readonly ApplicationDbContext _dbContext;
    private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB

    public AssetStorageService(BlobContainerClient containerClient, ApplicationDbContext dbContext)
    {
        _containerClient = containerClient;
        _dbContext = dbContext;
    }

    public async Task<StlModel> UploadAndSaveAssetAsync(IBrowserFile file)
    {
        // Očištění názvu souboru a zachování původního jména (např. "freza.stl")
        var fileName = Path.GetFileName(file.Name);
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        var blobClient = _containerClient.GetBlobClient(fileName);

        var contentType = extension switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".txt" => "text/plain; charset=utf-8",
            ".stl" => "application/octet-stream",
            _ => "application/octet-stream"
        };

        var uploadOptions = new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
        };

        // Nahrání do Azure Blob Storage (overwrite: true přepíše soubor se stejným jménem)
        await using var stream = file.OpenReadStream(MaxFileSize);
        await blobClient.UploadAsync(stream, uploadOptions);

        var blobUrl = blobClient.Uri.ToString();

        // Uložení nebo aktualizace záznamu v SQLite
        var existingRecord = await _dbContext.StlModely
            .FirstOrDefaultAsync(m => m.Nazev == fileName);

        if (existingRecord != null)
        {
            existingRecord.BlobUrl = blobUrl;
            existingRecord.VelikostBytu = file.Size;
            existingRecord.Nahrano = DateTime.UtcNow;
        }
        else
        {
            existingRecord = new StlModel
            {
                Nazev = fileName,
                Pripona = extension,
                BlobUrl = blobUrl,
                VelikostBytu = file.Size,
                Nahrano = DateTime.UtcNow
            };
            _dbContext.StlModely.Add(existingRecord);
        }

        await _dbContext.SaveChangesAsync();
        return existingRecord;
    }

    public async Task<List<StlModel>> GetAllAssetsAsync()
    {
        return await _dbContext.StlModely
            .OrderByDescending(m => m.Nahrano)
            .ToListAsync();
    }

    public async Task DeleteAssetAsync(int id)
    {
        var asset = await _dbContext.StlModely.FindAsync(id);
        if (asset != null)
        {
            var blobClient = _containerClient.GetBlobClient(asset.Nazev);
            await blobClient.DeleteIfExistsAsync();

            _dbContext.StlModely.Remove(asset);
            await _dbContext.SaveChangesAsync();
        }
    }
}
*/
