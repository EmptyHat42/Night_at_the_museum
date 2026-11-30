using System;
using Night_at_the_museum.Classes;

namespace Night_at_the_museum.Tests;

public class RoomTests
{
    [Fact]
    public void Add_ShouldReturnCorrectSum() //Ett fungerande test som ej ska behållas
    {
        //Arrange
        int a = 2;
        int b = 3;

        //Act
        int result = Room.Add(a, b);

        //Assert
        Assert.Equal(5, result);
        //Svaret ska bli 5 eftersom 2+3=5
    }

    [Fact]
    public void Rooms_BothRoomsShouldBeAddedToList() //Vi kollar så att rum läggs till i lista och att man kan gå åt båda hållen
    {

        //Arrange - Skapar rum-objekten
        Room entrance = new Room("Entré");
        Room corridor = new Room("Korridor");

        //Act - Kopplar ihop entré med korridor
        entrance.AddRoom(corridor);

        //Assert - Kollar att kopplingen har skapats åt båda hållen (man kan gå fram och tillbaka)
        Assert.Contains(corridor, entrance.AdjacentRooms);
        Assert.Contains(entrance, corridor.AdjacentRooms);

    }

    [Fact]
    public void Rooms_AddRoomShouldNotDuplicate() //Vi kollar så att man inte kan spara dubletter av rum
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

    [Fact]
    public void AddArt_NoDuplicateArt()
    {
        // Arrange
        Room testRoom = new Room("Test Room");
        
        Art dogs = new Art("Dogs playing poker", Artwork.dogsPlayingPoker, "Cassius Marcellus Coolidge", "Test Description");

        // Act
        testRoom.AddArt(dogs);
        testRoom.AddArt(dogs);

        // Assert
        Assert.Single(testRoom.ArtInRoom);
    }
}
