using System;
using Night_at_the_museum.Classes;

namespace Night_at_the_museum.Tests;

public class ArtTests
{
    [Fact]
    public void ArtworkTest_DoesContainArtwork()
    {
        // Arrange
        Artwork testArtwork = new Artwork("TEST");
        Art containsArtwork = new Art("Test art", testArtwork);

        // Act
        var result = containsArtwork.Painting;

        // Assert
        Assert.IsType<Artwork>(result);
    }

    [Fact]
    public void ArtList_NoEmptyList()
    {
        // Arrange
        Artwork testArtwork = new Artwork("TEST");
        Art isArt = new Art("Test art", testArtwork);
        List<Art> artList = new List<Art>();
        artList.Add(isArt);

        // Act
        var result = artList.Count();

        // Assert
        Assert.NotEqual(0, result);
    }
}
