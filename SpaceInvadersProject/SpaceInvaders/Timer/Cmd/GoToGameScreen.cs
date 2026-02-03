using System;
using System.Diagnostics;

namespace SE456
{
    public class GoToGameScreen : Command
    {
        public GoToGameScreen(SceneContext pSceneContext)
        {
            this.pSceneContext = pSceneContext;
        }

        public override void Execute(float deltaTime)
        {
            pSceneContext.SetState(SceneContext.Scene.Play);
        }

        SceneContext pSceneContext;
    }
}
