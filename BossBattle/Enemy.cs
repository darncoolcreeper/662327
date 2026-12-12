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
        public Vector2 ChasePathTarget { get; set; }
        public Game1 game;
        public Enemy(Vector2 position, Player player, Game1 game)
        {
            this.game = game;
            _circle = new Circle(position, 20);


            IdleState idle = new IdleState(this);

            ChaseState chase = new ChaseState(this, player);

            CombatState combat = new CombatState(this, player);

            SparseGraph<EnemyState, IStateTransition> graph = new();

            graph.AddEdge(idle, new PlayerSeenTransition(this, player), combat);

            fsm = new FiniteStateMachine<EnemyState, IStateTransition>(graph, idle);
        }

        

        public void Update(Player player, float seconds)
        {
            fsm.Update(seconds);
        }

        public bool CanSeePlayer(Player player)
        {
            return Vector2.Distance(player._circle.Centre, _circle.Centre) < 100;
        }

        public bool HasDirectPathToPlayer(Player player)
        {

            LineSegment sightLine =new LineSegment(_circle.Centre, player._circle.Centre);
            foreach (Rectangle obstacle in game.obstacles)
            {
                if (LineIntersectsRectangle(sightLine, obstacle))
                {
                    return false;
                }
            }

            return true;
        }

        bool LineIntersectsRectangle(LineSegment line, Rectangle rect)
        {
            return LineIntersectsLine(line.Start, line.End, rect.Location.ToVector2(), new Vector2(rect.Right, rect.Top))
            ||
                   LineIntersectsLine(line.Start, line.End, new Vector2(rect.Right, rect.Top), new Vector2(rect.Right, rect.Bottom))
            ||
                   LineIntersectsLine(line.Start, line.End, new Vector2(rect.Right, rect.Bottom), new Vector2(rect.Left, rect.Bottom))
            ||
                   LineIntersectsLine(line.Start, line.End, new Vector2(rect.Left, rect.Bottom), rect.Location.ToVector2());
        }

        private bool LineIntersectsLine(Vector2 p1,Vector2 p2,Vector2 p3,Vector2 p4)
        {
            float denominator =
                (p4.Y - p3.Y) * (p2.X - p1.X) -
                (p4.X - p3.X) * (p2.Y - p1.Y);

            if (Math.Abs(denominator) < 0.0001f)
            {
                return false;
            }

            float ua =
                ((p4.X - p3.X) * (p1.Y - p3.Y) -
                 (p4.Y - p3.Y) * (p1.X - p3.X))
                / denominator;

            float ub =
                ((p2.X - p1.X) * (p1.Y - p3.Y) -
                 (p2.Y - p1.Y) * (p1.X - p3.X))
                / denominator;

            return ua >= 0f && ua <= 1f &&
                   ub >= 0f && ub <= 1f;
        }
    }
}
