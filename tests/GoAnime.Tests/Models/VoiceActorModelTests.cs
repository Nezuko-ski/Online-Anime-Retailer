using Xunit;
using GoAnime.Domain.Models;
using System.Collections.Generic;

namespace GoAnime.Tests.Models
{
    public class VoiceActorModelTests
    {
        [Fact]
        public void CreateVoiceActor_WithValidData_ShouldCreateSuccessfully()
        {
            // Arrange & Act
            var voiceActor = new VoiceActor
            {
                Id = 1,
                FullName = "Jouji Nakata",
                ProfilePictureURL = "https://example.com/junichi.jpg",
                Bio = "A famous Japanese voice actor known for his deep voice."
            };

            // Assert
            Assert.Equal(1, voiceActor.Id);
            Assert.Equal("Jouji Nakata", voiceActor.FullName);
            Assert.Equal("https://example.com/junichi.jpg", voiceActor.ProfilePictureURL);
            Assert.Equal("A famous Japanese voice actor known for his deep voice.", voiceActor.Bio);
        }

        [Fact]
        public void VoiceActorBio_WithEmptyString_ShouldStoreValue()
        {
            // Arrange & Act
            var voiceActor = new VoiceActor
            {
                Id = 1,
                FullName = "Test Actor",
                ProfilePictureURL = "https://example.com/test.jpg",
                Bio = ""
            };

            // Assert
            Assert.Empty(voiceActor.Bio);
        }

        [Fact]
        public void VoiceActorWithAnimes_ShouldMaintainRelationship()
        {
            // Arrange
            var voiceActor = new VoiceActor
            {
                Id = 1,
                FullName = "Test Actor",
                ProfilePictureURL = "https://example.com/test.jpg",
                Bio = "Test biography",
                VoiceActors_Anime = new List<VoiceActor_Anime>()
            };

            var anime = new Anime { Id = 1, Name = "Test Anime" };
            var voiceActorAnime = new VoiceActor_Anime
            {
                VoiceActorId = voiceActor.Id,
                VoiceActor = voiceActor,
                AnimeId = anime.Id,
                Anime = anime
            };

            voiceActor.VoiceActors_Anime.Add(voiceActorAnime);

            // Act & Assert
            Assert.NotNull(voiceActorAnime.VoiceActor);
            Assert.Equal(voiceActor.Id, voiceActorAnime.VoiceActorId);
            Assert.Contains(voiceActorAnime, voiceActor.VoiceActors_Anime);
            Assert.Single(voiceActor.VoiceActors_Anime);
        }

        [Fact]
        public void VoiceActorProfilePictureURL_ShouldStoreURL()
        {
            // Arrange & Act
            var pictureUrl = "https://example.com/voiceactor.jpg";
            var voiceActor = new VoiceActor
            {
                Id = 1,
                FullName = "Test Actor",
                ProfilePictureURL = pictureUrl,
                Bio = "Biography"
            };

            // Assert
            Assert.Equal(pictureUrl, voiceActor.ProfilePictureURL);
        }
    }
}
