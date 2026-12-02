using System.IO.Pipelines;
using Night_at_the_museum;
using Night_at_the_museum.Classes;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, Group 1!");
        Museum.CreateRoomConnections(); //Skapar vägarna mellan alla rummen.

        Room currentRoom = Museum.Entrance; //Vi börjar i entrén.
        Menu.StartMenu(currentRoom);

        //Uppdaterar currentRoom till ChangeRooms returvärde.
        //Denna bör ju ligga inuti Menu-klassen sen
        //currentRoom = Nav.ChangeRoom(currentRoom);

        //Här ser vi att currentRoom har fått ett nytt värde trots att vi är tillbaka i program.cs
        Console.WriteLine($"Om du ser denna är du tillbaka i program.cs och du står i {currentRoom.Name}");

        Console.WriteLine("Press any button to leave the museum.");
        Console.ReadKey();

        //Menu.StartMenu(currentRoom);

    }
}