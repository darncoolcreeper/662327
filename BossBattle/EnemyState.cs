using MGGameLibrary;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BossBattle
{
    public abstract class EnemyState : IState
    {
        protected Enemy Enemy;
        
        public EnemyState(Enemy enemy)
        {
            Enemy = enemy;
        }
        public virtual void OnEnter()
        {
            
        }

        public virtual void OnExit()
        {
            
        }

        public virtual void OnUpdate(float seconds)
        {
            
        }

    }
}
