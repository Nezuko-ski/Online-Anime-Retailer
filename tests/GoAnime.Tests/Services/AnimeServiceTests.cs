using GoAnime.Core.Services;
using GoAnime.Core.ViewModels;
using GoAnime.Domain.Enums;
using GoAnime.Domain.Models;
using GoAnime.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MockQueryable.Moq;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace GoAnime.Tests.Services
{
    public class AnimeServiceTests
    {
        private readonly Mock<AnimeDbContext> _mockContext;
        private readonly AnimeService _animeService;

        public AnimeServiceTests()
        {
            _mockContext = new Mock<AnimeDbContext>(new DbContextOptionsBuilder<AnimeDbContext>().Options);
            _animeService = new AnimeService(_mockContext.Object);
        }

        [Fact]
        public async Task AddNewAnimeAsync_WithValidData_ShouldAddAnimeAndVoiceActors()
        {
            // Arrange
            var animes = new List<Anime>();
            var voiceActorAnimes = new List<VoiceActor_Anime>();

            var mockAnimeDbSet = animes.BuildMockDbSet();
            var mockVoiceActorAnimeDbSet = voiceActorAnimes.BuildMockDbSet();

            mockAnimeDbSet.Setup(x => x.AddAsync(It.IsAny<Anime>(), It.IsAny<CancellationToken>()))
                .Callback<Anime, CancellationToken>((anime, ct) => animes.Add(anime));
            mockVoiceActorAnimeDbSet.Setup(x => x.AddAsync(It.IsAny<VoiceActor_Anime>(), It.IsAny<CancellationToken>()))
                .Callback<VoiceActor_Anime, CancellationToken>((va, ct) => voiceActorAnimes.Add(va));

            _mockContext.Setup(x => x.Set<Anime>()).Returns(mockAnimeDbSet.Object);
            _mockContext.Setup(x => x.Set<VoiceActor_Anime>()).Returns(mockVoiceActorAnimeDbSet.Object);
            _mockContext.Setup(x => x.SaveChangesAsync(default)).ReturnsAsync(1);

            var newAnimeVm = new NewAnimeVM
            {
                Name = "Test Anime",
                Description = "A test anime",
                Price = 29.99d,
                StudioId = 1,
                ProducerId = 1,
                ImageURL = "http://example.com/image.jpg",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(12),
                AnimeGenre = AnimeGenre.Action,
                VoiceActorIds = new List<int> { 1, 2, 3 }
            };

            // Act
            await _animeService.AddNewAnimeAsync(newAnimeVm);

            // Assert
            Assert.Single(animes);
            Assert.Equal("Test Anime", animes[0].Name);
            Assert.Equal(29.99d, animes[0].Price);
            Assert.Equal(3, voiceActorAnimes.Count);
            _mockContext.Verify(x => x.SaveChangesAsync(default), Times.AtLeastOnce);
        }

        [Fact]
        public async Task GetAnimeByIdAsync_WithValidId_ShouldReturnAnimeWithRelations()
        {
            // Arrange
            var studio = new Studio { Id = 1, Name = "Studio A" };
            var producer = new Producer { Id = 1, FullName = "Producer A" };
            var voiceActor = new VoiceActor { Id = 1, FullName = "Voice Actor A" };

            var anime = new Anime
            {
                Id = 1,
                Name = "Naruto",
                Price = 29.99d,
                StudioId = 1,
                Studio = studio,
                ProducerId = 1,
                Producer = producer,
                VoiceActors_Anime = new List<VoiceActor_Anime>
                {
                    new VoiceActor_Anime { AnimeId = 1, VoiceActorId = 1, VoiceActor = voiceActor }
                }
            };

            var animes = new List<Anime> { anime }.BuildMockDbSet();

            _mockContext.Setup(x => x.Set<Anime>()).Returns(animes.Object);

            // Act
            var result = await _animeService.GetAnimeByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Naruto", result.Name);
            Assert.Equal(1, result.Id);
            Assert.NotNull(result.Studio);
            Assert.NotNull(result.Producer);
            Assert.NotEmpty(result.VoiceActors_Anime);
        }

        [Fact]
        public async Task GetAnimeByIdAsync_WithInvalidId_ShouldReturnNull()
        {
            // Arrange
            var animes = new List<Anime>
            {
                new Anime { Id = 1, Name = "Naruto", Price = 29.99d }
            }.BuildMockDbSet();

            _mockContext.Setup(x => x.Set<Anime>()).Returns(animes.Object);

            // Act
            var result = await _animeService.GetAnimeByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetNewAnimeDropdownValuesAsync_ShouldReturnAllDropdownValues()
        {
            // Arrange
            var studios = new List<Studio>
            {
               new Studio { Id = 1, Name = "Studio A" },
               new Studio { Id = 2, Name = "Studio B" }
            }.BuildMockDbSet();

            var producers = new List<Producer>
            {
                new Producer { Id = 1, FullName = "Producer A" },
                new Producer { Id = 2, FullName = "Producer B" }
            }.BuildMockDbSet();

            var voiceActors = new List<VoiceActor>
            {
                new VoiceActor { Id = 1, FullName = "Voice Actor A" },
                new VoiceActor { Id = 2, FullName = "Voice Actor B" }
            }.BuildMockDbSet();

            _mockContext.Setup(x => x.Set<Studio>()).Returns(studios.Object);
            _mockContext.Setup(x => x.Set<Producer>()).Returns(producers.Object);
            _mockContext.Setup(x => x.Set<VoiceActor>()).Returns(voiceActors.Object);

            // Act
            var result = await _animeService.GetNewAnimeDropdownValuesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Studios.Count);
            Assert.Equal(2, result.Producers.Count);
            Assert.Equal(2, result.VoiceActors.Count);
        }

        [Fact]
        public async Task UpdateAnimeAsync_WithValidData_ShouldUpdateAnimeAndVoiceActors()
        {
            // Arrange
            var anime = new Anime
            {
                Id = 1,
                Name = "Old Name",
                Description = "Old Description",
                Price = 19.99d,
                StudioId = 1,
                ProducerId = 1,
                ImageURL = "http://example.com/old.jpg",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(6),
                AnimeGenre = AnimeGenre.Drama
            };

            var animes = new List<Anime> { anime };
            var existingVoiceActors = new List<VoiceActor_Anime>
            {
                new VoiceActor_Anime { AnimeId = 1, VoiceActorId = 1 }
            };
            var mockExistingVoiceActorsDbSet = existingVoiceActors.BuildMockDbSet();
            var mockExistingAnimeDbSet = animes.BuildMockDbSet();

            _mockContext.Setup(x => x.Set<Anime>()).Returns(mockExistingAnimeDbSet.Object);
            _mockContext.Setup(x => x.Set<VoiceActor_Anime>()).Returns(mockExistingVoiceActorsDbSet.Object);

            mockExistingVoiceActorsDbSet.Setup(x => x.RemoveRange(It.IsAny<IEnumerable<VoiceActor_Anime>>()))
                .Callback<IEnumerable<object>>(eva =>
                {
                    foreach (var actor in eva.OfType<VoiceActor_Anime>().ToList())
                    {
                        existingVoiceActors.Remove(actor);
                    }
                });

            mockExistingVoiceActorsDbSet.Setup(v => v.AddAsync(It.IsAny<VoiceActor_Anime>(), It.IsAny<CancellationToken>()))
                .Callback<VoiceActor_Anime, CancellationToken>((va, ct) => existingVoiceActors.Add(va));

            _mockContext.Setup(x => x.SaveChangesAsync(default)).ReturnsAsync(1);

            var updatedAnimeVm = new NewAnimeVM
            {
                Id = 1,
                Name = "Updated Name",
                Description = "Updated Description",
                Price = 29.99d,
                StudioId = 2,
                ProducerId = 2,
                ImageURL = "http://example.com/new.jpg",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(12),
                AnimeGenre = AnimeGenre.Action,
                VoiceActorIds = new List<int> { 2, 3 }
            };

            // Act
            await _animeService.UpdateAnimeAsync(updatedAnimeVm);

            // Assert
            Assert.Equal("Updated Name", anime.Name);
            Assert.Equal("Updated Description", anime.Description);
            Assert.Equal(29.99d, anime.Price);
            Assert.Equal(2, anime.StudioId);
            Assert.Equal(2, anime.ProducerId);

            Assert.Equal(2, existingVoiceActors.Count);
            Assert.All(existingVoiceActors, va => Assert.Equal(1, va.AnimeId));
            Assert.Contains(existingVoiceActors, va => va.VoiceActorId == 2);
            Assert.Contains(existingVoiceActors, va => va.VoiceActorId == 3);

            _mockContext.Verify(x => x.SaveChangesAsync(default), Times.AtLeastOnce);
        }
    }
}