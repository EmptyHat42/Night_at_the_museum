using System;

namespace Night_at_the_museum;

public class Room
{
    // Constructor for room object
    // name, adjacent rooms(1, 2?, 3?, 4?), what art exists'

    // ?? Method - Show artwork ?? //
    // ?? Method - navigation menu? opens list, change object ?? //


    //Enkel boilerplate för AddRoom testet
    public string Name { get; }
    public List<Room> AdjacentRooms { get; } = new();
    public List<Art> ArtInRoom { get; } = new();

    public Room(string name) //Konstructor
    {
        Name = name;
    }
    public void AddRoom(Room room)
    {
        //Här ska man kunna addera ett rum sen
    }

    public void AddArt(Art art)
    {
        // You will add art to a list here
    }

    //Test för att se att xUnit fungerar. Detta ska ej behållas
    public static int Add(int a, int b)
    {
        return a + b;
    }
}
