using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MGGameLibrary
{
    public abstract class HierarchicalState<TNode, TEdge> : IState
    where TNode : IState
    where TEdge : IStateTransition
    {
        protected FiniteStateMachine<TNode, TEdge> SubStateMachine;

        public virtual void OnEnter()
        {
        }

        public virtual void OnExit()
        {
        }

        public virtual void OnUpdate(float seconds)
        {
            SubStateMachine?.Update(seconds);
        }
    }
}
