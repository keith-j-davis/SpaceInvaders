using System;
using System.Diagnostics;

namespace SE456
{
    public class ReserveShip : ShipCategory
    {
        public ReserveShip(GameObject.Name name, SpriteGame.Name spriteName, float posX, float posY)
         : base(name, spriteName, posX, posY, ShipCategory.Type.ReserveShip)
        {
            this.x = posX;
            this.y = posY;
            this.pSpriteProxy.pRealSprite.SwapColor(new Azul.Color(0f, 1f, 0f));

            this.ActivateSprite(SpriteBatchMan.Find(SpriteBatch.Name.Texts));
            this.Update();
        }

        public override void Remove()
        {
            Debug.Assert(this.pSpriteProxy != null);
            SpriteNode pSpriteNode = this.pSpriteProxy.GetSpriteNode();

            // Remove it from the manager
            Debug.Assert(pSpriteNode != null);
            SpriteBatchMan.Remove(pSpriteNode);
        }

        public override void Update()
        {
            base.Update();
        }

        public override void Accept(ColVisitor other)
        {
        }
    }
}
