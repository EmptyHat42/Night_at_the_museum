using System;
using System.Xml.Serialization;

namespace Night_at_the_museum.Classes;

public static class Nav
{
    public static Room ChangeRoom(Room currentRoom)
    {
        while (true){
            Console.Clear();

            string roomChoice = $"""
            
            You are currently in: {currentRoom.Name}

            Which room would you like to got to?

            {currentRoom.PrintAdjacentRooms() /*Skriver ut en numrerad rumslista.*/}
            0. Return to menu.

            """;

            Menu.ShowBorder(roomChoice, '|');
            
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
                Menu.InvalidInput();
            }
        }
    }
    public static int UserInput()
    {
        Console.Write("\nPress a key to make your choice: ");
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
