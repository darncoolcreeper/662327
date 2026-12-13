using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BossBattle
{
    public class PathNode
    {
        public Vector2 Position { get; }

        public PathNode(Vector2 position)
        {
            Position = position;
        }
    }
}
