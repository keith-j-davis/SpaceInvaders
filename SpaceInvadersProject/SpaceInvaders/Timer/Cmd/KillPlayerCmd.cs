using System;
using System.Diagnostics;

namespace SE456
{
    public class KillPlayerCmd : Command
    {
        public KillPlayerCmd(SpriteGameProxy pInvaderExplosion, Ship pShip)
            : base()
        {
            this.pInvaderExplosion = pInvaderExplosion;
            this.pShip = pShip;

            // hide ship
            pShip.x = -20;
            pShip.y = -20;

            pShip.SetState(ShipMan.MissileState.Flying);
            pShip.SetState(ShipMan.MoveState.MoveNeither);
        }

        public override void Execute(float deltaTime)
        {
            SpriteNode pSpriteNode = pInvaderExplosion.GetSpriteNode();
            SpriteBatchMan.Remove(pSpriteNode);
            SpriteGameProxyMan.Remove(pInvaderExplosion);

            pShip.Reset();
            pShip.SetState(ShipMan.MissileState.Ready);
            pShip.SetState(ShipMan.MoveState.MoveBoth);
        }

        SpriteGameProxy pInvaderExplosion;
        Ship pShip;
    }
}
