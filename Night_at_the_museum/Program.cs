using System.IO.Pipelines;
using Night_at_the_museum;
using Night_at_the_museum.Classes;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, Group 1!");

        Console.WriteLine(Museum.DogsPlayingPoker.Title);
        Console.WriteLine(Museum.DogsPlayingPoker.Artwork.Art);
        Console.WriteLine(Museum.DogsPlayingPoker.Artist);
        Console.WriteLine(Museum.DogsPlayingPoker.Description);
        Console.ReadKey();

        Museum.CreateRoomConnections(); //Skapar vägarna mellan alla rummen.

        // Här ska man anropa Menyn

        Room currentRoom = Museum.BlueRoom; //Ändra rum här för att se en annan lista.
        currentRoom.PrintAdjacentRooms(); //Skriver ut en lista med rummets anknytningar.
        
        Console.ReadKey();
    }
}