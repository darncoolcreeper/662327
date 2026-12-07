using MGGameLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainQuest6_TreasureHunter
{
    public class NavMesh
    {
        public SparseGraph<NavMeshNode, NavMeshEdge> Graph;

        public NavMesh()
        {
            Graph = new SparseGraph<NavMeshNode, NavMeshEdge>();
        }
    }
}
