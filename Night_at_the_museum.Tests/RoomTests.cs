using System;

namespace Night_at_the_museum.Tests;

public class RoomTests
{
    [Fact]
    public void Add_ShouldReturnCorrectSum()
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
}
