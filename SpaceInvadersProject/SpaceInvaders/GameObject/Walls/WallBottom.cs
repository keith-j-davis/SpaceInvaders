using System;
using System.Diagnostics;

namespace SE456
{
    public class WallBottom : WallCategory
    {
        public WallBottom(GameObject.Name name, SpriteGame.Name spriteName, float posX, float posY, float width, float height)
            : base(name, spriteName, posX, posY, WallCategory.Type.Bottom)
        {
            this.poColObj.poColRect.Set(posX, posY, width, height);

            this.x = posX;
            this.y = posY;

            this.pSpriteProxy.pRealSprite.SwapColor(WallBottom.psGreen);
            this.poColObj.pColSprite.SetColor(0f, 1f, 0f);
        }

        ~WallBottom()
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
            // Go to first child
            base.Update();
        }

        public override void Visit(Bomb b)
        {
            //Debug.WriteLine(" ---> Done");
            ColPair pColPair = ColPairMan.GetActiveColPair();
            pColPair.SetCollision(b, this);
            pColPair.NotifyListeners();
        }

        // Data: ---------------

        static Azul.Color psGreen = new Azul.Color(0f, 1f, 0f);
    }
}
