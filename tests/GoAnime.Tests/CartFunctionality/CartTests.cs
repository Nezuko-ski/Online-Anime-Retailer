using GoAnime.Core.CartFunctionality;
using GoAnime.Domain.Models;
using GoAnime.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MockQueryable.Moq;
using Moq;
using Moq.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace GoAnime.Tests.CartFunctionality
{
    public class CartTests
    {
        private readonly Mock<AnimeDbContext> _mockContext;
        private readonly Cart _cart;

        public CartTests()
        {
            _mockContext = new Mock<AnimeDbContext>(new DbContextOptionsBuilder<AnimeDbContext>().Options);
            _cart = new Cart(_mockContext.Object);
        }

        [Fact]
        public void GetCart_ShouldReturnCartWithGeneratedId()
        {
            // Arrange
            var httpContextAccessor = new Mock<IHttpContextAccessor>();
            var sessionMock = new Mock<ISession>();

            // Simulate: no CartId in session on first read
            byte[] cartIdBytes = null;
            sessionMock
                .Setup(s => s.TryGetValue("CartId", out cartIdBytes!))
                .Returns(false);

            // Track when Set is called
            sessionMock
                .Setup(s => s.Set("CartId", It.IsAny<byte[]>()))
                .Callback<string, byte[]>((key, value) =>
                {
                    cartIdBytes = value;
                });

            var httpContext = new Mock<HttpContext>();
            httpContext.Setup(c => c.Session).Returns(sessionMock.Object);
            httpContextAccessor.Setup(a => a.HttpContext).Returns(httpContext.Object);

            var services = new ServiceCollection();
            services.AddSingleton<IHttpContextAccessor>(_ => httpContextAccessor.Object);
            services.AddScoped(_ => _mockContext.Object);

            var provider = services.BuildServiceProvider();

            // Act
            var result = Cart.GetCart(provider);

            // Assert
            Assert.NotNull(result);
            Assert.False(string.IsNullOrWhiteSpace(result.CartId));

            // Verify that we actually stored something in session
            sessionMock.Verify(s => s.Set("CartId", It.IsAny<byte[]>()), Times.Once);
        }


        [Fact]
        public void AddItemToCart_WithNewAnime_ShouldAddCartItem()
        {
            // Arrange
            var cartItems = new List<CartItem>();
            var mockDbSet = cartItems.BuildMockDbSet();

            _mockContext.Setup(x => x.Set<CartItem>()).Returns(mockDbSet.Object);
            _mockContext.Setup(x => x.SaveChanges()).Returns(1);

            var anime = new Anime { Id = 1, Name = "Naruto", Price = 29.99d };
            _cart.CartId = "test-cart-id";

            // Act
            _cart.AddItemToCart(anime);

            // Assert
            _mockContext.Verify(x => x.SaveChanges(), Times.Once);
        }

        [Fact]
        public void AddItemToCart_WithExistingAnime_ShouldIncrementQuantity()
        {
            // Arrange
            var anime = new Anime { Id = 1, Name = "Naruto", Price = 29.99d };
            var cartItems = new List<CartItem>
            {
                new CartItem { CartId = "test-cart-id", Anime = anime, Quantity = 1 }
            };

            var mockDbSet = cartItems.BuildMockDbSet();
            _mockContext.Setup(x => x.Set<CartItem>()).Returns(mockDbSet.Object);
            _mockContext.Setup(x => x.SaveChanges()).Returns(1);

            _cart.CartId = "test-cart-id";

            // Act
            _cart.AddItemToCart(anime);

            // Assert
            Assert.Equal(2, cartItems[0].Quantity);
            _mockContext.Verify(x => x.SaveChanges(), Times.AtLeastOnce);
        }

        [Fact]
        public void RemoveItemFromCart_ShouldRemoveCartItem()
        {
            // Arrange
            var anime = new Anime { Id = 1, Name = "Naruto", Price = 29.99d };
            var cartItem = new CartItem { CartId = "test-cart-id", Anime = anime, Quantity = 2 };
            var cartItems = new List<CartItem> { cartItem };

            var mockDbSet = cartItems.BuildMockDbSet();
            _mockContext.Setup(x => x.Set<CartItem>()).Returns(mockDbSet.Object);
            _mockContext.Setup(x => x.Set<CartItem>().Remove(It.IsAny<CartItem>()))
                .Callback<CartItem>(ci => cartItems.Remove(ci));

            _mockContext.Setup(x => x.SaveChanges()).Returns(1);

            _cart.CartId = "test-cart-id";

            // Act
            _cart.RemoveItemFromCart(anime);

            // Assert
            _mockContext.Verify(x => x.SaveChanges(), Times.Once);
        }

        [Fact]
        public void GetCartItems_ShouldReturnAllItemsInCart()
        {
            // Arrange
            var anime1 = new Anime { Id = 1, Name = "Naruto", Price = 29.99d };
            var anime2 = new Anime { Id = 2, Name = "One Piece", Price = 39.99d };
            var cartItems = new List<CartItem>
            {
                new CartItem { CartId = "test-cart-id", Anime = anime1, Quantity = 1 },
                new CartItem { CartId = "test-cart-id", Anime = anime2, Quantity = 2 }
            };

            var mockDbSet = cartItems.BuildMockDbSet();
            _mockContext.Setup(x => x.Set<CartItem>()).Returns(mockDbSet.Object);

            _cart.CartId = "test-cart-id";

            // Act
            var result = _cart.GetCartItems();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task ClearCart_ShouldRemoveAllItems()
        {
            // Arrange
            var anime = new Anime { Id = 1, Name = "Naruto", Price = 29.99d };
            var cartItems = new List<CartItem>
            {
                new CartItem { CartId = "test-cart-id", Anime = anime, Quantity = 1 }
            };

            var mockDbSet = cartItems.BuildMockDbSet();
            _mockContext.Setup(x => x.Set<CartItem>()).Returns(mockDbSet.Object);
            mockDbSet.Setup(x => x.RemoveRange(It.IsAny<IEnumerable<CartItem>>()))
                .Callback<IEnumerable<object>>(items =>
                {
                    foreach (var item in items.OfType<CartItem>().ToList())
                    {
                        cartItems.Remove(item);
                    }
                });
            _mockContext.Setup(x => x.SaveChangesAsync(default)).ReturnsAsync(1);

            _cart.CartId = "test-cart-id";

            // Act
            await _cart.ClearCartAsync();

            // Assert
            _mockContext.Verify(x => x.SaveChangesAsync(default), Times.Once);
            Assert.Empty(cartItems);
        }
    }
}
