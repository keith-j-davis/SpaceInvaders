//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using System;
using System.Diagnostics;

namespace SE456
{
    public class InvaderGrid : Composite
    {
        public InvaderGrid(float x, float y)
            : base()
        {
            this.firstX = x;
            this.firstY = y;

            this.name = Name.InvaderGrid;

            Reset();

            this.poColObj.pColSprite.SetColor(0, 0, 1);

            this.delta = 4.0f;
        }

        public void Clear()
        {
            InvaderColumn pIC = (InvaderColumn)this.poDLinkMan.poHead;
            while (pIC != null)
            {
                InvaderColumn pTmp = (InvaderColumn)pIC.pNext;

                InvaderCategory pInvader = (InvaderCategory)pIC.poDLinkMan.poHead;
                while (pInvader != null)
                {
                    InvaderCategory pTmpInvader = (InvaderCategory)pInvader.pNext;
                    pInvader.Remove();
                    pInvader = pTmpInvader;
                }
                pIC = pTmp;
            }
        }

        public void Reset()
        {
            InvaderFactory pF = new InvaderFactory(SpriteBatch.Name.Invader, SpriteBatch.Name.HitBoxColumn);

            for (int i = 0; i < 11; ++i)
            {
                this.Add(pF.Create(GameObject.Name.InvaderColumn, InvaderCategory.Type.Column, this.firstX + i * 50f, this.firstY));
            }
        }

        // ### COLLISION PAIR MAKES INVADERGRID ACCEPT WALLGROUP
        public override void Accept(ColVisitor other)
        {
            // Important: at this point we have an BirdGroup
            // Call the appropriate collision reaction            
            other.Visit(this);
        }

        public override void Visit(MissileGroup m)
        {
            // BirdGroup vs MissileGroup
            //Debug.WriteLine("         collide:  {0} <-> {1}", m.name, this.name);

            // MissileGroup vs Columns
            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(this);
            ColPair.Collide(m, pGameObj);
        }

        public override void Update()
        {
            //Debug.WriteLine("update: {0}", this);
            base.BaseUpdateBoundingBox(this);

            // proof its working
            //this.poColObj.poColRect.width -= 40.0f;

            base.Update();
        }

        public void MoveGrid()
        {

            IteratorForwardComposite pFor = new IteratorForwardComposite(this);

            Component pNode = pFor.First();
            while (!pFor.IsDone())
            {
                GameObject pGameObj = (GameObject)pNode;
                pGameObj.x += this.delta;

                pNode = pFor.Next();
            }
        }

        public void ReverseMoveGrid()
        {

            IteratorForwardComposite pFor = new IteratorForwardComposite(this);

            Component pNode = pFor.First();
            while (!pFor.IsDone())
            {
                GameObject pGameObj = (GameObject)pNode;
                pGameObj.x -= this.delta;

                pNode = pFor.Next();
            }
        }

        public void MoveDown()
        {
            IteratorForwardComposite pFor = new IteratorForwardComposite(this);

            Component pNode = pFor.First();
            while (!pFor.IsDone())
            {
                GameObject pGameObj = (GameObject)pNode;
                pGameObj.y -= 20f;

                pNode = pFor.Next();
            }
        }

        public float GetDelta()
        {
            return this.delta;
        }

        public void SetDelta(float inDelta)
        {
            this.delta = inDelta;
        }

        // Data: ---------------
        private float delta;
        private float firstX;
        private float firstY;
    }

}

// --- End of File ---
