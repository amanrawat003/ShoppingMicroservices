using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using OrderReceiptFunction.Interfaces;

namespace OrderReceiptFunction.Services;

public class BlobStorageService : IBlobStorageService
{
    private readonly IConfiguration _configuration;

    public BlobStorageService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<string> UploadAsync(byte[] fileBytes, string fileName)
    {
        var connectionString = _configuration["BlobStorageConnection"];

        var containerName = "order-receipts";

        var blobServiceClient = new BlobServiceClient(connectionString);

        var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

        await containerClient.CreateIfNotExistsAsync();

        var blobClient = containerClient.GetBlobClient(fileName);

        using var stream = new MemoryStream(fileBytes);

        await blobClient.UploadAsync(stream, overwrite: true);

        return blobClient.Uri.ToString();
    }
}