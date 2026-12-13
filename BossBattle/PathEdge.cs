using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BossBattle
{
    public class PathEdge
    {
        public float Cost { get; }

        public PathEdge(float cost)
        {
            Cost = cost;
        }
    }
}
