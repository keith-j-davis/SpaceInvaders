using System;
using System.Diagnostics;

namespace SE456
{
    class WallFactory
    {

        public WallFactory(SpriteBatch.Name spriteBatchName, SpriteBatch.Name boxSpriteBatchName)
        {
            this.pSpriteBatch = SpriteBatchMan.Find(spriteBatchName);
            Debug.Assert(this.pSpriteBatch != null);

            this.pSpriteBoxBatch = SpriteBatchMan.Find(boxSpriteBatchName);
            Debug.Assert(this.pSpriteBoxBatch != null);
        }

        public GameObject Create(GameObject.Name name, WallCategory.Type type, float posX = 0f, float posY = 0f)
        {
            GameObject pGameObj = null;

            switch (type)
            {
                case WallCategory.Type.Left:
                    pGameObj = new WallLeft(GameObject.Name.WallLeft, SpriteGame.Name.NullObject, posX, posY, 24f, 580f);
                    pGameObj.ActivateCollisionSprite(this.pSpriteBoxBatch);
                    break;

                case WallCategory.Type.Right:
                    pGameObj = new WallRight(GameObject.Name.WallRight, SpriteGame.Name.NullObject, posX, posY, 24f, 580f);
                    pGameObj.ActivateCollisionSprite(this.pSpriteBoxBatch);
                    break;

                case WallCategory.Type.Top:
                    pGameObj = new WallTop(GameObject.Name.WallTop, SpriteGame.Name.NullObject, posX, posY, 672f, 103f);
                    pGameObj.ActivateCollisionSprite(this.pSpriteBoxBatch);
                    break;

                case WallCategory.Type.Bottom:
                    pGameObj = new WallBottom(GameObject.Name.WallBottom, SpriteGame.Name.Wall, posX, posY, 672f, 3f);
                    pGameObj.ActivateCollisionSprite(this.pSpriteBoxBatch);
                    pGameObj.ActivateSprite(this.pSpriteBatch);
                    break;

                case WallCategory.Type.WallGroup:
                    pGameObj = new WallGroup(GameObject.Name.WallGroup, SpriteGame.Name.NullObject, posX, posY);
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
