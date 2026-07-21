using CaterLink.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CaterLink.Infrastructure.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void AddInfrastructureServices_ShouldRegisterApplicationDbContext_WhenConnectionStringIsConfigured()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=caterlink;Username=test;Password=test",
            })
            .Build();

        services.AddInfrastructureServices(configuration);
        using var provider = services.BuildServiceProvider();

        var dbContext = provider.GetService<ApplicationDbContext>();

        dbContext.Should().NotBeNull();
    }

    [Fact]
    public void AddInfrastructureServices_ShouldThrow_WhenConnectionStringIsMissing()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        var act = () => services.AddInfrastructureServices(configuration);

        act.Should().Throw<InvalidOperationException>();
    }
}
