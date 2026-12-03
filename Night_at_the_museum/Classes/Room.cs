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
        if (!ArtInRoom.Contains(art))
        {
            ArtInRoom.Add(art);
        }
        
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
    public string PrintAdjacentRooms()
    {
        string roomList ="";
        //For-loop listar rummen med hjälp av indexnumret. Skrivs ut med indexnumret + 1 för korrekt nummergivning.
        for (int i = 0; i < AdjacentRooms.Count; i++)
        {
            roomList += $"{Environment.NewLine}{i+1}. {AdjacentRooms[i].Name}{Environment.NewLine}";
        }
        //Använder environment.Newline precis som i ShowBorder för radbrytning, \n fungerade inte på rätt sätt. 
        return roomList;
    }

    //Samma typ av metod fast för listan med Art. 
    public string PrintArtInRoom()
    {
        string artList = "";
        for (int i = 0; i < ArtInRoom.Count; i++)
        {
            artList +=$"{Environment.NewLine}{i+1}. {ArtInRoom[i].Title}{Environment.NewLine}"; 
        }
        //Samma här med Environment.NewLine
        return artList;
    }
}