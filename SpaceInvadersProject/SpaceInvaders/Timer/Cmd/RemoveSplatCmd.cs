using System;
using System.Diagnostics;

namespace SE456
{
    public class RemoveSplatCmd : Command
    {
        public RemoveSplatCmd(SpriteGameProxy pInvaderExplosion)
            : base()
        {
            this.pInvaderExplosion = pInvaderExplosion;
        }

        public override void Execute(float deltaTime)
        {
            SpriteNode pSpriteNode = pInvaderExplosion.GetSpriteNode();
            SpriteBatchMan.Remove(pSpriteNode);
            SpriteGameProxyMan.Remove(pInvaderExplosion);
        }

        SpriteGameProxy pInvaderExplosion;
    }
}
