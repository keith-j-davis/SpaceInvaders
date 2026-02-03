//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using System;
using System.Diagnostics;

namespace SE456
{
    public class InvaderColumn : Composite
    {
        public InvaderColumn(float x, float y)
            : base()
        {
            this.name = Name.InvaderColumn;

            InvaderFactory pF = new InvaderFactory(SpriteBatch.Name.Invader, SpriteBatch.Name.HitBoxInvader);

            this.Add(pF.Create(GameObject.Name.Squid, InvaderCategory.Type.Squid, x, y + 200f));
            this.Add(pF.Create(GameObject.Name.Crab, InvaderCategory.Type.Crab, x, y + 150f));
            this.Add(pF.Create(GameObject.Name.Crab, InvaderCategory.Type.Crab, x, y + 100f));
            this.Add(pF.Create(GameObject.Name.Octopus, InvaderCategory.Type.Octopus, x, y + 50f));
            this.Add(pF.Create(GameObject.Name.Octopus, InvaderCategory.Type.Octopus, x, y));

            this.poColObj.pColSprite.SetColor(0, 1, 0);
        }

        public override void Accept(ColVisitor other)
        {
            // Important: at this point we have an BirdColumn
            // Call the appropriate collision reaction            
            other.Visit(this);
        }
    
        public override void Visit(MissileGroup m)
        {
            // BirdColumn vs MissileGroup
            //Debug.WriteLine("         collide:  {0} <-> {1}", m.name, this.name);

            // MissileGroup vs Columns
            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(this);
            ColPair.Collide(m, pGameObj);
        }

        public override void Update()
        {
            // Debug.WriteLine("update: {0}", this);
            // Go to first child
            base.BaseUpdateBoundingBox(this);
            base.Update();
        }

        public override void Print()
        {
            Debug.WriteLine("");
            Debug.WriteLine("Column:");

            // walk through the list and render
            Iterator pIt = this.poDLinkMan.GetIterator();
            Debug.Assert(pIt != null);

            // Walk through the nodes
           for(pIt.First(); !pIt.IsDone(); pIt.Next())
            {
                GameObject pNode = (GameObject)pIt.Current();
                Debug.Assert(pNode != null);

                pNode.Dump();
            }
        }

        private static SpriteGameProxyNull psSpriteGameProxyNull = new SpriteGameProxyNull();
    }
}

// --- End of File ---
