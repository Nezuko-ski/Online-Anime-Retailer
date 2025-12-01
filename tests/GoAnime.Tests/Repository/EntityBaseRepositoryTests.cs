using GoAnime.Domain.Models;
using GoAnime.Infrastructure;
using GoAnime.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using MockQueryable.Moq;
using Moq;
using Moq.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace GoAnime.Tests.Repository
{
    public class EntityBaseRepositoryTests
    {
        private readonly Mock<AnimeDbContext> _mockContext;
        private readonly EntityBaseRepository<Anime> _repository;

        public EntityBaseRepositoryTests()
        {
            _mockContext = new Mock<AnimeDbContext>(new DbContextOptionsBuilder<AnimeDbContext>().Options);
            _repository = new EntityBaseRepository<Anime>(_mockContext.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllAnimes()
        {
            // Arrange
            var animes = new List<Anime>
            {
                new Anime { Id = 1, Name = "Naruto", Price = 29.99d },
                new Anime { Id = 2, Name = "One Piece", Price = 39.99d },
                new Anime { Id = 3, Name = "Bleach", Price = 34.99d }
            };

            _mockContext.Setup(x => x.Set<Anime>()).ReturnsDbSet(animes);

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
            Assert.Contains(result, a => a.Name == "Naruto");
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_ShouldReturnAnime()
        {
            // Arrange
            var animes = new List<Anime>
            {
                new Anime { Id = 1, Name = "Naruto", Price = 29.99d },
                new Anime { Id = 2, Name = "One Piece", Price = 39.99d }
            };

            _mockContext.Setup(x => x.Set<Anime>()).ReturnsDbSet(animes);

            // Act
            var result = await _repository.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Naruto", result.Name);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
        {
            // Arrange
            var animes = new List<Anime>
            {
                new Anime { Id = 1, Name = "Naruto", Price = 29.99d }
            };

            _mockContext.Setup(x => x.Set<Anime>()).ReturnsDbSet(animes);

            // Act
            var result = await _repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddAsync_ShouldAddAnimeToDatabase()
        {
            // Arrange
            var animes = new List<Anime>();
            var mockDbSet = animes.BuildMockDbSet();
            _mockContext.Setup(x => x.Set<Anime>()).Returns(mockDbSet.Object);
            _mockContext.Setup(x => x.SaveChangesAsync(default)).ReturnsAsync(1);

            var newAnime = new Anime { Id = 1, Name = "New Anime", Price = 49.99d };

            // Act
            await _repository.AddAsync(newAnime);

            // Assert
            _mockContext.Verify(x => x.SaveChangesAsync(default), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_ShouldDeleteAnime()
        {
            var options = new DbContextOptionsBuilder<AnimeDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new AnimeDbContext(options);

            context.Set<Anime>().Add(new Anime { Id = 1, Name = "Naruto", Price = 29.99d });
            await context.SaveChangesAsync();

            var repository = new EntityBaseRepository<Anime>(context);

            // Act
            await repository.DeleteAsync(1);

            // Assert: the entity is actually gone
            var remaining = await repository.GetAllAsync();
            Assert.Empty(remaining);
        }
    }
}