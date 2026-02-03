//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    class ShieldFactory
    {
        public ShieldFactory(SpriteBatch.Name spriteBatchName, SpriteBatch.Name collisionSpriteBatch, Composite pTree)
        {
            this.pSpriteBatch = SpriteBatchMan.Find(spriteBatchName);
            Debug.Assert(this.pSpriteBatch != null);

            this.pCollisionSpriteBatch = SpriteBatchMan.Find(collisionSpriteBatch);
            Debug.Assert(this.pCollisionSpriteBatch != null);

            Debug.Assert(pTree != null);
            this.pTree = pTree;
        }

        public void SetParent(GameObject pParentNode)
        {
            // OK being null
            Debug.Assert(pParentNode != null);
            this.pTree = (Composite)pParentNode;
        }

        ~ShieldFactory()
        {
            this.pSpriteBatch = null;
        }

        public GameObject Create(ShieldCategory.Type type, GameObject.Name gameName, float posX = 0.0f, float posY = 0.0f)
        {
            GameObject pShield = null;

            switch (type)
            {
                case ShieldCategory.Type.BrickTopLeft:
                    pShield = new ShieldBrick(gameName, SpriteGame.Name.BrickTopLeft, posX, posY);
                    break;

                case ShieldCategory.Type.BrickLeft:
                    pShield = new ShieldBrick(gameName, SpriteGame.Name.BrickLeft, posX, posY);
                    break;

                case ShieldCategory.Type.BrickMiddle:
                    pShield = new ShieldBrick(gameName, SpriteGame.Name.BrickMiddle, posX, posY);
                    break;

                case ShieldCategory.Type.BrickBottomLeft:
                    pShield = new ShieldBrick(gameName, SpriteGame.Name.BrickBottomLeft, posX, posY);
                    break;

                case ShieldCategory.Type.BrickBottomRight:
                    pShield = new ShieldBrick(gameName, SpriteGame.Name.BrickBottomRight, posX, posY);
                    break;

                case ShieldCategory.Type.BrickTopRight:
                    pShield = new ShieldBrick(gameName, SpriteGame.Name.BrickTopRight, posX, posY);
                    break;

                case ShieldCategory.Type.BrickRight:
                    pShield = new ShieldBrick(gameName, SpriteGame.Name.BrickRight, posX, posY);
                    break;

                case ShieldCategory.Type.Root:
                    pShield = new ShieldRoot(gameName, SpriteGame.Name.NullObject, posX, posY);
                    break;

                case ShieldCategory.Type.Column:
                    pShield = new ShieldColumn(gameName, SpriteGame.Name.NullObject, posX, posY);
                    break;

                default:
                    Debug.Assert(false);
                    break;
            }

            // add to the tree
            this.pTree.Add(pShield);

            // Attached to Group
            pShield.ActivateSprite(this.pSpriteBatch);
            pShield.ActivateCollisionSprite(this.pCollisionSpriteBatch);

            return pShield;
        }

        // Data: ---------------------
        private SpriteBatch pSpriteBatch;
        private readonly SpriteBatch pCollisionSpriteBatch;
        private Composite pTree;
    }
}

// --- End of File ---
