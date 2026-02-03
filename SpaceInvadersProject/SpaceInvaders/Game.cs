//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using System;
using System.Diagnostics;
using System.Windows;

namespace SE456
{
    public class SpaceInvaders : Azul.Game
    {
        SceneContext pSceneContext = null;

        public override void Initialize()
        {
            this.SetWindowName("Space Invaders");
            this.SetWidthHeight(672, 768);
            this.SetClearColor(0f, 0f, 0f, 1f);
        }
        
        public override void LoadContent()
        {
            Simulation.Create();
            TextureMan.Create();
            ImageMan.Create();
            SpriteSheetMan.Create();
            SpriteBatchMan.Create();
            SpriteGameMan.Create();
            SpriteGameProxyMan.Create();
            SpriteBoxMan.Create();
            GlyphMan.Create();
            FontMan.Create();
            GameObjectNodeMan.Create();
            ColPairMan.Create();
            AudioPlaylistMan.Create();
            TimerEventMan.Create();

            pSceneContext = new SceneContext();
        }

        public override void Update()
		{
            GlobalTimer.Update(this.GetTime());

            // Hack to proof of concept... 
            /*if (Azul.Keyboard.KeyPressed(Azul.AZUL_KEY.KEY_1) == true)
            {
                pSceneContext.SetState(SceneContext.Scene.Select);
            }

            if (Azul.Keyboard.KeyPressed(Azul.AZUL_KEY.KEY_2) == true)
            {
                pSceneContext.SetState(SceneContext.Scene.Play);
            }

            if (Azul.Keyboard.KeyPressed(Azul.AZUL_KEY.KEY_3) == true)
            {
                pSceneContext.SetState(SceneContext.Scene.Over);
            }*/

            // Update the scene
            pSceneContext.GetState().Update(this.GetTime());
        }

		public override void Draw()
		{
            pSceneContext.GetState().Draw();
        }

		public override void UnLoadContent()
		{
            FontMan.Destroy();
            GlyphMan.Destroy();
            ColPairMan.Destroy();
            GameObjectNodeMan.Destroy();
            SpriteGameProxyMan.Destroy();
            TimerEventMan.Destroy();
            SpriteBoxMan.Destroy();
			SpriteBatchMan.Destroy();
			SpriteGameMan.Destroy();
			ImageMan.Destroy();
			TextureMan.Destroy();
		}

        public override void DisplayHeader()
		{
			Console.Write(this.Header());
		}

		public override void DisplayFooter()
		{
			Console.Write(this.Footer());
		}
    }
}

// --- End of File ---
