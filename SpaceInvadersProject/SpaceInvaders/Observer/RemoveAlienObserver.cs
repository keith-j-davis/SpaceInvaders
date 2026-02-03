using System;
using System.Diagnostics;

namespace SE456
{
    public class RemoveAlienObserver : ColObserver
    {
        public RemoveAlienObserver(March pMarch)
        {
            this.pAlien = null;
            this.pMarch = pMarch;
        }

        public RemoveAlienObserver(RemoveAlienObserver m)
        {
            Debug.Assert(m.pAlien != null);
            this.pAlien = m.pAlien;
            this.pMarch = m.pMarch;
        }

        override public void Notify()
        {
            //Debug.WriteLine("RemoveAlienObserver: {0} {1}", this.pSubject.pObjA, this.pSubject.pObjB);

            this.pAlien = (InvaderCategory)this.pSubject.pObjB;

            //Debug.WriteLine("RemoveAlienObserver: --> delete alien {0}", pAlien);

            if (pAlien.bMarkForDeath == false)
            {
                pAlien.bMarkForDeath = true;

                // Delay - remove object later
                // TODO - reduce the new functions
                RemoveAlienObserver pObserver = new RemoveAlienObserver(this);
                DelayedObjectMan.Attach(pObserver);
            }
        }

        public override void Execute()
        {
            // Let the gameObject deal with this... 
            this.pMarch.KillAlien(this.pAlien);
            this.pAlien.Splat();

            AudioPlaylistMan.psSoundEngine.Play2D(pDeathSound.poSoundSource, false, false, false);
        }

        override public void Dump()
        {
            Debug.Assert(false);
        }
        override public System.Enum GetName()
        {
            return Name.RemoveAlienObserver;
        }

        InvaderCategory pAlien;
        March pMarch;

        static public AudioClip pDeathSound = new AudioClip(AudioClip.Name.alienDeath, AudioPlaylistMan.psSoundEngine.AddSoundSourceFromFile("invaderkilled.wav"));

    }
}
