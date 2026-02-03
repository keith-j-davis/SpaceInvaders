//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    abstract public class InvaderCategory : Leaf
    {
        public enum Type
        {
            Crab,
            Octopus,
            Squid,

            Column,
            Grid,

            Unitialized
        }

        protected InvaderCategory(GameObject.Name gameName, SpriteGame.Name spriteName, float _x, float _y)
            : base(gameName,spriteName,_x,_y)
        {

        }

        public void Splat()
        {
            SpriteGameProxy pSplat = SpriteGameProxyMan.Add(SpriteGame.Name.AlienExplosion);
            pSplat.x = this.x;
            pSplat.y = this.y;
            pSplat.Update();
            (SpriteBatchMan.Find(SpriteBatch.Name.Invader)).Attach(pSplat);
            
            TimerEventMan.Add(TimerEvent.Name.RemoveSplat, new RemoveSplatCmd(pSplat), 0.5f);

            Remove();
        }

        public override void Remove()
        {
            // Since the Root object is being drawn
            // 1st set its size to zero
            this.poColObj.poColRect.Set(0, 0, 0, 0);
            base.Update();

            // Update column
            InvaderColumn pParent = (InvaderColumn)this.pParent;
            pParent.Update();

            // Now remove it
            base.Remove();
            
            if (pParent.GetHead() == null)
            {
                InvaderGrid pGrandparent = (InvaderGrid)pParent.pParent;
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
    }
}

// --- End of File ---
