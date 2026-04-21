using wolf3d.Core;

namespace wolf3d;

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "wolf3d";
        Console.CursorVisible = false;
        
        Game game = new Game();
        game.Start();
    }
}