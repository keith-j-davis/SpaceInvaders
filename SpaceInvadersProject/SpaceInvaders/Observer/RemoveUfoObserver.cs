using System;
using System.Diagnostics;

namespace SE456
{
    public class RemoveUfoObserver : ColObserver
    {
        public RemoveUfoObserver(March pMarch)
        {
            this.pAlien = null;
            this.pMarch = pMarch;
        }

        public RemoveUfoObserver(RemoveUfoObserver m)
        {
            Debug.Assert(m.pAlien != null);
            this.pAlien = m.pAlien;
            this.pMarch = m.pMarch;
        }

        override public void Notify()
        {
            //Debug.WriteLine("RemoveAlienObserver: {0} {1}", this.pSubject.pObjA, this.pSubject.pObjB);

            this.pAlien = (Ufo)this.pSubject.pObjB;

            //Debug.WriteLine("RemoveAlienObserver: --> delete alien {0}", pAlien);

            if (pAlien.bMarkForDeath == false)
            {
                pAlien.bMarkForDeath = true;

                // Delay - remove object later
                // TODO - reduce the new functions
                RemoveUfoObserver pObserver = new RemoveUfoObserver(this);
                DelayedObjectMan.Attach(pObserver);
            }
        }

        public override void Execute()
        {
            // Let the gameObject deal with this... 
            this.pMarch.KillUFO();
            this.pAlien.Splat();

            AudioPlaylistMan.psSoundEngine.Play2D(RemoveAlienObserver.pDeathSound.poSoundSource, false, false, false);
        }

        override public void Dump()
        {
            Debug.Assert(false);
        }
        override public System.Enum GetName()
        {
            return Name.RemoveUfoObserver;
        }

        Ufo pAlien;
        March pMarch;
    }
}
