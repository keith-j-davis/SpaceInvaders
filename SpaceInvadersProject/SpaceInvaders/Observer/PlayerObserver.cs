using System;
using System.Diagnostics;

namespace SE456
{
    public class PlayerObserver : ColObserver
    {
        public PlayerObserver(March pMarch)
        {
            this.pShip = null;
            this.pMarch = pMarch;
        }

        public PlayerObserver(PlayerObserver m)
        {
            Debug.Assert(m.pShip != null);
            this.pShip = m.pShip;
            this.pMarch = m.pMarch;
        }

        override public void Notify()
        {
            this.pShip = (Ship)this.pSubject.pObjB;

            if (pShip.bMarkForDeath == false)
            {
                pShip.bMarkForDeath = true;

                PlayerObserver pObserver = new PlayerObserver(this);
                DelayedObjectMan.Attach(pObserver);
            }
        }

        public override void Execute()
        {
            //Debug.WriteLine("KILL");
            this.pMarch.KillPlayer(this.pShip);
            this.pShip.Splat();
            pShip.bMarkForDeath = false;

            float volume = AudioPlaylistMan.psSoundEngine.SoundVolume;
            AudioPlaylistMan.psSoundEngine.SoundVolume = 1f;
            AudioPlaylistMan.psSoundEngine.Play2D(ShipRemoveMissileObserver.pMissileCollisionSound.poSoundSource, false, false, false);
            AudioPlaylistMan.psSoundEngine.SoundVolume = volume;
        }

        override public void Dump()
        {
            Debug.Assert(false);
        }
        override public System.Enum GetName()
        {
            return Name.RemoveAlienObserver;
        }

        Ship pShip;
        March pMarch;
    }
}
