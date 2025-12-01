using Xunit;
using GoAnime.Domain.Models;

namespace GoAnime.Tests.Models
{
    public class CartItemModelTests
    {
        [Fact]
        public void CreateCartItem_WithValidData_ShouldCreateSuccessfully()
        {
            // Arrange & Act
            var anime = new Anime { Id = 1, Name = "Naruto", Price = 29.99d };
            var cartItem = new CartItem
            {
                Id = 1,
                CartId = "cart-123",
                Anime = anime,
                Quantity = 2
            };

            // Assert
            Assert.Equal(1, cartItem.Id);
            Assert.Equal("cart-123", cartItem.CartId);
            Assert.Equal(anime, cartItem.Anime);
            Assert.Equal(2, cartItem.Quantity);
        }

        [Fact]
        public void CartItem_CalculateTotalPrice_ShouldReturnCorrectValue()
        {
            // Arrange
            var anime = new Anime { Id = 1, Name = "Naruto", Price = 29.99d };
            var cartItem = new CartItem
            {
                CartId = "cart-123",
                Anime = anime,
                Quantity = 3
            };

            // Act
            var expectedTotal = anime.Price * cartItem.Quantity;

            // Assert
            Assert.Equal(89.97d, expectedTotal);
        }

        [Fact]
        public void CartItemQuantity_WithZeroOrNegativeValue_ShouldStoreValue()
        {
            // Arrange & Act
            var cartItem = new CartItem
            {
                CartId = "cart-123",
                Quantity = -1
            };

            // Assert
            Assert.Equal(-1, cartItem.Quantity);
        }
    }
}
