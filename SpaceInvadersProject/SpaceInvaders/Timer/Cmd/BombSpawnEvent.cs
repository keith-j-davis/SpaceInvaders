//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//-----------------------------------------------------------------------------
using System;
using System.Diagnostics;

namespace SE456
{
    class BombSpawnEvent : Command
    {
        public BombSpawnEvent(Random pRandom, InvaderGrid pGrid)
        {
            this.pBombRoot = GameObjectNodeMan.Find(GameObject.Name.BombRoot);
            Debug.Assert(this.pBombRoot != null);

            this.pSBProjectile = SpriteBatchMan.Find(SpriteBatch.Name.Projectile);
            Debug.Assert(this.pSBProjectile != null);

            this.pSBHBProjectile = SpriteBatchMan.Find(SpriteBatch.Name.HitBoxProjectile);
            Debug.Assert(this.pSBHBProjectile != null);

            this.pRandom = pRandom;
            this.pGrid = pGrid;
        }

        override public void Execute(float deltaTime)
        {
            // Get column count
            int colCount = 0;
            DLink pColumn = pGrid.GetHead();
            while (pColumn != null)
            {
                colCount++;
                pColumn = pColumn.pNext;
            }

            // Get random column
            float column = pRandom.Next(1, colCount+1);
            pColumn = pGrid.GetHead();
            for (int i = 1; i < column; ++i)
            {
                pColumn = pColumn.pNext;
            }

            // Get lowest child
            InvaderColumn pInvaderColumn = (InvaderColumn)pColumn;
            if (pInvaderColumn != null)
            {
                InvaderCategory pInvader = (InvaderCategory)pInvaderColumn.GetHead();
                float x = pInvader.x;
                float lowY = pInvader.y;
                while (pInvader != null)
                {
                    if (pInvader.y < lowY)
                    {
                        lowY = pInvader.y;
                    }
                    pInvader = (InvaderCategory)pInvader.pNext;
                }

                //Debug.WriteLine("{0}", lowY);

                // Create Bomb
                float type = pRandom.Next(1, 4);
                Bomb pBomb = null;

                if (type == 1)
                {
                    pBomb = new Bomb(GameObject.Name.Bomb, SpriteGame.Name.PlungerShot, new FallDagger(), x, lowY);
                }
                else if (type == 2)
                {
                    pBomb = new Bomb(GameObject.Name.Bomb, SpriteGame.Name.RollingShot, new FallStraight(), x, lowY);
                }
                else if (type == 3)
                {
                    pBomb = new Bomb(GameObject.Name.Bomb, SpriteGame.Name.SquigglyShot, new FallZigZag(), x, lowY);
                }
                else
                {
                    Debug.Assert(false);
                }

                pBomb.ActivateCollisionSprite(this.pSBHBProjectile);
                pBomb.ActivateSprite(this.pSBProjectile);

                // Attach the missile to the Bomb root
                GameObject pBombRoot = GameObjectNodeMan.Find(GameObject.Name.BombRoot);
                Debug.Assert(pBombRoot != null);

                // Add to GameObject Tree - {update and collisions}
                pBombRoot.Add(pBomb);
            }

            TimerEventMan.Add(TimerEvent.Name.BombSpawn, this, 0.25f * pRandom.Next(1, 17));
        }

        GameObject pBombRoot;
        SpriteBatch pSBProjectile;
        SpriteBatch pSBHBProjectile;
        Random pRandom;
        InvaderGrid pGrid;
    }
}

// --- End of File ---
