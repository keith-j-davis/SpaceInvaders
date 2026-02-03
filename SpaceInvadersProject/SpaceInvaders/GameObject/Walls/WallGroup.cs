//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    public class WallGroup : Composite
    {
        public WallGroup(GameObject.Name name, SpriteGame.Name spriteName, float posX, float posY)
            : base(name, spriteName)
        {
            WallFactory pFwall = new WallFactory(SpriteBatch.Name.Texts, SpriteBatch.Name.Wall);

            this.Add(pFwall.Create(GameObject.Name.WallRight, WallCategory.Type.Right, posX + 649f, posY));
            this.Add(pFwall.Create(GameObject.Name.WallLeft, WallCategory.Type.Left, posX, posY));
            this.Add(pFwall.Create(GameObject.Name.WallTop, WallCategory.Type.Top, 337f, 716f));
            this.Add(pFwall.Create(GameObject.Name.WallBottom, WallCategory.Type.Bottom, 337f, 50f));

            this.x = posX;
            this.y = posY;

            this.poColObj.pColSprite.SetColor(1, 1, 1);

            this.name = name;
        }

        ~WallGroup()
        {

        }

        public override void Accept(ColVisitor other)
        {
            // Important: at this point we have an Alien
            // Call the appropriate collision reaction            
            other.Visit(this);
        }
        public override void Update()
        {
            base.BaseUpdateBoundingBox(this);
            base.Update();
        }

        public override void Visit(InvaderGrid a)
        {
            // BirdGroup vs WallGroup
            // Debug.WriteLine("collide: {0} with {1}", a, this);

            // BirdGroup vs WallGroup
            //              go down a level in Wall Group.
            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(this);
            ColPair.Collide(a, pGameObj);
        }

        public override void Visit(MissileGroup m)
        {
            // MissileRoot vs WallRoot
            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(m);

            ColPair.Collide(pGameObj, this);
        }

        public override void Visit(Missile m)
        {
            // Missile vs WallRoot
            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(this);
            ColPair.Collide(m, pGameObj);
        }

        public override void Visit(BombRoot b)
        {
            // BombRoot vs WallRoot
            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(b);
            if (pGameObj != null)
            {
                ColPair.Collide(pGameObj, this);
            }
        }

        public override void Visit(Bomb b)
        {
            // Bomb vs WallRoot
            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(this);
            ColPair.Collide(b, pGameObj);
        }


        // Data: ---------------


    }
}

// --- End of File ---
