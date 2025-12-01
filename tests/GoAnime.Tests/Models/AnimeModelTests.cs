using Xunit;
using GoAnime.Domain.Models;
using GoAnime.Domain.Enums;
using System;

namespace GoAnime.Tests.Models
{
    public class AnimeModelTests
    {
        [Fact]
        public void CreateAnime_WithValidData_ShouldCreateSuccessfully()
        {
            // Arrange & Act
            var anime = new Anime
            {
                Id = 1,
                Name = "Naruto",
                Description = "A ninja anime",
                Price = 29.99d,
                ImageURL = "http://example.com/naruto.jpg",
                StartDate = new DateTime(2002, 10, 3),
                EndDate = new DateTime(2007, 2, 8),
                AnimeGenre = AnimeGenre.Action
            };

            // Assert
            Assert.Equal(1, anime.Id);
            Assert.Equal("Naruto", anime.Name);
            Assert.Equal(29.99d, anime.Price);
            Assert.Equal(AnimeGenre.Action, anime.AnimeGenre);
        }

        [Fact]
        public void AnimePrice_WithNegativeValue_ShouldStoreValue()
        {
            // Arrange & Act
            var anime = new Anime
            {
                Id = 1,
                Name = "Test Anime",
                Price = -10d
            };

            // Assert
            Assert.Equal(-10d, anime.Price);
        }

        [Fact]
        public void AnimeWithVoiceActors_ShouldMaintainRelationship()
        {
            // Arrange
            var anime = new Anime
            {
                Id = 1,
                Name = "Naruto",
                Price = 29.99d
            };

            var voiceActorAnime = new VoiceActor_Anime
            {
                AnimeId = anime.Id,
                Anime = anime
            };

            // Act & Assert
            Assert.NotNull(voiceActorAnime.Anime);
            Assert.Equal(anime.Id, voiceActorAnime.AnimeId);
        }
    }
}
