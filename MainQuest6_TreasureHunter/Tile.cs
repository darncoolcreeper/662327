using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MainQuest6_TreasureHunter
{
    public class Tile
    {
        public Rectangle OutLineRectangle;
        public Color OutLineColour;
        public Rectangle InFillRectangle;
        //public Color InFillColour;

        public Color InFillColour
        {
            get
            {
                switch (Type)
                {
                    case TileType.WALL:
                        return Color.HotPink;
                    case TileType.FOOD:
                        return Color.CadetBlue;
                    default:
                        return Color.White;
                }
            }
        }

        public TileType Type;
    }
}
