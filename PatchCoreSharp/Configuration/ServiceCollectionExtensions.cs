using Microsoft.Extensions.DependencyInjection;
using PatchCoreSharp.Forms;
using PatchCoreSharp.Interfaces;
using PatchCoreSharp.Services;

namespace PatchCoreSharp.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPatchCoreSharp(this IServiceCollection services)
    {
        services.AddSingleton(new AppSettings());
        services.AddSingleton<ILoggerService, UiLoggerService>();
        services.AddSingleton<IImageProcessor, OpenCvImageProcessor>();
        services.AddSingleton<IModelStorageService, JsonModelStorageService>();
        services.AddSingleton<IPatchCoreService, PatchCoreService>();
        services.AddSingleton<ICameraService, OpenCvCameraService>();
        services.AddTransient<MainForm>();
        return services;
    }
}
