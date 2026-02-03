using System;
using System.Diagnostics;

namespace SE456
{
    abstract public class UfoCategory : Leaf
    {
        public enum Type
        {
            Ufo,
            UfoRoot,
            Unitialized
        }

        protected UfoCategory(GameObject.Name gameName, SpriteGame.Name spriteName, float _x, float _y)
        : base(gameName, spriteName, _x, _y)
        {
        }

        ~UfoCategory()
        {
        }



        // Data: ---------------
    }
}
