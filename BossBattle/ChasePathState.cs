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

        public List<PathNode> path;
        private int currentNodeIndex;

        public bool PathComplete { get; private set; }


        public ChasePathState(Enemy enemy, Player player) : base(enemy)
        {
            this.player = player;
            targetPoint = enemy._circle.Centre;
        }

        public override void OnUpdate(float seconds)
        {

            if (currentNodeIndex >= path.Count)
            {
                PathComplete = true;
            }

            Vector2 direction = targetPoint - Enemy._circle.Centre;

            if(direction != Vector2.Zero)
            {
                direction.Normalize();
            }
             

            Enemy._circle.Position += direction * Enemy.SPEED * seconds;

            if (Vector2.Distance(Enemy._circle.Centre, targetPoint) < 5f)
            {
                currentNodeIndex++;

                if (currentNodeIndex < path.Count)
                {
                    targetPoint = path[currentNodeIndex].Position;
                }
            }




        }

        public override void OnEnter()
        {
            
            PathComplete = false;
            PathNode enemyNode = Enemy.GetClosestNode(Enemy._circle.Centre, Enemy.game.pathNodes);

            PathNode playerNode = Enemy.GetClosestNode(player._circle.Centre, Enemy.game.pathNodes);

            path = Enemy.FindPath(enemyNode, playerNode);

            currentNodeIndex = 0;

            targetPoint = path[0].Position;
            

            Enemy.ChasePathTarget = targetPoint;


            //Enemy.game._backgroundColour = Color.DarkRed;

            
        }
    }
}
