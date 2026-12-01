using System;
using System.Dynamic;
using System.Reflection;
using System.Reflection.Metadata;
using Night_at_the_museum.Classes;

namespace Night_at_the_museum.Classes;

public class Menu
{
    /*

    */
   
    public static void StartMenu()
    {
        
        string welcomeMessage = $"""
        Welcome to the museum!

        After this welcome message you will be able to explore
        this museum and to view the many artworks displayed in all the
        different rooms. 

        A few different options will be displayed on the screen
        and you can make your choices on where to go and what to look at
        by pressing the corresponding key for that specific choice. 

        Try it now by making your first choice!
        Do you wish to proceed and begin your visit to the museum?

        Press (1) for yes
        Press (2) for no. This will also exit the game.
        """;
        Console.WriteLine(welcomeMessage);
        Console.ReadKey();
    }

    public void RoomMenu(Room currentRoom) //blir det väl typ? Om jag inte tänker helknas
    {
        while (true)
        {
            //Kan göra val, skickas till andra metoder och tillbaka hit utan att avbryta while
            //Något specifikt val får avsluta while. 
            //Lämna rum, se på konst, avsluta spel
            ArtworkMenu(currentRoom);
        }
    }

    public int NavigationMenu()
    {
        int choice = 0; //Fast input och massa skit some händer.

        return choice;
    }


    public void ArtworkMenu(Room currentRoom) 
    {
        int artChoice = 0; //Fast här har vi input?
        while (true)
        {
            switch (artChoice)
            {
                //Kanske om man på något vis kan anpassa hur många cases det finns beroende
                //på hur många artwork ett rum har
            }
        }
    }

    public string ShowArtwork()
    {
        string artwork = "Här får man väl lägga til ascii art på något vis?"; //Kanske att det är public Art ShowArtwork eller nåt annat spännande...
        return artwork; 
    }

    


    // Instructions on how to navigate in the museum
    // Show what room you're in - Connect to navigation and artwork
    // Option to either change room or look at art
    // Show adjecent rooms
    // Show art - if exists
    // Back to menu functionality

        /*
        1: Go north
        2: Go south
        3: Go east
        4: Back to menu

        1: Artwork 1
        2: Artwork 2
        3: Back to menu
        */

        // Close program option - Exit the museum - Are you sure?


        // ?? Method - Show artwork ?? //
        // ?? Method - navigation menu? opens list, change object ?? //
        // ?? menu - pick room - green room - call green room - get list for adjacent rooms and artwork in green room ?? //
}
