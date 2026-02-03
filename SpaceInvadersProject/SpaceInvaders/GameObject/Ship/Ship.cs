//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    public class Ship : ShipCategory
    {

        public Ship(GameObject.Name name, SpriteGame.Name spriteName, float posX, float posY)
         : base(name, spriteName, posX, posY, ShipCategory.Type.Ship)
        {
            this.firstX = posX;
            this.firstY = posY;
            this.x = posX;
            this.y = posY;
            this.pSpriteProxy.pRealSprite.SwapColor(new Azul.Color(0f, 1f, 0f));

            this.shipSpeed = 2f;
            this.MoveState = null;
            this.MissileState = null;
        }

        public void Splat()
        {
            SpriteGameProxy pSplat = SpriteGameProxyMan.Add(SpriteGame.Name.PlayerExplosion);
            pSplat.x = this.x;
            pSplat.y = this.y;
            pSplat.Update();
            (SpriteBatchMan.Find(SpriteBatch.Name.Invader)).Attach(pSplat);

            TimerEventMan.Add(TimerEvent.Name.KillPlayer, new KillPlayerCmd(pSplat, this), 2f);
        }

        public void Reset()
        {
            this.x = this.firstX;
            this.y = this.firstY;
        }

        public override void Update()
        {
            base.Update();
        }

        public override void Accept(ColVisitor other)
        {
            // Important: at this point we have an Bomb
            // Call the appropriate collision reaction
            other.Visit(this);
        }

        public void MoveRight()
        {
            this.MoveState.MoveRight(this);
        }

        public void MoveLeft()
        {
            this.MoveState.MoveLeft(this);
        }

        public void ShootMissile()
        {
            this.MissileState.ShootMissile(this);
        }

        public void SetState(ShipMan.MissileState inState)
        {
            this.MissileState = ShipMan.GetState(inState);
            //Debug.WriteLine("{0}", this.MissileState);
        }
        public void SetState(ShipMan.MoveState inState)
        {
            this.MoveState = ShipMan.GetState(inState);
            //Debug.WriteLine("{0}", this.MoveState);
        }

        public override void Visit(Bomb b)
        {
            //Debug.WriteLine(" ---> Done");
            ColPair pColPair = ColPairMan.GetActiveColPair();
            pColPair.SetCollision(b, this);
            pColPair.NotifyListeners();
        }


        private float firstX;
        private float firstY;
        // Data: --------------------
        public float shipSpeed;
        private ShipMoveState MoveState;
        private ShipMissileState MissileState;
    }
}

// --- End of File ---
