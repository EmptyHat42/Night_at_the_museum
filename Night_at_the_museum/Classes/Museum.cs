using System;
using System.Security.Cryptography.X509Certificates;

namespace Night_at_the_museum.Classes;

public static class Museum
{
    //Här skapas alla rum i museet. Name är det enda attributet som anges.
    public static Room Entrance = new Room("Entre");
    public static Room Corridor = new Room("Korridor");
    public static Room GreenRoom = new Room("Gröna rummet");
    public static Room RedRoom = new Room("Röda rummet");
    public static Room BlueRoom = new Room("Blå rummet");
    public static Room PurpleRoom = new Room("Lila rummet");
    public static Room BlackRoom = new Room("Svarta rummet");
    public static Room WhiteRoom = new Room("Vita rummet");

    //I den här metoden kopplas de olika rummen samman.
    public static void CreateRoomConnections()
    {
        //När man lägger till ett rum blir kopplingen dubbelriktad.
        Entrance.AddRoom(Corridor);
        Corridor.AddRoom(GreenRoom);
        GreenRoom.AddRoom(RedRoom);
        GreenRoom.AddRoom(BlueRoom);
        RedRoom.AddRoom(PurpleRoom);
        PurpleRoom.AddRoom(BlueRoom);
        BlueRoom.AddRoom(BlackRoom);
        BlueRoom.AddRoom(WhiteRoom);
    }

    // Method to create all Art


}
