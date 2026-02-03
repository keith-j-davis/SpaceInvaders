using System;
using System.Diagnostics;

namespace SE456
{
    public class WallColObserver : ColObserver
    {
        public WallColObserver(March pMarch)
        {
            this.pMarch = pMarch;
        }

        override public void Notify()
        {
            //Debug.WriteLine("WallColObserver: {0} {1}", this.pSubject.pObjA, this.pSubject.pObjB);

            // OK do some magic
            InvaderGrid pGrid = (InvaderGrid)this.pSubject.pObjA;

            if (pGrid.poColObj.poColRect.y - pGrid.poColObj.poColRect.height / 2 <= 125f)
            {
                pMarch.EndGame();
            }

            WallCategory pWall = (WallCategory)this.pSubject.pObjB;
            if (pWall.GetCategoryType() == WallCategory.Type.Right)
            {
                pGrid.ReverseMoveGrid();
                pGrid.MoveDown();
            }
            else if (pWall.GetCategoryType() == WallCategory.Type.Left)
            {
                pGrid.ReverseMoveGrid();
                pGrid.MoveDown();
            }
            else
            {
                Debug.Assert(false);
            }
        }

        override public void Dump()
        {
            Debug.Assert(false);
        }

        override public System.Enum GetName()
        {
            return Name.WallColObserver;
        }

        March pMarch;
    }
}
