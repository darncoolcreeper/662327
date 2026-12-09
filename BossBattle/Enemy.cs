using MGGameLibrary;
using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BossBattle
{
    public class Enemy
    {
        public FiniteStateMachine<EnemyState, IStateTransition> fsm { get; private set; }
        public Circle _circle;

        private const float SPEED = 50f;

        public bool seenPlayer = false;


        public Enemy(Vector2 position)
        {
            _circle = new Circle(position, 20);
        }

        public void Update(Player player, float seconds)
        {
            if(CanSeePlayer(player))
            {
                Vector2 direction = player.Shape.Position - _circle.Position;

                if (direction != Vector2.Zero)
                {
                    direction.Normalize();
                }

                _circle.Position += direction * SPEED * seconds;
            }
            
        }

        public bool CanSeePlayer(Player player)
        {
            return Vector2.Distance(player._circle.Centre, _circle.Centre) < 300;
        }

    }
}
