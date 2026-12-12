using MGGameLibrary;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BossBattle
{
    public class DirectPathTransition : IStateTransition
    {
        private Enemy enemy;
        private Player player;
        

        public DirectPathTransition(Enemy enemy, Player player)
        {
            this.enemy = enemy;
            this.player = player;
            
        }

        public bool ToTransition()
        {
            return enemy.HasDirectPathToPlayer(player);
        }
    }
}
