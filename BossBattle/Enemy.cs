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

        public const float SPEED = 50f;

        public bool seenPlayer = false;


        public Enemy(Vector2 position, Player player)
        {
            _circle = new Circle(position, 20);

            IdleState idle = new IdleState(this);

            ChaseState chase = new ChaseState(this, player);

            SparseGraph<EnemyState, IStateTransition> graph = new();

            graph.AddEdge(idle, new PlayerSeenTransition(this, player), chase);

            fsm = new FiniteStateMachine<EnemyState, IStateTransition>(graph, idle);
        }

        //public void Update(Player player, float seconds)
        //{
        //    if (CanSeePlayer(player))
        //    {
        //        Vector2 direction = player.Shape.Position - _circle.Position;

        //        if (direction != Vector2.Zero)
        //        {
        //            direction.Normalize();
        //        }

        //        _circle.Position += direction * SPEED * seconds;
        //    }

        //}

        public void Update(Player player, float seconds)
        {
            fsm.Update(seconds);
        }

        public bool CanSeePlayer(Player player)
        {
            return Vector2.Distance(player._circle.Centre, _circle.Centre) < 100;
        }

    }
}
