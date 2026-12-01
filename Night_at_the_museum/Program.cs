using System.IO.Pipelines;
using Night_at_the_museum;
using Night_at_the_museum.Classes;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, Group 1!");
        Museum.CreateRoomConnections(); //Skapar vägarna mellan alla rummen.

        // Här ska man anropa Menyn

        Room currentRoom = Museum.Entrance; //Ändra rum här för att se en annan lista.
        //currentRoom.PrintAdjacentRooms(); //Skriver ut en lista med rummets anknytningar.

        Menu.StartMenu(currentRoom);
        
        // Call on start menu

        /*Console.WriteLine(Artwork.dogsPlayingPoker.Art);
        Console.WriteLine(Artwork.dogsPlayingPoker.WindowSize());
        Console.ReadKey();*/

        
        
        
        //Console.ReadKey();
    }
}