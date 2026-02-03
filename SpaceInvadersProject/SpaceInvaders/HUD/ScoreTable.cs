using System;
using System.Diagnostics;

namespace SE456
{
    public class ScoreTable
    {
        public ScoreTable()
        {
            FontMan.Add(Font.Name.Play, SpriteBatch.Name.Texts, "PLAY", Glyph.Name.SpaceInvaders, 280f, 550f);
            FontMan.Add(Font.Name.SpaceInvaders, SpriteBatch.Name.Texts, "SPACE     INVADERS", Glyph.Name.SpaceInvaders, 200f, 500f);
            FontMan.Add(Font.Name.Table, SpriteBatch.Name.Texts, "*SCORE  ADVANCE  TABLE*", Glyph.Name.SpaceInvaders, 160f, 400f);
            FontMan.Add(Font.Name.Mystery, SpriteBatch.Name.Texts, "=?  MYSTERY", Glyph.Name.SpaceInvaders, 260f, 350f);
            FontMan.Add(Font.Name.Points30, SpriteBatch.Name.Texts, "=30  POINTS", Glyph.Name.SpaceInvaders, 260f, 300f);
            FontMan.Add(Font.Name.Points20, SpriteBatch.Name.Texts, "=20  POINTS", Glyph.Name.SpaceInvaders, 260f, 250f);
            Font f = FontMan.Add(Font.Name.Points10, SpriteBatch.Name.Texts, "=10  POINTS", Glyph.Name.SpaceInvaders, 260f, 200f);
            f.SetColor(0f, 1f, 0f);

            SpriteBatch pTexts = SpriteBatchMan.Find(SpriteBatch.Name.Texts);

            InvaderCategory pI = new Octopus(SpriteGame.Name.OctopusStatic, 230f, 204f);
            pI.pSpriteProxy.pRealSprite.SwapColor(ScoreTable.psGreen);
            pI.ActivateSprite(pTexts);

            pI = new Crab(SpriteGame.Name.CrabStatic, 230f, 254f);
            pI.ActivateSprite(pTexts);

            pI = new Squid(SpriteGame.Name.SquidStatic, 230f, 304f);
            pI.ActivateSprite(pTexts);

            UfoCategory pU = new Ufo(SpriteGame.Name.SaucerStatic, 230f, 354f, false);
            pU.ActivateSprite(pTexts);
        }

        static Azul.Color psGreen = new Azul.Color(0f, 1f, 0f);
    }
}
