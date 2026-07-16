namespace OrderReceiptFunction.Interfaces;

public interface IBlobStorageService
{
    Task<string> UploadAsync(byte[] fileBytes, string fileName);
}