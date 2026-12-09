using MGGameLibrary;
using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BossBattle
{
    public class Player : ICollidable
    {
        public Circle _circle;
        public Vector2 Position;
        private const float DISC_RADIUS = 20f;
        private const float Speed = 200f;

        public Player(Vector2 position)
        {
            Position = position;
            _circle = new Circle(Position, DISC_RADIUS);
        }

        public Shape Shape
        {
            get { return _circle; }
        }

       
        public bool CollidesWith(ICollidable other)
        {
            throw new NotImplementedException();
        }

        public bool CollidesWith(ICollidable other, ref Vector2 collisionNormal)
        {
            throw new NotImplementedException();
        }

        public void Update(float seconds)
        {
            Vector2 direction = Vector2.Zero;

            KeyboardState keyboard = Keyboard.GetState();

            if (keyboard.IsKeyDown(Keys.W))
                direction.Y--;

            if (keyboard.IsKeyDown(Keys.S))
                direction.Y++;

            if (keyboard.IsKeyDown(Keys.A))
                direction.X--;

            if (keyboard.IsKeyDown(Keys.D))
                direction.X++;

            if (direction != Vector2.Zero)
            {
                direction.Normalize();
            }

            _circle.Position += direction * Speed * seconds;
        }
    }
}
