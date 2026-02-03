//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System.Diagnostics;

namespace SE456
{
    public class SceneOver : SceneState
    {
        public SceneOver(SceneContext pSceneContext)
        {
            Debug.Assert(pSceneContext != null);
            this.pSceneContext = pSceneContext;
            this.Initialize();
        }

        SceneContext pSceneContext;
        HUD pHUD;
        Key pKey;

        public override void Handle()
        {

        }
        public override void Initialize()
        {
            this.poSpriteBatchMan = new SpriteBatchMan(3, 1);
            SpriteBatchMan.SetActive(this.poSpriteBatchMan);

            SpriteBatchMan.Add(SpriteBatch.Name.Texts, 5);

            Font pFont = FontMan.Add(Font.Name.TestMessage, SpriteBatch.Name.Texts, "GAME    OVER", Glyph.Name.SpaceInvaders, 240, 620);
            pFont.SetColor(1f, 0f, 0f);

            pHUD = new HUD(0);
            pKey = new Key(Azul.AZUL_KEY.KEY_1, new GoToSelectScreen(this.pSceneContext));

            pFont = FontMan.Add(Font.Name.TestMessage, SpriteBatch.Name.Texts, "PRESS  1", Glyph.Name.SpaceInvaders, 50, 100);
            pFont.SetColor(1f, 1f, 0f);
        }
        public override void Update(float systemTime)
        {
            // walk through all objects and push to flyweight
            GameObjectNodeMan.Update();

            pKey.Update();
        }
        public override void Draw()
        {
            // draw all objects
            SpriteBatchMan.Draw();
        }
        public override void Entering()
        {
            // update SpriteBatchMan()
            SpriteBatchMan.SetActive(this.poSpriteBatchMan);

            pHUD.SetScore1(pSceneContext.poScenePlay.prevScore);
            pHUD.UpdateHiScore(pSceneContext.poScenePlay.pHUD.hiScore);

        }
        public override void Leaving()
        {
            // update SpriteBatchMan()
            this.TimeAtPause = TimerEventMan.GetCurrTime();
        }

        // ---------------------------------------------------
        // Data
        // ---------------------------------------------------
        public SpriteBatchMan poSpriteBatchMan;
    }
}

// --- End of File ---
