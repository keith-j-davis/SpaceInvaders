using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace SE456
{
    public class TriggerGameOverCmd : Command
    {
        public TriggerGameOverCmd(SceneContext pSC)
        {
            this.pSceneContext = pSC;
        }

        public override void Execute(float deltaTime)
        {
            pSceneContext.poScenePlay.pGrid.Clear();
            pSceneContext.poScenePlay.pGrid.Reset();
            pSceneContext.poScenePlay.pShieldRootA.Clear();
            pSceneContext.poScenePlay.pShieldRootA.Reset();
            pSceneContext.poScenePlay.pShieldRootB.Clear();
            pSceneContext.poScenePlay.pShieldRootB.Reset();
            pSceneContext.poScenePlay.pShieldRootC.Clear();
            pSceneContext.poScenePlay.pShieldRootC.Reset();
            pSceneContext.poScenePlay.pShieldRootD.Clear();
            pSceneContext.poScenePlay.pShieldRootD.Reset();
            pSceneContext.poScenePlay.pHUD.Reset();
            pSceneContext.poScenePlay.pMarch.ResetMarch();

            pSceneContext.SetState(SceneContext.Scene.Over);
        }

        SceneContext pSceneContext;
    }
}
