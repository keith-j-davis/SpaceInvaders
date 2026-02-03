//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    class ShipMissileFlying : ShipMissileState
    {
        public override void Handle(Ship pShip)
        {
            pShip.SetState(ShipMan.MissileState.Ready);
        }
        public override void MoveRight(Ship pShip)
        {
            pShip.x += pShip.shipSpeed;
        }
        public override void MoveLeft(Ship pShip)
        {
            pShip.x -= pShip.shipSpeed;
        }
        public override void ShootMissile(Ship pShip)
        {

        }
    }
}

// --- End of File ---
