//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    public class ShieldRoot : Composite
    {
        public ShieldRoot(GameObject.Name name, SpriteGame.Name spriteName, float posX, float posY)
            : base(name, spriteName)
        {
            this.firstX = posX;
            this.firstY = posY;

            this.x = this.firstX;
            this.y = this.firstY;

            Reset();
        }

        ~ShieldRoot()
        {
        }

        public void Reset()
        {
            ShieldFactory pSF = new ShieldFactory(SpriteBatch.Name.Shield, SpriteBatch.Name.HitBoxShield, this);

            Composite pShieldColumn = null;
            float x = this.firstX;
            float y = this.firstY;
            float colX;

            pSF.SetParent(this);
            pShieldColumn = (Composite)pSF.Create(ShieldCategory.Type.Column, GameObject.Name.ShieldColumn);
            pSF.SetParent(pShieldColumn);
            colX = x;

            pSF.Create(ShieldCategory.Type.BrickTopLeft, GameObject.Name.ShieldBrick, colX, y + 36f);
            pSF.Create(ShieldCategory.Type.BrickLeft, GameObject.Name.ShieldBrick, colX, y + 24f);
            pSF.Create(ShieldCategory.Type.BrickLeft, GameObject.Name.ShieldBrick, colX, y + 12f);
            pSF.Create(ShieldCategory.Type.BrickLeft, GameObject.Name.ShieldBrick, colX, y);

            pSF.SetParent(this);
            pShieldColumn = (Composite)pSF.Create(ShieldCategory.Type.Column, GameObject.Name.ShieldColumn);
            pSF.SetParent(pShieldColumn);
            colX = x + 18f;

            pSF.Create(ShieldCategory.Type.BrickMiddle, GameObject.Name.ShieldBrick, colX, y + 36f);
            pSF.Create(ShieldCategory.Type.BrickMiddle, GameObject.Name.ShieldBrick, colX, y + 24f);
            pSF.Create(ShieldCategory.Type.BrickMiddle, GameObject.Name.ShieldBrick, colX, y + 12f);
            pSF.Create(ShieldCategory.Type.BrickBottomLeft, GameObject.Name.ShieldBrick, colX, y);

            pSF.SetParent(this);
            pShieldColumn = (Composite)pSF.Create(ShieldCategory.Type.Column, GameObject.Name.ShieldColumn);
            pSF.SetParent(pShieldColumn);
            colX = x + 36f;

            pSF.Create(ShieldCategory.Type.BrickMiddle, GameObject.Name.ShieldBrick, colX, y + 36f);
            pSF.Create(ShieldCategory.Type.BrickMiddle, GameObject.Name.ShieldBrick, colX, y + 24f);
            pSF.Create(ShieldCategory.Type.BrickMiddle, GameObject.Name.ShieldBrick, colX, y + 12f);
            pSF.Create(ShieldCategory.Type.BrickBottomRight, GameObject.Name.ShieldBrick, colX, y);

            pSF.SetParent(this);
            pShieldColumn = (Composite)pSF.Create(ShieldCategory.Type.Column, GameObject.Name.ShieldColumn);
            pSF.SetParent(pShieldColumn);
            colX = x + 54f;

            pSF.Create(ShieldCategory.Type.BrickTopRight, GameObject.Name.ShieldBrick, colX, y + 36f);
            pSF.Create(ShieldCategory.Type.BrickRight, GameObject.Name.ShieldBrick, colX, y + 24f);
            pSF.Create(ShieldCategory.Type.BrickRight, GameObject.Name.ShieldBrick, colX, y + 12f);
            pSF.Create(ShieldCategory.Type.BrickRight, GameObject.Name.ShieldBrick, colX, y);
        }

        public void Clear()
        {
            ShieldColumn pIC = (ShieldColumn)this.poDLinkMan.poHead;
            while (pIC != null)
            {
                ShieldColumn pTmp = (ShieldColumn)pIC.pNext;

                ShieldCategory pInvader = (ShieldCategory)pIC.poDLinkMan.poHead;
                while (pInvader != null)
                {
                    ShieldCategory pTmpInvader = (ShieldCategory)pInvader.pNext;
                    pInvader.Remove();
                    pInvader = pTmpInvader;
                }
                pIC = pTmp;
            }
        }

        public override void Accept(ColVisitor other)
        {          
            other.Visit(this);
        }

        public override void Visit(MissileGroup m)
        {
            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(this);
            ColPair.Collide(m, pGameObj);
        }

        public override void Update()
        {
            base.BaseUpdateBoundingBox(this);
            base.Update();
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
            if (pGameObj != null)
            {
                ColPair.Collide(b, pGameObj);
            }
        }

        private float firstX;
        private float firstY;
    }
}

// --- End of File ---
