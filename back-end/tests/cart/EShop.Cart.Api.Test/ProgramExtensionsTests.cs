namespace EShop.Cart.Api.Test;

public class ProgramExtensionsTests
{
    private static SwaggerGeneratorOptions CreateSwaggerOptions(bool includeAuthorization)
    {
        var services = new ServiceCollection();
        services.AddSwaggerShared("Cart", includeAuthorization);
        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<IOptions<SwaggerGenOptions>>().Value.SwaggerGeneratorOptions;
    }

    [Fact]
    public void ProgramExtensions_AddSwaggerShared_WithoutAuthorization_HasNoSecuritySchemes()
    {
        //Arrange
        var options = CreateSwaggerOptions(includeAuthorization: false);

        //Act
        var count = options.SecuritySchemes.Count;

        //Assert
        Assert.Equal(0, count);
    }

    [Fact]
    public void ProgramExtensions_AddSwaggerShared_WithoutAuthorization_HasNoSecurityRequirements()
    {
        //Arrange
        var options = CreateSwaggerOptions(includeAuthorization: false);

        //Act
        var count = options.SecurityRequirements.Count;

        //Assert
        Assert.Equal(0, count);
    }

    [Fact]
    public void ProgramExtensions_AddSwaggerShared_WithoutAuthorization_DoesNotRegisterBearer()
    {
        //Arrange
        var options = CreateSwaggerOptions(includeAuthorization: false);

        //Act
        var containsBearer = options.SecuritySchemes.ContainsKey("Bearer");

        //Assert
        Assert.False(containsBearer);
    }

    [Fact]
    public void ProgramExtensions_AddSwaggerShared_WithoutAuthorization_RegistersDocument()
    {
        //Arrange
        var options = CreateSwaggerOptions(includeAuthorization: false);

        //Act
        var containsDocument = options.SwaggerDocs.ContainsKey("v1");

        //Assert
        Assert.True(containsDocument);
    }

    [Fact]
    public void ProgramExtensions_AddSwaggerShared_WithoutAuthorization_SetsCartTitle()
    {
        //Arrange
        var options = CreateSwaggerOptions(includeAuthorization: false);

        //Act
        var title = options.SwaggerDocs["v1"].Title;

        //Assert
        Assert.Equal("Cart API", title);
    }

    [Fact]
    public void ProgramExtensions_AddSwaggerShared_WithAuthorization_RegistersBearer()
    {
        //Arrange
        var options = CreateSwaggerOptions(includeAuthorization: true);

        //Act
        var containsBearer = options.SecuritySchemes.ContainsKey("Bearer");

        //Assert
        Assert.True(containsBearer);
    }
}
