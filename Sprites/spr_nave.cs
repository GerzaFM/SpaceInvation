using Raylib_cs;

namespace SpaceInvation.Sprite
{
    public class Nave : Sprite
    {
        public Nave()
        {
            MaxSpeed = 5.0f;
            Acceleration = 0.8f;
            Friction = 0.5f;
            Direction = 0.0f;
        }

        override public void Update(){
            UpdateMovement();
        }
    }
}