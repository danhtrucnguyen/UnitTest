using Xunit;

public class OrderService
{
    public bool CanPlaceOrder(int stock, int quantity) => stock >= quantity;
}

public class OrderServiceTests
{
    [Fact]
    public void GivenEnoughStock_WhenPlacingOrder_ThenOrderIsAccepted()
    {
        // Given
        var service = new OrderService();
        var stock = 10;
        var orderQty = 5;

        // When
        var result = service.CanPlaceOrder(stock, orderQty);

        // Then
        Assert.True(result);
    }

    [Fact]
    public void GivenNotEnoughStock_WhenPlacingOrder_ThenOrderIsRejected()
    {
        // Given
        var service = new OrderService();
        var stock = 2;
        var orderQty = 5;

        // When
        var result = service.CanPlaceOrder(stock, orderQty);

        // Then
        Assert.False(result);
    }
}
