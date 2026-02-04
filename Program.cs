using Raylib_cs;
using SpaceInvation.Sprite;
using System.Numerics;

namespace SpaceInvation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Raylib.InitWindow(600, 800, "Space Invation");
            Raylib.SetTargetFPS(60);

            BaseLevel Level_1 = new();

            while (!Raylib.WindowShouldClose())
            {
                // Drawing
                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.Black);

                Level_1.MainLoop();

                Raylib.EndDrawing();
            }

            Level_1.Dispose();

            Raylib.CloseWindow();
        }
    }
}