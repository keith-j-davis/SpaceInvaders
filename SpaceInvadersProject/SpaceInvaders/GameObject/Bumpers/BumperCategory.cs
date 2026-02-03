using System;
using System.Diagnostics;

namespace SE456
{
    abstract public class BumperCategory : Leaf
    {
        public enum Type
        {
            BumperGroup,
            Right,
            Left,

            Uninitialized
        }

        protected BumperCategory(GameObject.Name gameName, SpriteGame.Name spriteName, float _x, float _y, WallCategory.Type _type)
        : base(gameName, spriteName, _x, _y)
        {
            BumperType = _type;
        }

        ~BumperCategory()
        {
        }

        public WallCategory.Type GetCategoryType()
        {
            return this.BumperType;
        }

        // Data ----------
        protected WallCategory.Type BumperType;

    }
}
