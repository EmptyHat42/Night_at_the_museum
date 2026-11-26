using System;
using Night_at_the_museum.Classes;

namespace Night_at_the_museum.Tests;

public class ArtTests
{
    /*    [Fact] public void Rooms_AddRoomShouldNotDuplicate() //Vi kollar så att man inte kan spara dubletter av rum
    {
        //Arrange - Skapar rum-objekten
        Room entrance = new Room("Entré");
        Room corridor = new Room("Korridor");

        //Act - Försöker lägga till samma rum två gånger
        entrance.AddRoom(corridor);
        entrance.AddRoom(corridor);

        //Assert - Kollar så att listan bara innehåller ett rum.
        Assert.Single(entrance.AdjacentRooms); 
        
    }
    */




    /////////////////////////////////////////////////////////////////////////////
    // First tests, Just for practice, not going to be used

    /*
    [Fact]
    public void ArtworkTest_DoesContainArtwork()
    {
        // Arrange
        Artwork testArtwork = new Artwork("TEST");
        Art containsArtwork = new Art("Test art", testArtwork, "Test Artist");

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
        Art isArt = new Art("Test art", testArtwork, "Test Artist");
        List<Art> artList = new List<Art>();
        artList.Add(isArt);

        // Act
        var result = artList.Count();

        // Assert
        Assert.NotEqual(0, result);
    }

    [Fact]
    public void ArtistName_MustContainName()
    {
        Artwork testArtwork = new Artwork("TEST");
        // Arrange
        Art hasArtist = new Art("Test art", testArtwork, "");

        // Act
        var result = hasArtist.Artist; // Ska anropa en metod
        
        // Assert
        Assert.NotEqual("", result);
    }
    */
    /////////////////////////////////////////////////////////////////////////////

}
