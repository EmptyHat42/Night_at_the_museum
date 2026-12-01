using System;
using Night_at_the_museum.Classes;

namespace Night_at_the_museum.Tests;

public class MenuTests
{
    [Fact]
    public void NavigationMenu_ShouldNotReturnInitialRoom()
    {
        //Arrange
        Room roomA = new Room("Room A");
        Room roomB = new Room("Room B");
        Room currentRoom = roomA;
        

        // Act
        currentRoom = Menu.NavigationMenu(currentRoom);

        // Assert
        Assert.NotEqual(roomA, currentRoom);

    }
}
