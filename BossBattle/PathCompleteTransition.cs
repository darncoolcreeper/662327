using MGGameLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BossBattle
{
    public class PathCompleteTransition : IStateTransition
    {
        private ChasePathState chasePathState;

        public PathCompleteTransition(ChasePathState chasePathState)
        {
            this.chasePathState = chasePathState;
        }

        public bool ToTransition()
        {
            return chasePathState.PathComplete;
        }
    }
}
