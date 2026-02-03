using System;
using System.Diagnostics;

namespace SE456
{
    public class BumperObserver : ColObserver
    {
        public BumperObserver()
        {
        }

        public override void Dump()
        {
            Debug.Assert(false);
        }

        public override Enum GetName()
        {
            return Name.BumperObserver;
        }

        public override void Notify()
        {
            //Debug.WriteLine("BumperObserver: {0} {1}", this.pSubject.pObjA, this.pSubject.pObjB);

            // OK do some magic
            
            Ship pShip = (Ship)this.pSubject.pObjA;
            if (pShip.x > 350f)
            {
                //Debug.WriteLine("Hit Right Bumper");
                pShip.SetState(ShipMan.MoveState.MoveLeft);
            }
            else
            {
                //Debug.WriteLine("Hit Left Bumper");
                pShip.SetState(ShipMan.MoveState.MoveRight);
            }
            
        }
    }
}
