using System;
using System.Diagnostics;

namespace SE456
{
    class UfoBombSpawnEvent : Command
    {
        public UfoBombSpawnEvent(Random pRandom)
        {
            this.pUfoRoot = (UfoRoot)GameObjectNodeMan.Find(GameObject.Name.UfoRoot);
            Debug.Assert(this.pUfoRoot != null);

            this.pSBProjectile = SpriteBatchMan.Find(SpriteBatch.Name.Projectile);
            Debug.Assert(this.pSBProjectile != null);

            this.pSBHBProjectile = SpriteBatchMan.Find(SpriteBatch.Name.HitBoxProjectile);
            Debug.Assert(this.pSBHBProjectile != null);

            this.pRandom = pRandom;
        }

        override public void Execute(float deltaTime)
        {
            Ufo pChild = (Ufo)pUfoRoot.GetHead();

            if (pChild != null)
            {

                // Create Bomb
                float type = pRandom.Next(1, 4);
                Bomb pBomb = null;

                if (type == 1)
                {
                    pBomb = new Bomb(GameObject.Name.Bomb, SpriteGame.Name.PlungerShot, new FallDagger(), pChild.x, pChild.y - 5f);
                }
                else if (type == 2)
                {
                    pBomb = new Bomb(GameObject.Name.Bomb, SpriteGame.Name.RollingShot, new FallStraight(), pChild.x, pChild.y - 5f);
                }
                else if (type == 3)
                {
                    pBomb = new Bomb(GameObject.Name.Bomb, SpriteGame.Name.SquigglyShot, new FallZigZag(), pChild.x, pChild.y - 5f);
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
            TimerEventMan.Add(TimerEvent.Name.UfoBombSpawnEvent, this, 0.25f * pRandom.Next(1, 17));
        }

        UfoRoot pUfoRoot;
        SpriteBatch pSBProjectile;
        SpriteBatch pSBHBProjectile;
        Random pRandom;
    }
}