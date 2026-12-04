namespace EShop.Cart.Api.Test;

public class ProgramExtensionTests
{
    private static ServiceCollection CreateServices()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Redis"] = "localhost:6379"
            })
            .Build();
        var services = new ServiceCollection();
        services.AddModules(configuration);
        return services;
    }

    private static bool HasService<TService>(ServiceCollection services)
    {
        return services.Any(descriptor => descriptor.ServiceType == typeof(TService));
    }

    [Fact]
    public void ProgramExtension_AddModules_DoesNotRegisterAuthenticationSchemeProvider()
    {
        //Arrange
        var services = CreateServices();

        //Act
        var registered = HasService<IAuthenticationSchemeProvider>(services);

        //Assert
        Assert.False(registered);
    }

    [Fact]
    public void ProgramExtension_AddModules_DoesNotRegisterAuthenticationService()
    {
        //Arrange
        var services = CreateServices();

        //Act
        var registered = HasService<IAuthenticationService>(services);

        //Assert
        Assert.False(registered);
    }

    [Fact]
    public void ProgramExtension_AddModules_RegistersMediator()
    {
        //Arrange
        var services = CreateServices();

        //Act
        var registered = HasService<IMediator>(services);

        //Assert
        Assert.True(registered);
    }

    [Fact]
    public void ProgramExtension_AddModules_RegistersCartRepository()
    {
        //Arrange
        var services = CreateServices();

        //Act
        var registered = HasService<ICartRepository>(services);

        //Assert
        Assert.True(registered);
    }

    [Fact]
    public void ProgramExtension_AddModules_RegistersNotifier()
    {
        //Arrange
        var services = CreateServices();

        //Act
        var registered = HasService<INotifier>(services);

        //Assert
        Assert.True(registered);
    }

    [Fact]
    public void ProgramExtension_AddModules_RegistersCartQuerie()
    {
        //Arrange
        var services = CreateServices();

        //Act
        var registered = HasService<ICartQuerieApplication>(services);

        //Assert
        Assert.True(registered);
    }
}
