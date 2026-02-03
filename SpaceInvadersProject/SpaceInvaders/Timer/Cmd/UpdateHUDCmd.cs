using System;
using System.Diagnostics;

namespace SE456
{
    public class UpdateHUDCmd : Command
    {
        public UpdateHUDCmd(HUD pHUD, March pMarch)
            : base()
        {
            this.pHUD = pHUD;
            this.pMarch = pMarch;
        }

        public override void Execute(float deltaTime)
        {
            //this.pHUD.UpdateScore1();
            //this.pHUD.UpdateScore2();

            TimerEventMan.Add(TimerEvent.Name.UpdateHUDCmd, this, this.pMarch.delay);
        }

        HUD pHUD;
        March pMarch;
    }
}
