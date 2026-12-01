using System;

namespace Night_at_the_museum.Classes;

public class Room
{
    // ?? Method - Show artwork ?? //
    // ?? Method - navigation menu? opens list, change object ?? //

    public string Name { get; set;}
    public List<Room> AdjacentRooms { get; } = new();
    public List<Art> ArtInRoom { get; } = new();

    //Konstruktor innehåller bara rumsnamn för det är det enda vi vill kunna ändra namn på.
    public Room(string name)
    {
        Name = name;
    }



    public void AddArt(Art art)
    {
        // You will add art to a list here
        ArtInRoom.Add(art);
        
    }
    public void AddRoom(Room room)
    {
        //Lägger bara till rum ifall det inte redan finns på listan.
        //Skapar en dubbelriktad koppling mellan rummen.
        if (!AdjacentRooms.Contains(room))
        {
            AdjacentRooms.Add(room);
            room.AdjacentRooms.Add(this);
        }
    }

    //Skriver ut en lista med anknutna rum
    public void PrintAdjacentRooms()
    {
        foreach(Room room in AdjacentRooms)
        {
            Console.WriteLine(room.Name);
        }
    }
}