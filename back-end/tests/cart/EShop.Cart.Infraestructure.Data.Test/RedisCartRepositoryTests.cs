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
    public async Task RedisCartRepository_GetByUserIdAsync_MissingKey_ReturnsNull()
    {
        //Arrange
        _database.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
                 .ReturnsAsync(RedisValue.Null);
        var repository = CreateRepository();

        //Act
        var result = await repository.GetByUserIdAsync(Guid.NewGuid());

        //Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task RedisCartRepository_GetByUserIdAsync_ExistingKey_ReturnsCart()
    {
        //Arrange
        var userId = Guid.NewGuid();
        var cart = CartFactory.CreateCartWithProduct(userId, CartFactory.CreateProduct());
        _database.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
                 .ReturnsAsync(JsonSerializer.Serialize(cart));
        var repository = CreateRepository();

        //Act
        var result = await repository.GetByUserIdAsync(userId);

        //Assert
        Assert.Equal(userId, result!.UserId);
    }

    [Fact]
    public async Task RedisCartRepository_GetByUserIdAsync_DeletedCart_ReturnsNull()
    {
        //Arrange
        var cart = CartFactory.CreateCart(Guid.NewGuid());
        cart.Delete();
        _database.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
                 .ReturnsAsync(JsonSerializer.Serialize(cart));
        var repository = CreateRepository();

        //Act
        var result = await repository.GetByUserIdAsync(cart.UserId);

        //Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task RedisCartRepository_SaveAsync_PersistsSerializedCart()
    {
        //Arrange
        var cart = CartFactory.CreateCart(Guid.NewGuid());
        RedisValue saved = RedisValue.Null;
        _database.Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan?>(), It.IsAny<bool>(), It.IsAny<When>(), It.IsAny<CommandFlags>()))
                 .Callback<RedisKey, RedisValue, TimeSpan?, bool, When, CommandFlags>((_, value, _, _, _, _) => saved = value)
                 .ReturnsAsync(true);
        var repository = CreateRepository();

        //Act
        await repository.SaveAsync(cart);

        //Assert
        Assert.Contains(cart.UserId.ToString(), saved.ToString());
    }

    [Fact]
    public async Task RedisCartRepository_SaveAsync_UsesCartKey()
    {
        //Arrange
        var userId = Guid.NewGuid();
        var cart = CartFactory.CreateCart(userId);
        RedisKey savedKey = default;
        _database.Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan?>(), It.IsAny<bool>(), It.IsAny<When>(), It.IsAny<CommandFlags>()))
                 .Callback<RedisKey, RedisValue, TimeSpan?, bool, When, CommandFlags>((key, _, _, _, _, _) => savedKey = key)
                 .ReturnsAsync(true);
        var repository = CreateRepository();

        //Act
        await repository.SaveAsync(cart);

        //Assert
        Assert.Equal($"cart:{userId}", savedKey.ToString());
    }

    [Fact]
    public async Task RedisCartRepository_DeleteAsync_RemovesKey()
    {
        //Arrange
        var userId = Guid.NewGuid();
        RedisKey deletedKey = default;
        _database.Setup(d => d.KeyDeleteAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
                 .Callback<RedisKey, CommandFlags>((key, _) => deletedKey = key)
                 .ReturnsAsync(true);
        var repository = CreateRepository();

        //Act
        await repository.DeleteAsync(userId);

        //Assert
        Assert.Equal($"cart:{userId}", deletedKey.ToString());
    }

    [Fact]
    public async Task RedisCartRepository_GetByUserIdAsync_ExistingKey_IncludesProducts()
    {
        //Arrange
        var userId = Guid.NewGuid();
        var cart = CartFactory.CreateCartWithProduct(userId, CartFactory.CreateProduct());
        _database.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
                 .ReturnsAsync(JsonSerializer.Serialize(cart));
        var repository = CreateRepository();

        //Act
        var result = await repository.GetByUserIdAsync(userId);

        //Assert
        Assert.Single(result!.Products);
    }
}
