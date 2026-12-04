using System.Text.Json;

namespace EShop.Cart.Infraestructure.Data.Test;

public class RedisCartRepositoryTests
{
    private readonly Mock<IConnectionMultiplexer> _multiplexer = new();
    private readonly Mock<IDatabase> _database = new();

    private RedisCartRepository CreateRepository()
    {
        _multiplexer.Setup(m => m.GetDatabase(It.IsAny<int>(), It.IsAny<object>())).Returns(_database.Object);
        return new RedisCartRepository(_multiplexer.Object);
    }

    [Fact]
    public async Task RedisCartRepository_GetByUserIdentifierAsync_MissingKey_ReturnsNull()
    {
        //Arrange
        _database.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
                 .ReturnsAsync(RedisValue.Null);
        var repository = CreateRepository();

        //Act
        var result = await repository.GetByUserIdentifierAsync(Guid.NewGuid().ToString());

        //Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task RedisCartRepository_GetByUserIdentifierAsync_ExistingKey_ReturnsCart()
    {
        //Arrange
        var userIdentifier = Guid.NewGuid().ToString();
        var cart = CartFactory.CreateCartWithProduct(userIdentifier, CartFactory.CreateProduct());
        _database.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
                 .ReturnsAsync(JsonSerializer.Serialize(cart));
        var repository = CreateRepository();

        //Act
        var result = await repository.GetByUserIdentifierAsync(userIdentifier);

        //Assert
        Assert.Equal(userIdentifier, result!.UserIdentifier);
    }

    [Fact]
    public async Task RedisCartRepository_GetByUserIdentifierAsync_DeletedCart_ReturnsNull()
    {
        //Arrange
        var cart = CartFactory.CreateCart(Guid.NewGuid().ToString());
        cart.Delete();
        _database.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
                 .ReturnsAsync(JsonSerializer.Serialize(cart));
        var repository = CreateRepository();

        //Act
        var result = await repository.GetByUserIdentifierAsync(cart.UserIdentifier);

        //Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task RedisCartRepository_SaveAsync_PersistsSerializedCart()
    {
        //Arrange
        var cart = CartFactory.CreateCart(Guid.NewGuid().ToString());
        RedisValue saved = RedisValue.Null;
        _database.Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan?>(), It.IsAny<bool>(), It.IsAny<When>(), It.IsAny<CommandFlags>()))
                 .Callback<RedisKey, RedisValue, TimeSpan?, bool, When, CommandFlags>((_, value, _, _, _, _) => saved = value)
                 .ReturnsAsync(true);
        var repository = CreateRepository();

        //Act
        await repository.SaveAsync(cart);

        //Assert
        Assert.Contains(cart.UserIdentifier, saved.ToString());
        Assert.Contains(cart.Id.ToString(), saved.ToString());
    }

    [Fact]
    public async Task RedisCartRepository_SaveAsync_UsesCartKey()
    {
        //Arrange
        var userIdentifier = Guid.NewGuid().ToString();
        var cart = CartFactory.CreateCart(userIdentifier);
        RedisKey savedKey = default;
        _database.Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan?>(), It.IsAny<bool>(), It.IsAny<When>(), It.IsAny<CommandFlags>()))
                 .Callback<RedisKey, RedisValue, TimeSpan?, bool, When, CommandFlags>((key, _, _, _, _, _) => savedKey = key)
                 .ReturnsAsync(true);
        var repository = CreateRepository();

        //Act
        await repository.SaveAsync(cart);

        //Assert
        Assert.Equal($"cart:{userIdentifier}", savedKey.ToString());
    }

    [Fact]
    public async Task RedisCartRepository_GetByUserIdentifierAsync_ExistingKey_IncludesProducts()
    {
        //Arrange
        var userIdentifier = Guid.NewGuid().ToString();
        var cart = CartFactory.CreateCartWithProduct(userIdentifier, CartFactory.CreateProduct());
        _database.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
                 .ReturnsAsync(JsonSerializer.Serialize(cart));
        var repository = CreateRepository();

        //Act
        var result = await repository.GetByUserIdentifierAsync(userIdentifier);

        //Assert
        Assert.Single(result!.Products);
    }

    [Fact]
    public async Task RedisCartRepository_GetByUserIdentifierAsync_ExistingKey_RestoresDomainState()
    {
        //Arrange
        var product = CartFactory.CreateProduct(price: 40m, quantity: 2);
        var cart = CartFactory.CreateCartWithProduct(Guid.NewGuid().ToString(), product);
        var payload = JsonSerializer.Serialize(cart);
        _database.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
                 .ReturnsAsync(payload);
        var repository = CreateRepository();

        //Act
        var result = await repository.GetByUserIdentifierAsync(cart.UserIdentifier);

        //Assert
        var restored = Assert.Single(result!.Products);
        Assert.Equal(cart.Id, result.Id);
        Assert.Equal(product.Id, restored.Id);
        Assert.Equal(80m, restored.TotalValue);
    }
}
