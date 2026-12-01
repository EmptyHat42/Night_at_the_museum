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
            Console.WriteLine("Which room would you like to go to? ");
            currentRoom.PrintAdjacentRooms();
            Console.WriteLine("Press 0 to return to menu.");
            
            int choice = UserInput();
            Console.WriteLine($"You pressed {choice}");

            if(choice >= 1 && choice <= currentRoom.AdjacentRooms.Count) //choice får inte vara mindre eller större än listan
            {
                //Uppdaterar currentroom med användarens val
                currentRoom = currentRoom.AdjacentRooms[choice - 1]; //måste ta -1 för att listor börjar på 0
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
        Console.Write("Press a key: ");
        char key = Console.ReadKey(true).KeyChar;

        if(int.TryParse(key.ToString(), out int choice))
        {
            return choice;
        }
        //Om userinput ej går att konvertera till int så returneras -1 istället
        return -1; 
    }

}
