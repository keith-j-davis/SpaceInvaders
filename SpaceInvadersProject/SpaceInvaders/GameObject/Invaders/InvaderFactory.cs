//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using System;
using System.Diagnostics;

namespace SE456
{
    class InvaderFactory
    {

        public InvaderFactory(SpriteBatch.Name spriteBatchName, SpriteBatch.Name boxSpriteBatchName)
        {
            this.pSpriteBatch = SpriteBatchMan.Find(spriteBatchName);
            Debug.Assert(this.pSpriteBatch != null);

            this.pSpriteBoxBatch = SpriteBatchMan.Find(boxSpriteBatchName);
            Debug.Assert(this.pSpriteBoxBatch != null);
        }

        public GameObject Create(GameObject.Name name, InvaderCategory.Type type, float posX = 0f, float posY = 0f)
        {
            GameObject pGameObj = null;

            switch (type)
            {
                case InvaderCategory.Type.Crab:
                    pGameObj = new Crab(SpriteGame.Name.Crab, posX, posY);
                    break;

                case InvaderCategory.Type.Octopus:
                    pGameObj = new Octopus(SpriteGame.Name.Octopus, posX, posY);
                    break;

                case InvaderCategory.Type.Squid:
                    pGameObj = new Squid(SpriteGame.Name.Squid, posX, posY);
                    break;

                case InvaderCategory.Type.Grid:
                    pGameObj = new InvaderGrid(posX, posY);
                    break;

                case InvaderCategory.Type.Column:
                    pGameObj = new InvaderColumn(posX, posY);
                    break;

                default:
                    // something is wrong
                    Debug.Assert(false);
                    break;
            }


            // Attached to Group
            pGameObj.ActivateSprite(this.pSpriteBatch);
            pGameObj.ActivateCollisionSprite(this.pSpriteBoxBatch);
            return pGameObj;
        }

        // Data: ---------------------

        private readonly SpriteBatch pSpriteBatch;
        private readonly SpriteBatch pSpriteBoxBatch;
    }
}

// --- End of File ---
