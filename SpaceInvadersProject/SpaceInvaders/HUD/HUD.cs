using System;
using System.Diagnostics;

namespace SE456
{
    public class HUD
    {
        public void Reset()
        {
            this.score1 = 0;
            this.numCredits = 0;
            this.gameOver = false;

            this.UpdateScore1(0);
            this.ResetLives(3);
        }

        // Game Play Screen
        public HUD()
        {
            this.score1 = 0;
            this.numCredits = 0;
            this.gameOver = false;
            this.hiScore = 0;

            FontMan.Add(Font.Name.Score1_Title, SpriteBatch.Name.Texts, "SCORE<1>", Glyph.Name.SpaceInvaders, 26f, 740f);
            this.pScore1 = FontMan.Add(Font.Name.Score1, SpriteBatch.Name.Texts, this.score1 + "", Glyph.Name.SpaceInvaders, 52f, 700f);

            FontMan.Add(Font.Name.Score2_Title, SpriteBatch.Name.Texts, "SCORE<2>", Glyph.Name.SpaceInvaders, 503f, 740f);
            this.pScore2 = FontMan.Add(Font.Name.Score2, SpriteBatch.Name.Texts, "0000", Glyph.Name.SpaceInvaders, 557, 700);

            FontMan.Add(Font.Name.HiScore_Title, SpriteBatch.Name.Texts, "HI-SCORE", Glyph.Name.SpaceInvaders, 265, 740);
            this.pHiScore = FontMan.Add(Font.Name.HiScore, SpriteBatch.Name.Texts, this.hiScore + "", Glyph.Name.SpaceInvaders, 300, 700);

            this.pLives = FontMan.Add(Font.Name.Lives, SpriteBatch.Name.Texts, "", Glyph.Name.SpaceInvaders, 25, 30);
            ResetLives(3);
            
            FontMan.Add(Font.Name.Credits_Title, SpriteBatch.Name.Texts, "CREDIT", Glyph.Name.SpaceInvaders, 485, 30);
            this.pCredits = FontMan.Add(Font.Name.Credits, SpriteBatch.Name.Texts, "0" + this.numCredits, Glyph.Name.SpaceInvaders, 608, 30);
        }

        // Game Over
        public HUD(int ignore)
        {
            this.score1 = 0;
            this.numCredits = 0;
            this.gameOver = false;
            this.hiScore = 0;

            FontMan.Add(Font.Name.Score1_Title, SpriteBatch.Name.Texts, "SCORE<1>", Glyph.Name.SpaceInvaders, 26f, 740f);
            this.pScore1 = FontMan.Add(Font.Name.Score1, SpriteBatch.Name.Texts, this.score1 + "", Glyph.Name.SpaceInvaders, 52f, 700f);

            FontMan.Add(Font.Name.Score2_Title, SpriteBatch.Name.Texts, "SCORE<2>", Glyph.Name.SpaceInvaders, 503f, 740f);
            this.pScore2 = FontMan.Add(Font.Name.Score2, SpriteBatch.Name.Texts, "0000", Glyph.Name.SpaceInvaders, 557, 700);

            FontMan.Add(Font.Name.HiScore_Title, SpriteBatch.Name.Texts, "HI-SCORE", Glyph.Name.SpaceInvaders, 265, 740);
            this.pHiScore = FontMan.Add(Font.Name.HiScore, SpriteBatch.Name.Texts, this.hiScore + "", Glyph.Name.SpaceInvaders, 300, 700);

            this.pLives = FontMan.Add(Font.Name.Lives, SpriteBatch.Name.Texts, "", Glyph.Name.SpaceInvaders, 25, 30);
            ResetLives(0);

            FontMan.Add(Font.Name.Credits_Title, SpriteBatch.Name.Texts, "CREDIT", Glyph.Name.SpaceInvaders, 485, 30);
            this.pCredits = FontMan.Add(Font.Name.Credits, SpriteBatch.Name.Texts, "0" + this.numCredits, Glyph.Name.SpaceInvaders, 608, 30);
        }

        // Select
        public HUD(bool ignore)
        {
            this.score1 = 0;
            this.numCredits = 0;
            this.gameOver = false;
            this.hiScore = 0;

            FontMan.Add(Font.Name.Score1_Title, SpriteBatch.Name.Texts, "SCORE<1>", Glyph.Name.SpaceInvaders, 26f, 740f);
            this.pScore1 = FontMan.Add(Font.Name.Score1, SpriteBatch.Name.Texts, "0000", Glyph.Name.SpaceInvaders, 52f, 700f);

            FontMan.Add(Font.Name.Score2_Title, SpriteBatch.Name.Texts, "SCORE<2>", Glyph.Name.SpaceInvaders, 503f, 740f);
            this.pScore2 = FontMan.Add(Font.Name.Score2, SpriteBatch.Name.Texts, "0000", Glyph.Name.SpaceInvaders, 557, 700);

            FontMan.Add(Font.Name.HiScore_Title, SpriteBatch.Name.Texts, "HI-SCORE", Glyph.Name.SpaceInvaders, 265, 740);
            this.pHiScore = FontMan.Add(Font.Name.HiScore, SpriteBatch.Name.Texts, this.hiScore + "", Glyph.Name.SpaceInvaders, 300, 700);

            this.pLives = FontMan.Add(Font.Name.Lives, SpriteBatch.Name.Texts, "", Glyph.Name.SpaceInvaders, 25, 30);

            FontMan.Add(Font.Name.Credits_Title, SpriteBatch.Name.Texts, "CREDIT", Glyph.Name.SpaceInvaders, 485, 30);
            this.pCredits = FontMan.Add(Font.Name.Credits, SpriteBatch.Name.Texts, "0" + this.numCredits, Glyph.Name.SpaceInvaders, 608, 30);
        }

        public void ResetLives(int lives)
        {
            this.numLives = lives;

            if (lives > 2)
            {
                this.pReserveShip2 = new ReserveShip(GameObject.Name.ReserveShip, SpriteGame.Name.Player, 133, 33);
            }
            if (lives > 1)
            {
                this.pReserveShip1 = new ReserveShip(GameObject.Name.ReserveShip, SpriteGame.Name.Player, 88, 33);
            }

            this.pLives.UpdateMessage("" + this.numLives);
        }

        public void ReduceLives()
        {
            this.numLives--;

            if (this.numLives == 2)
            {
                this.pReserveShip2.Remove();
            }
            else if (this.numLives == 1)
            {
                this.pReserveShip1.Remove();
            }
            else if (this.numLives == 0)
            {
                this.gameOver = true;
            }

            this.pLives.UpdateMessage("" + this.numLives);
        }

        public void UpdateScore1(int points)
        {
            this.score1 += points;

            if (this.score1 > this.hiScore)
            {
                UpdateHiScore(this.score1);
            }

            this.pScore1.UpdateMessage("" + this.score1);
        }

        public void SetScore1(int total)
        {
            this.score1 = total;

            this.pScore1.UpdateMessage("" + this.score1);
        }

        public void UpdateHiScore(int value)
        {
            this.hiScore = value;
            this.pHiScore.UpdateMessage("" + this.hiScore);
        }

        public Font pScore1;
        public int score1;

        public Font pHiScore;
        public int hiScore;

        public Font pScore2;

        public Font pLives;
        private int numLives;

        private ReserveShip pReserveShip1 = null;
        private ReserveShip pReserveShip2 = null;

        public Font pCredits;
        private int numCredits;

        public bool gameOver;
    }
}
