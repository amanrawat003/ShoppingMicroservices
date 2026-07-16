using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OrderReceiptFunction.Interfaces;
using OrderReceiptFunction.Services;
using QuestPDF.Infrastructure;

var builder = FunctionsApplication.CreateBuilder(args);
QuestPDF.Settings.License = LicenseType.Community;
builder.Services.AddSingleton<IPdfService, PdfService>();
builder.Services.AddSingleton<IBlobStorageService, BlobStorageService>();

builder.ConfigureFunctionsWebApplication();

builder.Build().Run();