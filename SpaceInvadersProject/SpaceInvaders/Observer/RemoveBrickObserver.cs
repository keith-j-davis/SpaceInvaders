using System;
using System.Diagnostics;

namespace SE456
{
    public class RemoveBrickObserver : ColObserver
    {
        public RemoveBrickObserver()
        {
            this.pShield = null;
        }

        public RemoveBrickObserver(RemoveBrickObserver m)
        {
            Debug.Assert(m.pShield != null);
            this.pShield = m.pShield;
        }

        override public void Notify()
        {
            this.pShield = (ShieldCategory)this.pSubject.pObjB;

            if (pShield.bMarkForDeath == false)
            {
                pShield.bMarkForDeath = true;

                // Delay - remove object later
                // TODO - reduce the new functions
                RemoveBrickObserver pObserver = new RemoveBrickObserver(this);
                DelayedObjectMan.Attach(pObserver);
            }
        }

        public override void Execute()
        {
            this.pShield.Remove();
        }

        override public void Dump()
        {
            Debug.Assert(false);
        }
        override public System.Enum GetName()
        {
            return Name.RemoveAlienObserver;
        }

        ShieldCategory pShield;
    }
}
