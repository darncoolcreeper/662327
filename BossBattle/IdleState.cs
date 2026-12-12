using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BossBattle
{
    public class IdleState : EnemyState
    {
        public IdleState(Enemy enemy)
            : base(enemy)
        {
        }
    }
}
