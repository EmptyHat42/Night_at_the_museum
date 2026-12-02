using System;
using System.Xml.Serialization;

namespace Night_at_the_museum.Classes;

public static class Nav
{
    public static Room ChangeRoom(Room currentRoom)
    {
        while (true){
            Console.Clear();
            Console.WriteLine("You are currently in: " + currentRoom.Name);
            Console.WriteLine();

            //Skriver ut en numrerad rumslista.
            Console.WriteLine("Which room would you like to go to?");

            currentRoom.PrintAdjacentRooms();
            Console.WriteLine("\n0: Return to menu.");
            
            int choice = UserInput();

            if(choice >= 1 && choice <= currentRoom.AdjacentRooms.Count) //choice får inte vara mindre eller större än listan
            {
                //Uppdaterar currentroom med användarens val
                currentRoom = currentRoom.AdjacentRooms[choice - 1]; //måste ta -1 för att listor börjar på 0
                
                //Om man vill testa att stanna i Nav och gå runt i hela museet kan man kommentera ut denna
                return currentRoom;
            }
            else if(choice == 0) 
            {
                //Återvänd till menyn
                return currentRoom;
            }
            else
            {
                Console.WriteLine("Invalid key. Press any key to try again.");
                Console.ReadKey();
            }
        }
    }
    private static int UserInput()
    {
        Console.WriteLine("\nPress a key to make your choice: ");
        char key = Console.ReadKey(true).KeyChar;

        //Returnerar int choice om key går att konvertera till int
        if(int.TryParse(key.ToString(), out int choice))
        {
            return choice;
        }
        //Om userinput ej går att konvertera till int så returneras -1 istället. -1 räknas kommer att räknas som invalid key.
        return -1; 
    }

}
