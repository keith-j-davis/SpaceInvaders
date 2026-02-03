//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    class ShipMissileReady : ShipMissileState
    {
        public override void Handle(Ship pShip)
        {
            pShip.SetState(ShipMan.MissileState.Flying);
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
            Missile pMissile = ShipMan.ActivateMissile();

            pMissile.SetPos(pShip.x, pShip.y + 20);
            pMissile.SetActive(true);

            // switch states
            this.Handle(pShip);

            AudioPlaylistMan.psSoundEngine.Play2D(pMissileFiredSound.poSoundSource, false, false, false);
        }

        static AudioClip pMissileFiredSound = new AudioClip(AudioClip.Name.missileFired, AudioPlaylistMan.psSoundEngine.AddSoundSourceFromFile("shoot.wav"));
    }
}

// --- End of File ---
