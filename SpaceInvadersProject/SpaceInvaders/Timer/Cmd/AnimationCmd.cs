using System;
using System.Diagnostics;

namespace SE456
{
    public class AnimationCmd : Command
    {
        public AnimationCmd(SpriteGame.Name name, SpriteSheet.Name sheet, March pMarch)
            : base()
        {
            Debug.Assert(name != SpriteGame.Name.Uninitialized);
            Debug.Assert(sheet != SpriteSheet.Name.Uninitialized);

            this.pSprite = SpriteGameMan.Find(name);
            Debug.Assert(this.pSprite != null);

            this.pSpriteSheet = SpriteSheetMan.Find(sheet);
            Debug.Assert(this.pSpriteSheet != null);

            this.pMarch = pMarch;
        }

        public override void Execute(float deltaTime)
        {
            Debug.Assert(deltaTime >= 0f);

            Image pFrame = this.pSpriteSheet.GetFrame();
            Debug.Assert(pFrame != null);

            this.pSprite.SwapImage(pFrame);

            TimerEventMan.Add(TimerEvent.Name.Animation, this, this.pMarch.delay);
        }

        protected SpriteGame pSprite;
        protected SpriteSheet pSpriteSheet;
        protected March pMarch;
    }
}
