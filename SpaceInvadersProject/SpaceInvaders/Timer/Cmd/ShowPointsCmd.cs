using System;
using System.Diagnostics;

namespace SE456
{
    public class ShowPointsCmd : Command
    {
        public ShowPointsCmd(string value, float x = 0f, float y = 0f)
        {
            this.x = x;
            this.y = y;
            this.pMsg = value;
        }

        public override void Execute(float deltaTime)
        {
            pPoints.Set(Font.Name.Saucer, this.pMsg, Glyph.Name.SpaceInvaders, this.x, this.y);
            pPoints.SetColor(1f, 0f, 0f);
            pPoints.UpdateMessage(this.pMsg);

            this.pMsg = "";
            TimerEventMan.Add(TimerEvent.Name.ShowPoints, this, 0.5f);
        }

        float x;
        float y;
        string pMsg;

        static Font pPoints = FontMan.Add(Font.Name.Saucer, SpriteBatch.Name.Invader, "", Glyph.Name.SpaceInvaders, 0f, 0f);
    }
}