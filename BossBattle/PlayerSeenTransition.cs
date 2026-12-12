using MGGameLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BossBattle
{
    public class PlayerSeenTransition : IStateTransition
    {
        private Enemy enemy;
        private Player player;

        public PlayerSeenTransition(Enemy enemy, Player player)
        {
            this.enemy = enemy;
            this.player = player;
        }

        public bool ToTransition()
        {
            return enemy.CanSeePlayer(player);
        }
    }
}
