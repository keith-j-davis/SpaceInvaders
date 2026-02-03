using System;
using System.Diagnostics;

namespace SE456
{
    public class MoveGridCmd : Command
    {
        public MoveGridCmd(InvaderGrid pGrid, March pMarch)
            : base()
        {
            this.pGrid = pGrid;
            this.pMarch = pMarch;
        }

        public override void Execute(float deltaTime)
        {
            this.pGrid.MoveGrid();
            TimerEventMan.Add(TimerEvent.Name.MoveGridCmd, this, this.pMarch.delay);
        }

        InvaderGrid pGrid;
        March pMarch;
    }
}
