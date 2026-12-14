using MGGameLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BossBattle
{
    public class CombatState : EnemyState
    {
        private FiniteStateMachine<EnemyState, IStateTransition> _combatFSM;
        private float shootTimer;
        public Player player;
        public CombatState(Enemy enemy, Player player) : base(enemy)
        {
            this.player = player;
            ChaseState chase = new ChaseState(enemy, player);

            ChasePathState chasePath = new ChasePathState(enemy, player);

            SparseGraph<EnemyState, IStateTransition> graph = new();

            graph.AddEdge(chase, new NoDirectPathTransition(enemy, player), chasePath);

            graph.AddEdge(chasePath, new DirectPathTransition(enemy, player), chase);

            graph.AddEdge(chasePath, new PathCompleteTransition(chasePath), chase);

            _combatFSM = new FiniteStateMachine<EnemyState, IStateTransition>(graph, chase);
        }

        public override void OnUpdate(float seconds)
        {
            shootTimer += seconds;

            if (shootTimer >= 1f)
            {
                Enemy.Shoot(player);
                shootTimer = 0f;
            }
            _combatFSM.Update(seconds);
        }
    }
}
