using System;
using System.Diagnostics;

namespace SE456
{
    public class UfoRoot : Composite
    {
        public UfoRoot()
            : base()
        {
            this.name = Name.UfoRoot;

            this.poColObj.pColSprite.SetColor(0, 0, 1);
        }

        ~UfoRoot()
        {

        }

        public override void Accept(ColVisitor other)
        {
            // Important: at this point we have an MissileGroup
            // Call the appropriate collision reaction            
            other.Visit(this);
        }

        public override void Update()
        {
            if (this.GetHead() == null)
            {
                this.y = 0;
            }
            else
            {
                Ufo pChild = (Ufo)this.GetHead();
                if (pChild.x < -120f || pChild.x > 772f)
                {
                    pChild.SafeRemove();
                }
            }

            // Go to first child
            base.BaseUpdateBoundingBox(this);
            base.Update();
        }

        public override void Visit(MissileGroup m)
        {
            // BirdColumn vs MissileGroup
            //Debug.WriteLine("         collide:  {0} <-> {1}", m.name, this.name);

            // MissileGroup vs Columns
            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(this);

            if (pGameObj != null)
            {
                ColPair.Collide(m, pGameObj);
            }
        }
    }
}
