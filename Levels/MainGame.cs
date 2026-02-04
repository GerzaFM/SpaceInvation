using Raylib_cs;
using System.Numerics;
using System.Collections.Generic;

namespace SpaceInvation.Sprite
{
    public class BaseLevel
    {
        protected List<Sprite> _sprites = [];
        private Sprite Player;
        private Texture2D NaveTexture;
        private Texture2D BulletTexture;
        private Texture2D Enemy1Texture;

        public BaseLevel()
        {
            LoadTextures();

            Player = new();
            Player.SetTexture(NaveTexture);
            Player.SetPos((Constants.SCREEN_WIDTH / 2) - Player.HorizontalCenter, Constants.SCREEN_HEIGHT - 100);
            _sprites.Add(Player);
        }

        public void MainLoop()
        {   
            HandleInput();

            Update();
            Draw();
        }

        public void Update()
        {
            foreach (Sprite sprite in _sprites)
            {
                sprite.Update();
            }
        }

        public void Draw()
        {
            foreach (Sprite sprite in _sprites)
            {
                sprite.Draw();
            }
        }

        public void Dispose()
        {
            Raylib.UnloadTexture(NaveTexture);
            Raylib.UnloadTexture(BulletTexture);
            Raylib.UnloadTexture(Enemy1Texture);
        }

        private void LoadTextures()
        {
            NaveTexture = Raylib.LoadTexture("img/Nave.png");
            BulletTexture = Raylib.LoadTexture("img/Bullet.png");
            Enemy1Texture = Raylib.LoadTexture("img/Enemy1.png");
        }

        private void HandleInput()
        {
            int axisX = 0;
            int axisY = 0;

            if (Raylib.IsKeyDown(KeyboardKey.D)) axisX += 1;
            if (Raylib.IsKeyDown(KeyboardKey.A)) axisX -= 1;
            if (Raylib.IsKeyDown(KeyboardKey.W)) axisY -= 1;
            if (Raylib.IsKeyDown(KeyboardKey.S)) axisY += 1;

            Player.Move(axisX, axisY);
        }
    }
}