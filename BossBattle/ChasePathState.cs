using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BossBattle
{
    public class ChasePathState : EnemyState
    {
        private Player player;

        public Vector2 targetPoint;

        public List<Vector2> path;

        public ChasePathState(Enemy enemy, Player player) : base(enemy)
        {
            this.player = player;
            targetPoint = enemy._circle.Centre;
        }

        public override void OnUpdate(float seconds)
        {
            

            Vector2 direction = targetPoint - Enemy._circle.Centre;

            if(direction != Vector2.Zero)
            {
                direction.Normalize();
            }
             

            Enemy._circle.Position += direction * Enemy.SPEED * seconds;
        }

        public override void OnEnter()
        {
            Rectangle obstacle = Enemy.game.obstacles[0];

            targetPoint = new Vector2(obstacle.Right + 30, obstacle.Bottom + 30);


            Enemy.game._backgroundColour = Color.DarkRed;

            Enemy.ChasePathTarget = targetPoint;
        }
    }
}
