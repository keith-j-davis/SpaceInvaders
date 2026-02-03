//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    class BombMissileObserver : ColObserver
    {
        public BombMissileObserver()
        {
            this.pBomb = null;
        }

        public BombMissileObserver(BombMissileObserver m)
        {
            Debug.Assert(m.pBomb != null);
            this.pBomb = m.pBomb;
        }

        public override void Notify()
        {
            //Debug.WriteLine("BombMissileObserver: {0} {1}", this.pSubject.pObjA, this.pSubject.pObjB);
            this.pBomb = (Bomb)this.pSubject.pObjA;

            if (pBomb.bMarkForDeath == false)
            {
                pBomb.bMarkForDeath = true;

                // Delay - remove object later
                // TODO - reduce the new functions
                BombMissileObserver pObserver = new BombMissileObserver(this);
                DelayedObjectMan.Attach(pObserver);
            }
        }

        public override void Execute()
        {
            pBomb.Splat();
        }

        // ------------------------------------
        // Data
        // ------------------------------------

        override public void Dump()
        {
            Debug.Assert(false);
        }
        override public System.Enum GetName()
        {
            return Name.BombMissileObserver;
        }

        Bomb pBomb;
    }
}

// --- End of File ---