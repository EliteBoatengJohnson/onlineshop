using CloudinaryDotNet;
using BagsStore.Infrastructure.Messaging;
using BagsStore.Infrastructure.Payments;
using BagsStore.Infrastructure.Persistence;
using BagsStore.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options; 

namespace BagsStore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(o => o
            .UseNpgsql(config.GetConnectionString("Default"))
            .UseSnakeCaseNamingConvention());

        services.Configure<PaystackOptions>(config.GetSection(PaystackOptions.Section));
        services.Configure<ArkeselOptions>(config.GetSection(ArkeselOptions.Section));
        services.Configure<CloudinaryOptions>(config.GetSection(CloudinaryOptions.Section));

        // Paystack: GET verify may be retried; POST initialize must NOT be retried blindly.
        services.AddHttpClient<IPaymentGateway, PaystackGateway>((sp, client) =>
            {
                var o = sp.GetRequiredService<IOptions<PaystackOptions>>().Value;
                client.BaseAddress = new Uri(o.BaseUrl);
                client.DefaultRequestHeaders.Authorization = new("Bearer", o.SecretKey);
            })
            .AddStandardResilienceHandler(o => o.Retry.DisableForUnsafeHttpMethods());

        // Arkesel: no automatic retries. The sms_messages outbox decides when and how often to retry.
        services.AddHttpClient<ISmsGateway, ArkeselSmsGateway>((sp, client) =>
            {
                var o = sp.GetRequiredService<IOptions<ArkeselOptions>>().Value;
                client.BaseAddress = new Uri(o.BaseUrl);
                client.DefaultRequestHeaders.Add("api-key", o.ApiKey);
            })
            .AddStandardResilienceHandler(o => o.Retry.DisableForUnsafeHttpMethods());

        services.AddSingleton(sp =>
        {
            var o = sp.GetRequiredService<IOptions<CloudinaryOptions>>().Value;
            return new Cloudinary(new Account(o.CloudName, o.ApiKey, o.ApiSecret)) { Api = { Secure = true } };
        });
        services.AddSingleton<IImageStorage, CloudinaryImageStorage>();

        return services;
    }
}
