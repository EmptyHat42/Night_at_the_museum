using System;
using System.Security.Cryptography.X509Certificates;

namespace Night_at_the_museum.Classes;

public static class Museum
{
    //Här skapas alla rum i museet. Name är det enda attributet som anges.
    public static Room Entrance = new Room("Entrance");
    public static Room Corridor = new Room("Corridor");
    public static Room GreenRoom = new Room("Green room");
    public static Room RedRoom = new Room("Red room");
    public static Room BlueRoom = new Room("Blue room");
    public static Room PurpleRoom = new Room("Purple room");
    public static Room BlackRoom = new Room("Black room");
    public static Room WhiteRoom = new Room("White room");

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
    public static Art DogsPlayingPoker = new Art(
        "Dogs Playing Poker",
        Artwork.dogsPlayingPoker,
        "Cassius Marcellus Coolidge",
        """
        Oil painting of dogs sitting around a table playing poker.
        Made somewhere between 1894 and 1910.
        """
        );

    public static Art MonaLisa = new Art(
        "Mona Lisa - La Gioconda (Monna Lisa)",
        Artwork.monaLisa,
        "Leonardo da Vinci",
        """
        Oil painting of (presumably) Lisa del Giocondo.
        Made somewhere between 1503 and 1506.
        """
    );
    public static Art TheLastSupper = new Art(
        "The Last Supper - Il Cenacolo (L'Ultima Cena)",
        Artwork.theLastSupper,
        "Leonardo da Vinci",
        """
        Mural in the monestary of Santa Maria Delle Grazie in Milan, Italy, 
        depicting Jesus and the 12 apostles at the last supper. 
        Made somewhere between 1495-1498.
        """
    );
    public static Art SundayAfternoon = new Art(
        """
        A Sunday Afternoon on the Island of La Grande Jatte -
        Un dimanche après-midi à l'Île de la Grande Jatte
        """,
        Artwork.sundayAfternoon,
        "Geroges Seurat",
        """
        Oil painting depicting Parisians at a park near the river Seine.
        Made somewhere between 1884-1886.
        """
    );
    public static Art CafeTerraceAtNight = new Art(
        "Café Terrace at Night - Café, le soir",
        Artwork.cafeTerraceAtNight,
        "Vincent van Gogh",
        "Oil painting of a coffee house in Arles, France. Made in 1888."
    );
    public static Art TripleSelfPortrait = new Art(
        "Triple Self-Portrait",
        Artwork.tripleSelfPortrait,
        "Norman Rockwell",
        """
        Oil painting depicting Norman Rockwell himself painting
        himself while looking at a mirror for reference. Made in 1960.
        """
    );
    public static Art ApertureLaboratories = new Art(
        "Aperture Laboratories Logo from Portal",
        Artwork.apertureLabs,
        "Mr Potato Man",
        """
        Ascii art depicting the logo for the fictional company
        Aperture Laboratories from the videgame series Portal.
        """
    );
    public static Art CompanionCube = new Art(
        "Weighted Companion Cube from Portal",
        Artwork.companionCube,
        "Mr Potato Man",
        """
        Ascii art depicting the iconic Weighted Companion Cube
        from the videogame series Portal
        """
    );
    public static Art Bulbasaur = new Art(
        "Pokémon 0001 Bulbasaur",
        Artwork.bulbasaur,
        "Mr Potato Man",
        """
        Ascii art of the pokémon Bulbasaur
        from the popular videogame series Pokémon.
        """
    );
    public static Art Ivysaur = new Art(
        "Pokemon 0002 Ivysaur",
        Artwork.ivysaur,
        "Mr Potato Man",
        """
        Ascii art of the pokémon Ivysaur
        from the popular videogame series Pokémon.
        """
    );
    public static Art Venusaur = new Art(
        "Pokemon 0003 Venusaur",
        Artwork.venusaur,
        "Mr Potato Man",
        """
        Ascii art of the pokémon Venusaur
        from the popular videogame series Pokémon.
        """
    );

    public static void AddArtToRoom()
    {
        WhiteRoom.AddArt(MonaLisa);
        PurpleRoom.AddArt(DogsPlayingPoker);
        PurpleRoom.AddArt(SundayAfternoon);
        PurpleRoom.AddArt(CafeTerraceAtNight);
        PurpleRoom.AddArt(TripleSelfPortrait);
        BlueRoom.AddArt(TheLastSupper);
        RedRoom.AddArt(Bulbasaur);
        RedRoom.AddArt(Ivysaur);
        RedRoom.AddArt(Venusaur);
        GreenRoom.AddArt(ApertureLaboratories);
        GreenRoom.AddArt(CompanionCube);
    }

    public static void BuildMuseum()
    {
        CreateRoomConnections();
        AddArtToRoom();
    }
}
