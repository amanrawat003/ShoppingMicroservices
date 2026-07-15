using OrderService.DTOs;
using Shared.Common.Responses;
using System.Net;
using System.Net.Http.Json;

namespace OrderService.Clients;

public class ProductServiceClient : IProductServiceClient
{
    private readonly HttpClient _httpClient;

    public ProductServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ProductDto?> GetProductAsync(int productId)
    {
        //var response =
        //    await _httpClient.GetAsync<ApiResponse<ProductDto>>(
        //        $"api/Product/{productId}");

        //if (response == null)
        //    return null;

        //if (!response.Success)
        //    return null;

        //return response.Data;

        var response = await _httpClient.GetAsync($"api/Product/{productId}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        var apiResponse =
            await response.Content.ReadFromJsonAsync<ApiResponse<ProductDto>>();

        return apiResponse?.Data;
    }
}