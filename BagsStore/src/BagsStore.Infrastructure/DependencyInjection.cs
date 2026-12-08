using Amazon.Runtime;
using Amazon.S3;
using Microsoft.Extensions.Options;
using BagsStore.Infrastructure.Messaging;
using BagsStore.Infrastructure.Payments;
using BagsStore.Domain.Abstractions;
using BagsStore.Infrastructure.Persistence;
using BagsStore.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;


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
        services.Configure<ObjectStorageOptions>(config.GetSection(ObjectStorageOptions.Section));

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

        services.AddSingleton<IAmazonS3>(sp =>
        {
            var o = sp.GetRequiredService<IOptions<ObjectStorageOptions>>().Value;
            return new AmazonS3Client(
                new BasicAWSCredentials(o.AccessKey, o.SecretKey),
                new AmazonS3Config { ServiceURL = o.ServiceUrl, ForcePathStyle = true });
        });
        services.AddSingleton<IObjectStorage, S3ObjectStorage>();

        return services;
    }
}
