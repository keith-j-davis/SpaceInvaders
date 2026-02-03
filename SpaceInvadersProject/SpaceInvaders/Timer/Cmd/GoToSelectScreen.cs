using System;
using System.Diagnostics;

namespace SE456
{
    public class GoToSelectScreen : Command
    {
        public GoToSelectScreen(SceneContext pSceneContext)
        {
            this.pSceneContext = pSceneContext;
        }

        public override void Execute(float deltaTime)
        {
            pSceneContext.SetState(SceneContext.Scene.Select);
        }

        SceneContext pSceneContext;
    }
}
