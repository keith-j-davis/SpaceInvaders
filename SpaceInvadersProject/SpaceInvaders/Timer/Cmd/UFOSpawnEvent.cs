//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//-----------------------------------------------------------------------------
using System;
using System.Diagnostics;

namespace SE456
{
    public class UFOSpawnEvent : Command
    {
        public UFOSpawnEvent(Random pRandom)
        {
            this.pUfoRoot = GameObjectNodeMan.Find(GameObject.Name.UfoRoot);
            Debug.Assert(this.pUfoRoot != null);

            this.pSBufo = SpriteBatchMan.Find(SpriteBatch.Name.Invader);
            Debug.Assert(this.pSBufo != null);

            this.pSBhitbox = SpriteBatchMan.Find(SpriteBatch.Name.HitBoxInvader);
            Debug.Assert(this.pSBhitbox != null);

            this.pRandom = pRandom;
        }

        override public void Execute(float deltaTime)
        {
            // Create Ufo
            float type = pRandom.Next(1, 3);
            Ufo pUfo = null;

            if (type == 1)
            {
                pUfo = new Ufo(SpriteGame.Name.Saucer, -100, 650);
                pUfo.dx = 2f;
            }
            else if (type == 2)
            {
                pUfo = new Ufo(SpriteGame.Name.Saucer, 772, 650);
                pUfo.dx = -2f;
            }
            else
            {
                Debug.Assert(false);
            }

            pUfo.ActivateCollisionSprite(this.pSBhitbox);
            pUfo.ActivateSprite(this.pSBufo);

            pUfoRoot.Add(pUfo);

            TimerEventMan.Add(TimerEvent.Name.UfoSpawn, this, pRandom.Next(10, 21));
        }

        GameObject pUfoRoot;
        SpriteBatch pSBufo;
        SpriteBatch pSBhitbox;
        Random pRandom;
    }
}

// --- End of File ---
