using System;
using System.Security.Cryptography.X509Certificates;

namespace Night_at_the_museum.Classes;

public static class Museum
{
    //Här skapas alla rum i museet. Name är det enda attributet som anges.
    public static Room entrance = new Room("Entre");
    public static Room corridor = new Room("Korridor");
    public static Room greenRoom = new Room("Gröna rummet");
    public static Room redRoom = new Room("Röda rummet");
    public static Room blueRoom = new Room("Blå rummet");
    public static Room purpleRoom = new Room("Lila rummet");
    public static Room blackRoom = new Room("Svarta rummet");
    public static Room whiteRoom = new Room("Vita rummet");

    //I den här metoden kopplas de olika rummen samman.
    public static void CreateRoomConnections()
    {
        //När man lägger till ett rum blir kopplingen dubbelriktad.
        entrance.AddRoom(corridor);
        corridor.AddRoom(greenRoom);
        greenRoom.AddRoom(redRoom);
        greenRoom.AddRoom(blueRoom);
        redRoom.AddRoom(purpleRoom);
        purpleRoom.AddRoom(blueRoom);
        blueRoom.AddRoom(blackRoom);
        blueRoom.AddRoom(whiteRoom);
    }

    // Method to create all Art


}
