using Raylib_cs;
using System.Collections.Generic;
using System.Numerics;

namespace SpaceInvation.Sprite
{
    public class Sprite
    {
        private Texture2D _texture;
        public int Width;
        public int Height;
        public Rectangle Rect;
        public int HorizontalCenter;
        public int VerticalCenter;
        public int PosX { get; set; }
        public int PosY { get; set; }
        public float Rotation = 0.0f;
        public float Scale = 1.0f;
        public float Acceleration = 0.0f;
        public float Friction = 0.0f;
        public float ActualSpeed = 0.0f;
        public float MaxSpeed = 0.0f;
        public float Direction = 0.0f;
        public bool IsActive = true;
        public bool IsVisible = true;

        public void SetTexture(Texture2D texture)
        {
            _texture = texture;
            Width = texture.Width;
            Height = texture.Height;
            Rect = new Rectangle(0, 0, Width, Height);
            HorizontalCenter = Width / 2;
            VerticalCenter = Height / 2;
        }

        public void SetPos(int x, int y)
        {
            PosX = x;
            PosY = y;
        }

        public void Move(float dirX, float dirY)
        {
            if (dirX != 0 || dirY != 0)
            {
                Direction = System.MathF.Atan2(dirY, dirX) * (180.0f / System.MathF.PI);
                ActualSpeed += Acceleration;
            }
        }

        public void UpdateMovement(){
            ActualSpeed = ActualSpeed > MaxSpeed ? MaxSpeed : ActualSpeed;

            PosX += (int)(ActualSpeed * System.MathF.Cos(Direction * (System.MathF.PI / 180.0f)));
            PosY += (int)(ActualSpeed * System.MathF.Sin(Direction * (System.MathF.PI / 180.0f)));

            if (ActualSpeed > 0){
                ActualSpeed -= Friction;
            }
            else{
                ActualSpeed = 0;
            }
        }

        public virtual void Update()
        {
            
        }

        public virtual void Draw()
        {
            if (IsVisible && Width > 0 && Height > 0)
            {
                Raylib.DrawTextureEx(_texture, new Vector2(PosX, PosY), Rotation, Scale, Color.White);
            }
        }
    }
}