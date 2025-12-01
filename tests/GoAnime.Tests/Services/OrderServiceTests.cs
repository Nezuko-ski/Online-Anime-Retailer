using GoAnime.Core.Services;
using GoAnime.Domain.Models;
using GoAnime.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MockQueryable.Moq;
using Moq;
using Moq.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace GoAnime.Tests.Services
{
    public class OrderServiceTests
    {
        private readonly Mock<AnimeDbContext> _mockContext;
        private readonly OrderService _orderService;

        public OrderServiceTests()
        {
            _mockContext = new Mock<AnimeDbContext>(new DbContextOptionsBuilder<AnimeDbContext>().Options);
            _orderService = new OrderService(_mockContext.Object);
        }

        [Fact]
        public async Task GetOrdersByUserIdAndRoleAsync_WithAdminRole_ShouldReturnAllOrders()
        {
            // Arrange
            var anime1 = new Anime { Id = 1, Name = "Naruto", Price = 29.99d };
            var anime2 = new Anime { Id = 2, Name = "One Piece", Price = 39.99d };

            var orders = new List<Order>
            {
                new Order
                {
                    Id = 1,
                    UserId = "user1",
                    Email = "user1@test.com",
                    OrderItems = new List<OrderItem>
                    {
                        new OrderItem { Id = 1, AnimeId = 1, Anime = anime1, Quantity = 1, Price = 29.99d, OrderId = 1 }
                    }
                },
                new Order
                {
                    Id = 2,
                    UserId = "user2",
                    Email = "user2@test.com",
                    OrderItems = new List<OrderItem>
                    {
                        new OrderItem { Id = 2, AnimeId = 2, Anime = anime2, Quantity = 1, Price = 39.99d, OrderId = 2 }
                    }
                }
            };

            var mockDbSet = orders.BuildMockDbSet();
            _mockContext.Setup(x => x.Set<Order>()).Returns(mockDbSet.Object);

            // Act
            var result = await _orderService.GetOrdersByUserIdAndRoleAsync("admin-user", "Admin");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Contains(result, o => o.UserId == "user1");
            Assert.Contains(result, o => o.UserId == "user2");
        }

        [Fact]
        public async Task GetOrdersByUserIdAndRoleAsync_WithUserRole_ShouldReturnOnlyUserOrders()
        {
            // Arrange
            var anime1 = new Anime { Id = 1, Name = "Naruto", Price = 29.99d };
            var anime2 = new Anime { Id = 2, Name = "One Piece", Price = 39.99d };

            var orders = new List<Order>
            {
                new Order
                {
                    Id = 1,
                    UserId = "user1",
                    Email = "user1@test.com",
                    OrderItems = new List<OrderItem>
                    {
                        new OrderItem { Id = 1, AnimeId = 1, Anime = anime1, Quantity = 1, Price = 29.99d, OrderId = 1 }
                    }
                },
                new Order
                {
                    Id = 2,
                    UserId = "user2",
                    Email = "user2@test.com",
                    OrderItems = new List<OrderItem>
                    {
                        new OrderItem { Id = 2, AnimeId = 2, Anime = anime2, Quantity = 1, Price = 39.99d, OrderId = 2 }
                    }
                }
            };

            var mockDbSet = orders.BuildMockDbSet();
            _mockContext.Setup(x => x.Set<Order>()).Returns(mockDbSet.Object);

            // Act
            var result = await _orderService.GetOrdersByUserIdAndRoleAsync("user1", "User");

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("user1", result[0].UserId);
        }

        [Fact]
        public async Task StoreOrderAsync_WithCartItems_ShouldCreateOrderAndOrderItems()
        {
            // Arrange
            var anime1 = new Anime { Id = 1, Name = "Naruto", Price = 29.99d };
            var anime2 = new Anime { Id = 2, Name = "One Piece", Price = 39.99d };

            var cartItems = new List<CartItem>
            {
                new CartItem { Id = 1, Anime = anime1, Quantity = 2, CartId = "cart1" },
                new CartItem { Id = 2, Anime = anime2, Quantity = 1, CartId = "cart1" }
            };

            var orders = new List<Order>();
            var orderItems = new List<OrderItem>();

            var mockOrderDbSet = orders.BuildMockDbSet();
            var mockOrderItemDbSet = orderItems.BuildMockDbSet();

            mockOrderDbSet.Setup(d => d.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
                .Callback<Order, CancellationToken>((o, _) => orders.Add(o));
            mockOrderItemDbSet.Setup(d => d.AddAsync(It.IsAny<OrderItem>(), It.IsAny<CancellationToken>()))
                .Callback<OrderItem, CancellationToken>((oi, _) => orderItems.Add(oi));

            _mockContext.Setup(x => x.Set<Order>()).Returns(mockOrderDbSet.Object);
            _mockContext.Setup(x => x.Set<OrderItem>()).Returns(mockOrderItemDbSet.Object);
            _mockContext.Setup(x => x.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            await _orderService.StoreOrderAsync(cartItems, "user1", "user1@test.com");

            // Assert
            _mockContext.Verify(x => x.SaveChangesAsync(default), Times.Exactly(2));

            Assert.Single(orders);
            var order = orders[0];
            Assert.Equal("user1", order.UserId);
            Assert.Equal("user1@test.com", order.Email);

            // Assert: OrderItems were created correctly
            Assert.Equal(2, orderItems.Count);
            Assert.All(orderItems, oi => Assert.Equal(order.Id, oi.OrderId));

            Assert.Contains(orderItems, oi =>
                oi.AnimeId == anime1.Id &&
                oi.Quantity == 2 &&
                oi.Price == anime1.Price);

            Assert.Contains(orderItems, oi =>
                oi.AnimeId == anime2.Id &&
                oi.Quantity == 1 &&
                oi.Price == anime2.Price);

            var total = orderItems.Sum(oi => oi.Price * oi.Quantity);
            Assert.Equal(29.99d * 2 + 39.99d * 1, total, 2);
        }

        [Fact]
        public async Task StoreOrderAsync_ShouldSetCorrectOrderProperties()
        {
            // Arrange
            var anime1 = new Anime { Id = 1, Name = "Naruto", Price = 29.99d };
            var cartItems = new List<CartItem>
            {
                new CartItem { Id = 1, Anime = anime1, Quantity = 1, CartId = "cart1" }
            };

            var orders = new List<Order>();
            var orderItems = new List<OrderItem>();

            var mockOrderDbSet = orders.BuildMockDbSet();
            var mockOrderItemDbSet = orderItems.BuildMockDbSet();

            mockOrderDbSet.Setup(d => d.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
                .Callback<Order, CancellationToken>((o, _) => orders.Add(o));
            mockOrderItemDbSet.Setup(d => d.AddAsync(It.IsAny<OrderItem>(), It.IsAny<CancellationToken>()))
                .Callback<OrderItem, CancellationToken>((oi, _) => orderItems.Add(oi));

            _mockContext.Setup(x => x.Set<Order>()).Returns(mockOrderDbSet.Object);
            _mockContext.Setup(x => x.Set<OrderItem>()).Returns(mockOrderItemDbSet.Object);
            _mockContext.Setup(x => x.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            await _orderService.StoreOrderAsync(cartItems, "testuser", "testuser@example.com");

            Assert.Single(orders);
            Assert.Equal("testuser", orders[0].UserId);
            Assert.Equal("testuser@example.com", orders[0].Email);

            Assert.Single(orderItems);
            Assert.Equal(anime1.Id, orderItems[0].AnimeId);
            Assert.Equal(1, orderItems[0].Quantity);
        }
    }
}