using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BossBattle
{
    public class ChaseState : EnemyState
    {
        private Player player;

        public ChaseState(Enemy enemy, Player player) : base(enemy)
        {
            this.player = player;
        }

        public override void OnUpdate(float seconds)
        {
            Vector2 direction = player._circle.Centre - Enemy._circle.Centre;

            if (direction != Vector2.Zero)
            {
                direction.Normalize();
            }

            Enemy._circle.Position += direction * Enemy.SPEED * seconds;
        }

        public override void OnEnter()
        {
            //Enemy.game._backgroundColour = Color.CornflowerBlue;
        }
    }
}
