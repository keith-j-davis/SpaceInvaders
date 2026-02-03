//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    class BombObserver : ColObserver
    {
        public BombObserver()
        {
            this.pBomb = null;
        }

        public BombObserver(BombObserver m)
        {
            Debug.Assert(m.pBomb != null);
            this.pBomb = m.pBomb;
        }

        public override void Notify()
        {
            //Debug.WriteLine("BombObserver: {0} {1}", this.pSubject.pObjA, this.pSubject.pObjB);
            this.pBomb = (Bomb)this.pSubject.pObjA;

            if (pBomb.bMarkForDeath == false)
            {
                pBomb.bMarkForDeath = true;

                // Delay - remove object later
                // TODO - reduce the new functions
                BombObserver pObserver = new BombObserver(this);
                DelayedObjectMan.Attach(pObserver);
            }
        }

        public override void Execute()
        {
            pBomb.Remove();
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
            return Name.BombObserver;
        }

        Bomb pBomb;
    }
}

// --- End of File ---