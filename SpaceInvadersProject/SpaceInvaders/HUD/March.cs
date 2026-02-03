using System;
using System.Diagnostics;

namespace SE456
{
    public class March
    {
        public March(HUD pHUD, ScenePlay pScenePlay)
        {
            this.pHUD = pHUD;
            this.pScenePlay = pScenePlay;
            ResetMarch();
        }

        public void ResetMarch()
        {
            ResetCount();
            this.delay = 0.7f;
            this.distance = 4f;
            this.numClears = 0;
        }

        private void ResetCount()
        {
            this.count = 55;
        }

        public void KillPlayer(Ship pShip)
        {
            this.pHUD.ReduceLives();
        }

        public void KillUFO()
        {
            this.pHUD.UpdateScore1(50);
        }

        public void KillAlien(InvaderCategory pInvader)
        {
            this.count--;
            
            this.delay -= 0.0118f;
            if (this.delay < 0.05f)
            {
                this.delay = 0.05f;
            }
            this.distance += 0.218f;
            if (this.distance > 16f)
            {
                this.distance = 16f;
            }

            Debug.WriteLine("Count:{0} | Delay:{1} | Distance:{2}", this.count, this.delay, this.distance);

            switch (pInvader.name)
            {
                case GameObject.Name.Octopus:
                    this.pHUD.UpdateScore1(10);
                    break;
                case GameObject.Name.Crab:
                    this.pHUD.UpdateScore1(20);
                    break;
                case GameObject.Name.Squid:
                    this.pHUD.UpdateScore1(30);
                    break;
                default:
                    Debug.Assert(false);
                    break;
            }

            if (this.count == 0)
            {
                this.numClears++;

                ResetCount();
                
                pScenePlay.ResetInvaderGrid();

                pScenePlay.pShieldRootA.Clear();
                pScenePlay.pShieldRootA.Reset();
                pScenePlay.pShieldRootB.Clear();
                pScenePlay.pShieldRootB.Reset();
                pScenePlay.pShieldRootC.Clear();
                pScenePlay.pShieldRootC.Reset();
                pScenePlay.pShieldRootD.Clear();
                pScenePlay.pShieldRootD.Reset();

                if (numClears < 7)
                {
                    this.delay = 0.7f - numClears * 0.1f;
                    this.distance = 4f + 2 * numClears;
                }
                else
                {
                    this.delay = 0.05f;
                    this.distance = 16f;
                }
            }
        }

        public void EndGame()
        {
            this.pHUD.gameOver = true;
        }

        protected int count;
        public float delay;
        public float distance;
        public HUD pHUD;
        protected ScenePlay pScenePlay;
        protected int numClears;
    }
}
