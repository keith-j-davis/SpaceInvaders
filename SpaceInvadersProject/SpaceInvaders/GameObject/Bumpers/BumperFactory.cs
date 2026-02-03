using System;
using System.Diagnostics;

namespace SE456
{
    class BumperFactory
    {

        public BumperFactory(SpriteBatch.Name spriteBatchName, SpriteBatch.Name boxSpriteBatchName)
        {
            this.pSpriteBatch = SpriteBatchMan.Find(spriteBatchName);
            Debug.Assert(this.pSpriteBatch != null);

            this.pSpriteBoxBatch = SpriteBatchMan.Find(boxSpriteBatchName);
            Debug.Assert(this.pSpriteBoxBatch != null);
        }

        public GameObject Create(GameObject.Name name, BumperCategory.Type type, float posX = 0f, float posY = 0f)
        {
            GameObject pGameObj = null;

            switch (type)
            {
                case BumperCategory.Type.Left:
                    pGameObj = new BumperLeft(GameObject.Name.BumperLeft, SpriteGame.Name.NullObject, posX, posY, 50f, 100f);
                    pGameObj.ActivateCollisionSprite(this.pSpriteBoxBatch);
                    break;

                case BumperCategory.Type.Right:
                    pGameObj = new BumperRight(GameObject.Name.BumperRight, SpriteGame.Name.NullObject, posX, posY, 50f, 100f);
                    pGameObj.ActivateCollisionSprite(this.pSpriteBoxBatch);
                    break;

                case BumperCategory.Type.BumperGroup:
                    pGameObj = new BumperGroup(GameObject.Name.BumperGroup, SpriteGame.Name.NullObject, posX, posY);
                    pGameObj.ActivateSprite(this.pSpriteBatch);
                    break;

                default:
                    // something is wrong
                    Debug.Assert(false);
                    break;
            }

            return pGameObj;
        }

        // Data: ---------------------

        private readonly SpriteBatch pSpriteBatch;
        private readonly SpriteBatch pSpriteBoxBatch;
    }
}
