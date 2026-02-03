//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{

    abstract public class ColObserver : SLink
    {
        //------------------------------------
        // Enum
        //------------------------------------
        public enum Name
        {
            SoundObserver,
            GridObserver,
            WallColObserver,
            ShipReadyObserver,
            ShipRemoveMissileObserver,
            RemoveAlienObserver,
            BumperObserver,
            BombObserver,
            BombMissileObserver,
            RemoveUfoObserver,

            Uninitialized
        }

        public abstract void Notify();
        
        public virtual void Execute()
        {
        }

        override public void Wash()
        {
            Debug.Assert(false);
        }

        public ColSubject pSubject;
    }


}

// --- End of File ---
