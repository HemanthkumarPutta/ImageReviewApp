using ImageReviewApp.Core.Interfaces;
using ImageReviewApp.Core.Services;
using ImageReviewApp.Processing.Filters;
using ImageReviewApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace ImageReviewApp.Services;

/// <summary>
/// Extension methods for configuring dependency injection.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddImageReviewServices(this IServiceCollection services)
    {
        // Register Core Services
        services.AddSingleton<IStatisticsService, StatisticsService>();
        services.AddSingleton<IImageLoaderService, ImageLoaderService>();
        services.AddSingleton<IImageSaverService, ImageSaverService>();

        // Register Filters
        services.AddSingleton<IImageFilter, WindowLevelFilter>();
        services.AddSingleton<IImageFilter, GammaFilter>();
        services.AddSingleton<IImageFilter, GaussianBlurFilter>();
        services.AddSingleton<IImageFilter, MedianFilter>();

        // Register ViewModels
        services.AddTransient<MainViewModel>();

        return services;
    }
}
