//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    abstract public class ShieldCategory : Leaf
    {
        public enum Type
        {
            Root,
            Column,
            Brick,

            BrickTopLeft,
            BrickLeft,
            BrickMiddle,
            BrickBottomLeft,
            BrickBottomRight,
            BrickTopRight,
            BrickRight,

            Unitialized
        }

        protected ShieldCategory(GameObject.Name name, SpriteGame.Name spriteName, float posX, float posY, ShieldCategory.Type shieldType)
            : base(name, spriteName, posX, posY)
        {
            this.ShieldType = shieldType;
        }
        // Data: ---------------
        ~ShieldCategory()
        {
        }
        public ShieldCategory.Type GetCategoryType()
        {
            return this.ShieldType;
        }

        public override void Remove()
        {
            // Since the Root object is being drawn
            // 1st set its size to zero
            this.poColObj.poColRect.Set(0, 0, 0, 0);
            base.Update();

            // Update column
            ShieldColumn pParent = (ShieldColumn)this.pParent;
            pParent.Update();

            // Now remove it
            base.Remove();

            if (pParent.GetHead() == null)
            {
                ShieldRoot pGrandparent = (ShieldRoot)pParent.pParent;
                pGrandparent.Remove(pParent);

                if (pGrandparent.GetHead() == null)
                {
                    pGrandparent.poColObj.poColRect.Set(0, 0, 0, 0);
                    pGrandparent.x = 0;
                    pGrandparent.y = 0;
                    pGrandparent.Update();
                }
            }
        }

        // --------------------------------------------------------------------
        // Data:
        // --------------------------------------------------------------------

        // this is just a placeholder, who knows what data will be stored here
        protected ShieldCategory.Type ShieldType;

    }
}

// --- End of File ---
