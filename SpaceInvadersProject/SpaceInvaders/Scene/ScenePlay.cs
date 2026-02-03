//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace SE456
{
    public class ScenePlay : SceneState
    {
        public ScenePlay(SceneContext pSceneContext)
        {
            Debug.Assert(pSceneContext != null);
            this.pSceneContext = pSceneContext;
            this.Initialize();
        }

        SceneContext pSceneContext;
        public HUD pHUD;
        public March pMarch;
        public InvaderGrid pGrid;
        public ShieldRoot pShieldRootA;
        public ShieldRoot pShieldRootB;
        public ShieldRoot pShieldRootC;
        public ShieldRoot pShieldRootD;
        public int prevScore;

        public override void Handle()
        {

        }

        public override void Initialize()
        {
            //---------------------------------------------------------------------------------------------------------
            // Create Images
            //---------------------------------------------------------------------------------------------------------

            ImageMan.Add(Image.Name.Wall, Texture.Name.SpaceInvaders, 115, 36, 20, 10);

            ImageMan.Add(Image.Name.BrickTopLeft, Texture.Name.SpaceInvaders, 113, 31, 6, 4);
            ImageMan.Add(Image.Name.BrickLeft, Texture.Name.SpaceInvaders, 113, 35, 6, 4);
            ImageMan.Add(Image.Name.BrickMiddle, Texture.Name.SpaceInvaders, 119, 31, 6, 4);
            ImageMan.Add(Image.Name.BrickBottomLeft, Texture.Name.SpaceInvaders, 119, 43, 6, 4);
            ImageMan.Add(Image.Name.BrickBottomRight, Texture.Name.SpaceInvaders, 125, 43, 6, 4);
            ImageMan.Add(Image.Name.BrickTopRight, Texture.Name.SpaceInvaders, 131, 31, 6, 4);
            ImageMan.Add(Image.Name.BrickRight, Texture.Name.SpaceInvaders, 131, 35, 6, 4);

            ImageMan.Add(Image.Name.OctopusB, Texture.Name.SpaceInvaders, 18, 3, 12, 8);
            ImageMan.Add(Image.Name.CrabA, Texture.Name.SpaceInvaders, 33, 3, 11, 8);
            ImageMan.Add(Image.Name.SquidB, Texture.Name.SpaceInvaders, 72, 3, 8, 8);
            ImageMan.Add(Image.Name.AlienExplosion, Texture.Name.SpaceInvaders, 83, 3, 13, 8);
            ImageMan.Add(Image.Name.SaucerExplosion, Texture.Name.SpaceInvaders, 118, 3, 21, 8);
            ImageMan.Add(Image.Name.Player, Texture.Name.SpaceInvaders, 3, 14, 13, 8);
            ImageMan.Add(Image.Name.PlayerExplosionA, Texture.Name.SpaceInvaders, 19, 14, 16, 8);
            ImageMan.Add(Image.Name.PlayerExplosionB, Texture.Name.SpaceInvaders, 38, 14, 16, 8);
            ImageMan.Add(Image.Name.AlienPullYA, Texture.Name.SpaceInvaders, 57, 14, 15, 8);
            ImageMan.Add(Image.Name.AlienPullYB, Texture.Name.SpaceInvaders, 75, 14, 15, 8);
            ImageMan.Add(Image.Name.AlienPullUpsideDownYA, Texture.Name.SpaceInvaders, 93, 14, 14, 8);
            ImageMan.Add(Image.Name.AlienPullUpsideDownYB, Texture.Name.SpaceInvaders, 110, 14, 14, 8);
            ImageMan.Add(Image.Name.PlayerShot, Texture.Name.SpaceInvaders, 3, 29, 1, 4);
            ImageMan.Add(Image.Name.PlayerShotExplosion, Texture.Name.SpaceInvaders, 7, 25, 8, 8);
            ImageMan.Add(Image.Name.SquigglyShotA, Texture.Name.SpaceInvaders, 18, 26, 3, 7);
            ImageMan.Add(Image.Name.SquigglyShotB, Texture.Name.SpaceInvaders, 24, 26, 3, 7);
            ImageMan.Add(Image.Name.SquigglyShotC, Texture.Name.SpaceInvaders, 30, 26, 3, 7);
            ImageMan.Add(Image.Name.SquigglyShotD, Texture.Name.SpaceInvaders, 36, 26, 3, 7);
            ImageMan.Add(Image.Name.PlungerShotA, Texture.Name.SpaceInvaders, 42, 27, 3, 6);
            ImageMan.Add(Image.Name.PlungerShotB, Texture.Name.SpaceInvaders, 48, 27, 3, 6);
            ImageMan.Add(Image.Name.PlungerShotC, Texture.Name.SpaceInvaders, 54, 27, 3, 6);
            ImageMan.Add(Image.Name.PlungerShotD, Texture.Name.SpaceInvaders, 60, 27, 3, 6);
            ImageMan.Add(Image.Name.RollingShotA, Texture.Name.SpaceInvaders, 65, 26, 3, 7);
            ImageMan.Add(Image.Name.RollingShotB, Texture.Name.SpaceInvaders, 70, 26, 3, 7);
            ImageMan.Add(Image.Name.RollingShotC, Texture.Name.SpaceInvaders, 75, 26, 3, 7);
            ImageMan.Add(Image.Name.RollingShotD, Texture.Name.SpaceInvaders, 80, 26, 3, 7);
            ImageMan.Add(Image.Name.AlienShotExplosion, Texture.Name.SpaceInvaders, 86, 25, 6, 8);

            //---------------------------------------------------------------------------------------------------------
            // Create SpriteSheets
            //---------------------------------------------------------------------------------------------------------

            SpriteSheet pSS = SpriteSheetMan.Add(SpriteSheet.Name.Octopus);
            pSS.Attach(Image.Name.OctopusB);
            pSS.Attach(Image.Name.OctopusA);

            pSS = SpriteSheetMan.Add(SpriteSheet.Name.Crab);
            pSS.Attach(Image.Name.CrabB);
            pSS.Attach(Image.Name.CrabA);

            pSS = SpriteSheetMan.Add(SpriteSheet.Name.Squid);
            pSS.Attach(Image.Name.SquidB);
            pSS.Attach(Image.Name.SquidA);

            pSS = SpriteSheetMan.Add(SpriteSheet.Name.PlayerExplosion);
            pSS.Attach(Image.Name.PlayerExplosionB);
            pSS.Attach(Image.Name.PlayerExplosionA);

            pSS = SpriteSheetMan.Add(SpriteSheet.Name.SaucerExplosion);
            pSS.Attach(Image.Name.SaucerExplosion);

            pSS = SpriteSheetMan.Add(SpriteSheet.Name.AlienPullY);
            pSS.Attach(Image.Name.AlienPullYB);
            pSS.Attach(Image.Name.AlienPullYA);

            pSS = SpriteSheetMan.Add(SpriteSheet.Name.AlienPullUpsideDownY);
            pSS.Attach(Image.Name.AlienPullUpsideDownYB);
            pSS.Attach(Image.Name.AlienPullUpsideDownYA);

            pSS = SpriteSheetMan.Add(SpriteSheet.Name.SquigglyShot);
            pSS.Attach(Image.Name.SquigglyShotD);
            pSS.Attach(Image.Name.SquigglyShotC);
            pSS.Attach(Image.Name.SquigglyShotB);
            pSS.Attach(Image.Name.SquigglyShotA);

            pSS = SpriteSheetMan.Add(SpriteSheet.Name.PlungerShot);
            pSS.Attach(Image.Name.PlungerShotD);
            pSS.Attach(Image.Name.PlungerShotC);
            pSS.Attach(Image.Name.PlungerShotB);
            pSS.Attach(Image.Name.PlungerShotA);

            pSS = SpriteSheetMan.Add(SpriteSheet.Name.RollingShot);
            pSS.Attach(Image.Name.RollingShotD);
            pSS.Attach(Image.Name.RollingShotC);
            pSS.Attach(Image.Name.RollingShotB);
            pSS.Attach(Image.Name.RollingShotA);

            //---------------------------------------------------------------------------------------------------------
            // Create Sprites
            //---------------------------------------------------------------------------------------------------------

            SpriteGameMan.Add(SpriteGame.Name.Wall, Image.Name.Wall, 672, 3);

            SpriteGameMan.Add(SpriteGame.Name.BrickTopLeft, Image.Name.BrickTopLeft, 18, 12);
            SpriteGameMan.Add(SpriteGame.Name.BrickLeft, Image.Name.BrickLeft, 18, 12);
            SpriteGameMan.Add(SpriteGame.Name.BrickMiddle, Image.Name.BrickMiddle, 18, 12);
            SpriteGameMan.Add(SpriteGame.Name.BrickBottomLeft, Image.Name.BrickBottomLeft, 18, 12);
            SpriteGameMan.Add(SpriteGame.Name.BrickBottomRight, Image.Name.BrickBottomRight, 18, 12);
            SpriteGameMan.Add(SpriteGame.Name.BrickTopRight, Image.Name.BrickTopRight, 18, 12);
            SpriteGameMan.Add(SpriteGame.Name.BrickRight, Image.Name.BrickRight, 18, 12);

            SpriteGameMan.Add(SpriteGame.Name.Crab, Image.Name.CrabA, 28, 25);
            SpriteGameMan.Add(SpriteGame.Name.Octopus, Image.Name.OctopusA, 36, 25);
            SpriteGameMan.Add(SpriteGame.Name.Squid, Image.Name.SquidA, 24, 25);
            SpriteGameMan.Add(SpriteGame.Name.AlienExplosion, Image.Name.AlienExplosion, 39, 24);
            SpriteGameMan.Add(SpriteGame.Name.Saucer, Image.Name.Saucer, 48, 24);
            SpriteGameMan.Add(SpriteGame.Name.SaucerExplosion, Image.Name.SaucerExplosion, 63, 24);
            SpriteGameMan.Add(SpriteGame.Name.Player, Image.Name.Player, 39, 24);
            SpriteGameMan.Add(SpriteGame.Name.PlayerExplosion, Image.Name.PlayerExplosionA, 48, 24);
            SpriteGameMan.Add(SpriteGame.Name.AlienPullY, Image.Name.AlienPullYA, 45, 24);
            SpriteGameMan.Add(SpriteGame.Name.AlienPullUpsideDownY, Image.Name.AlienPullUpsideDownYA, 42, 24);
            SpriteGameMan.Add(SpriteGame.Name.PlayerShot, Image.Name.PlayerShot, 3, 12);
            SpriteGameMan.Add(SpriteGame.Name.PlayerShotExplosion, Image.Name.PlayerShotExplosion, 24, 24);
            SpriteGameMan.Add(SpriteGame.Name.SquigglyShot, Image.Name.SquigglyShotA, 9, 21);
            SpriteGameMan.Add(SpriteGame.Name.PlungerShot, Image.Name.PlungerShotA, 9, 18);
            SpriteGameMan.Add(SpriteGame.Name.RollingShot, Image.Name.RollingShotA, 9, 21);
            SpriteGameMan.Add(SpriteGame.Name.AlienShotExplosion, Image.Name.AlienShotExplosion, 18, 24);

            //---------------------------------------------------------------------------------------------------------
            // Create SpriteBatch
            //---------------------------------------------------------------------------------------------------------
            this.poSpriteBatchMan = new SpriteBatchMan(3, 1);
            SpriteBatchMan.SetActive(this.poSpriteBatchMan);

            SpriteBatchMan.Add(SpriteBatch.Name.Wall, 0); // Low Rendered First (on bottom)
            SpriteBatchMan.Add(SpriteBatch.Name.HitBoxInvader, 1);
            SpriteBatchMan.Add(SpriteBatch.Name.HitBoxColumn, 2);
            SpriteBatchMan.Add(SpriteBatch.Name.HitBoxGrid, 3);
            SpriteBatchMan.Add(SpriteBatch.Name.Invader, 4);
            SpriteBatchMan.Add(SpriteBatch.Name.Projectile, 4);
            SpriteBatchMan.Add(SpriteBatch.Name.HitBoxProjectile, 0);
            SpriteBatchMan.Add(SpriteBatch.Name.Player, 4);
            SpriteBatchMan.Add(SpriteBatch.Name.HitBoxShield, 5);
            SpriteBatchMan.Add(SpriteBatch.Name.Shield, 4);
            SpriteBatchMan.Add(SpriteBatch.Name.Texts, 5); // High Rendered Last (on top)

            //-----------------------------------------------------------------
            // Create Audio
            //-----------------------------------------------------------------

            AudioPlaylistMan.psSoundEngine.SoundVolume = 0.1f;

            AudioPlaylist pAP = AudioPlaylistMan.Add(AudioPlaylist.Name.March);
            pAP.Add(AudioClip.Name.sndVader3, "fastinvader4.wav");
            pAP.Add(AudioClip.Name.sndVader2, "fastinvader3.wav");
            pAP.Add(AudioClip.Name.sndVader1, "fastinvader2.wav");
            pAP.Add(AudioClip.Name.sndVader1, "fastinvader1.wav");

            //-----------------------------------------------------------------
            // Input
            //-----------------------------------------------------------------

            InputSubject pInputSubject;
            pInputSubject = InputMan.GetArrowRightSubject();
            pInputSubject.Attach(new MoveRightObserver());

            pInputSubject = InputMan.GetArrowLeftSubject();
            pInputSubject.Attach(new MoveLeftObserver());

            pInputSubject = InputMan.GetSpaceSubject();
            pInputSubject.Attach(new ShootObserver());

            Simulation.SetState(Simulation.State.Realtime);

            //-----------------------------------------------------------------
            // Game
            //-----------------------------------------------------------------

            pHUD = new HUD();
            pMarch = new March(pHUD, this);

            // Shields
            pShieldRootA = new ShieldRoot(GameObject.Name.ShieldRoot, SpriteGame.Name.NullObject, 100f, 150f);
            GameObjectNodeMan.Attach(pShieldRootA);

            pShieldRootB = new ShieldRoot(GameObject.Name.ShieldRoot, SpriteGame.Name.NullObject, 240f, 150f);
            GameObjectNodeMan.Attach(pShieldRootB);

            pShieldRootC = new ShieldRoot(GameObject.Name.ShieldRoot, SpriteGame.Name.NullObject, 380f, 150f);
            GameObjectNodeMan.Attach(pShieldRootC);

            pShieldRootD = new ShieldRoot(GameObject.Name.ShieldRoot, SpriteGame.Name.NullObject, 520f, 150f);
            GameObjectNodeMan.Attach(pShieldRootD);

            // Missile
            MissileGroup pMissileGroup = new MissileGroup();
            pMissileGroup.ActivateSprite(SpriteBatchMan.Find(SpriteBatch.Name.Projectile));
            pMissileGroup.ActivateCollisionSprite(SpriteBatchMan.Find(SpriteBatch.Name.HitBoxProjectile));
            GameObjectNodeMan.Attach(pMissileGroup);

            // UFO
            UfoRoot pUFO = new UfoRoot();
            pUFO.ActivateSprite(SpriteBatchMan.Find(SpriteBatch.Name.Invader));
            pUFO.ActivateCollisionSprite(SpriteBatchMan.Find(SpriteBatch.Name.HitBoxInvader));
            GameObjectNodeMan.Attach(pUFO);

            // SHIP
            ShipRoot pShipRoot = new ShipRoot(GameObject.Name.ShipRoot, SpriteGame.Name.NullObject, 0f, 0f);
            GameObjectNodeMan.Attach(pShipRoot);
            ShipMan.Create();

            // ### TREE 1
            InvaderFactory pFgrid = new InvaderFactory(SpriteBatch.Name.Invader, SpriteBatch.Name.HitBoxGrid);
            pGrid = (InvaderGrid)pFgrid.Create(GameObject.Name.InvaderGrid, InvaderCategory.Type.Grid, 86f, 400f);
            GameObjectNodeMan.Attach(pGrid);

            // ### TREE 2
            WallFactory pFwall = new WallFactory(SpriteBatch.Name.Texts, SpriteBatch.Name.Wall);
            GameObject pWallGroup = pFwall.Create(GameObject.Name.WallGroup, WallCategory.Type.WallGroup, 12f, 350f);
            GameObjectNodeMan.Attach(pWallGroup);

            // ### TREE
            BumperFactory pFbumper = new BumperFactory(SpriteBatch.Name.Texts, SpriteBatch.Name.Wall);
            GameObject pBumperGroup = pFbumper.Create(GameObject.Name.BumperGroup, BumperCategory.Type.BumperGroup, 25f, 100f);
            GameObjectNodeMan.Attach(pBumperGroup);

            //--------------------------------------------------------
            // Bomb
            //--------------------------------------------------------

            SpriteBatch pSB_Bomb = SpriteBatchMan.Find(SpriteBatch.Name.Projectile);

            BombRoot pBombRoot = new BombRoot(GameObject.Name.BombRoot, SpriteGame.Name.NullObject, 0.0f, 0.0f);
            pBombRoot.ActivateCollisionSprite(SpriteBatchMan.Find(SpriteBatch.Name.HitBoxProjectile));
            GameObjectNodeMan.Attach(pBombRoot);

            //-----------------------------------------------------------------
            // Observers
            //-----------------------------------------------------------------

            // ### COLLISION PAIR BETWEEN TREE 1 AND TREE 2
            ColPair pColPair = ColPairMan.Add(ColPair.Name.Alien_Wall, pGrid, pWallGroup);
            pColPair.Attach(new GridObserver(pMarch));
            pColPair.Attach(new WallColObserver(pMarch));

            pColPair = ColPairMan.Add(ColPair.Name.Missile_Wall, pMissileGroup, pWallGroup);
            pColPair.Attach(new ShipReadyObserver());
            pColPair.Attach(new ShipRemoveMissileObserver());

            pColPair = ColPairMan.Add(ColPair.Name.Alien_Missile, pMissileGroup, pGrid);
            pColPair.Attach(new ShipReadyObserver());
            pColPair.Attach(new ShipRemoveMissileObserver());
            pColPair.Attach(new RemoveAlienObserver(pMarch));

            pColPair = ColPairMan.Add(ColPair.Name.Bumper_Ship, pShipRoot, pBumperGroup);
            pColPair.Attach(new BumperObserver());

            pColPair = ColPairMan.Add(ColPair.Name.Missile_ShieldA, pMissileGroup, pShieldRootA);
            pColPair.Attach(new ShipReadyObserver());
            pColPair.Attach(new ShipRemoveMissileObserver());
            pColPair.Attach(new RemoveBrickObserver());

            pColPair = ColPairMan.Add(ColPair.Name.Missile_ShieldB, pMissileGroup, pShieldRootB);
            pColPair.Attach(new ShipReadyObserver());
            pColPair.Attach(new ShipRemoveMissileObserver());
            pColPair.Attach(new RemoveBrickObserver());

            pColPair = ColPairMan.Add(ColPair.Name.Missile_ShieldC, pMissileGroup, pShieldRootC);
            pColPair.Attach(new ShipReadyObserver());
            pColPair.Attach(new ShipRemoveMissileObserver());
            pColPair.Attach(new RemoveBrickObserver());

            pColPair = ColPairMan.Add(ColPair.Name.Missile_ShieldD, pMissileGroup, pShieldRootD);
            pColPair.Attach(new ShipReadyObserver());
            pColPair.Attach(new ShipRemoveMissileObserver());
            pColPair.Attach(new RemoveBrickObserver());

            // Bomb vs Bottom
            pColPair = ColPairMan.Add(ColPair.Name.Bomb_Wall, pBombRoot, pWallGroup);
            pColPair.Attach(new BombObserver());

            pColPair = ColPairMan.Add(ColPair.Name.Bomb_Missile, pBombRoot, pMissileGroup);
            pColPair.Attach(new BombMissileObserver());

            pColPair = ColPairMan.Add(ColPair.Name.Bomb_Missile, pMissileGroup, pBombRoot);
            pColPair.Attach(new ShipReadyObserver());
            pColPair.Attach(new ShipRemoveMissileObserver());

            pColPair = ColPairMan.Add(ColPair.Name.Bomb_Shield, pBombRoot, pShieldRootA);
            pColPair.Attach(new BombObserver());
            pColPair.Attach(new RemoveBrickObserver());

            pColPair = ColPairMan.Add(ColPair.Name.Bomb_Shield, pBombRoot, pShieldRootB);
            pColPair.Attach(new BombObserver());
            pColPair.Attach(new RemoveBrickObserver());

            pColPair = ColPairMan.Add(ColPair.Name.Bomb_Shield, pBombRoot, pShieldRootC);
            pColPair.Attach(new BombObserver());
            pColPair.Attach(new RemoveBrickObserver());

            pColPair = ColPairMan.Add(ColPair.Name.Bomb_Shield, pBombRoot, pShieldRootD);
            pColPair.Attach(new BombObserver());
            pColPair.Attach(new RemoveBrickObserver());

            pColPair = ColPairMan.Add(ColPair.Name.Bomb_Player, pBombRoot, pShipRoot);
            pColPair.Attach(new BombObserver());
            pColPair.Attach(new PlayerObserver(pMarch));

            pColPair = ColPairMan.Add(ColPair.Name.Missile_UFO, pMissileGroup, pUFO);
            pColPair.Attach(new ShipReadyObserver());
            pColPair.Attach(new ShipRemoveMissileObserver());
            pColPair.Attach(new RemoveUfoObserver(pMarch));

            //-----------------------------------------------------------------
            // Events
            //-----------------------------------------------------------------
            Random pRandom = new Random();
            TimerEventMan.Add(TimerEvent.Name.UfoSpawn, new UFOSpawnEvent(pRandom), pRandom.Next(10, 21));
            TimerEventMan.Add(TimerEvent.Name.BombSpawn, new BombSpawnEvent(pRandom, pGrid), 0.25f * pRandom.Next(1, 17));
            TimerEventMan.Add(TimerEvent.Name.UfoBombSpawnEvent, new UfoBombSpawnEvent(pRandom), 0.25f * pRandom.Next(1, 17));


            //TimerEventMan.Add(TimerEvent.Name.UpdateHUDCmd, new UpdateHUDCmd(pHUD, pMarch), 0f);
            TimerEventMan.Add(TimerEvent.Name.MoveGridCmd, new MoveGridCmd(pGrid, pMarch), 0f);
            TimerEventMan.Add(TimerEvent.Name.PlaylistCmd, new PlaylistCmd(AudioPlaylist.Name.March, pMarch), 0f);

            TimerEventMan.Add(TimerEvent.Name.Animation, new AnimationCmd(SpriteGame.Name.SaucerExplosion, SpriteSheet.Name.SaucerExplosion, pMarch), 0f);
            TimerEventMan.Add(TimerEvent.Name.Animation, new AnimationCmd(SpriteGame.Name.Octopus, SpriteSheet.Name.Octopus, pMarch), 0f);
            TimerEventMan.Add(TimerEvent.Name.Animation, new AnimationCmd(SpriteGame.Name.Crab, SpriteSheet.Name.Crab, pMarch), 0f);
            TimerEventMan.Add(TimerEvent.Name.Animation, new AnimationCmd(SpriteGame.Name.Squid, SpriteSheet.Name.Squid, pMarch), 0f);
            TimerEventMan.Add(TimerEvent.Name.Animation, new AnimationCmd(SpriteGame.Name.PlayerExplosion, SpriteSheet.Name.PlayerExplosion, pMarch), 0f);
            TimerEventMan.Add(TimerEvent.Name.Animation, new AnimationCmd(SpriteGame.Name.AlienPullY, SpriteSheet.Name.AlienPullY, pMarch), 0f);
            TimerEventMan.Add(TimerEvent.Name.Animation, new AnimationCmd(SpriteGame.Name.AlienPullUpsideDownY, SpriteSheet.Name.AlienPullUpsideDownY, pMarch), 0f);
            TimerEventMan.Add(TimerEvent.Name.Animation, new AnimationCmd(SpriteGame.Name.SquigglyShot, SpriteSheet.Name.SquigglyShot, pMarch), 0f);
            TimerEventMan.Add(TimerEvent.Name.Animation, new AnimationCmd(SpriteGame.Name.PlungerShot, SpriteSheet.Name.PlungerShot, pMarch), 0f);
            TimerEventMan.Add(TimerEvent.Name.Animation, new AnimationCmd(SpriteGame.Name.RollingShot, SpriteSheet.Name.RollingShot, pMarch), 0f);

            TurnOffHitBoxes();

            prevScore = 0;
        }

        public void ResetInvaderGrid()
        {
            ((InvaderGrid)GameObjectNodeMan.Find(GameObject.Name.InvaderGrid)).Reset();
        }

        public override void Update(float systemTime)
        {
            // Single Step, Free running...
            Simulation.Update(systemTime);

            // Input
            InputMan.Update();

            // Run based on simulation stepping
            if (Simulation.GetTimeStep() > 0.0f)
            {
                // Snd update - keeps everything moving and updating smoothly
                AudioPlaylistMan.psSoundEngine.Update();

                // Fire off the timer events
                TimerEventMan.Update(Simulation.GetTotalTime());

                // walk through all objects and push to proxy
                GameObjectNodeMan.Update();

                // Do the collision checks
                ColPairMan.Process();

                // Do delayed deletion
                DelayedObjectMan.Process();

                if (pHUD.gameOver)
                {
                    pHUD.gameOver = false;
                    prevScore = pHUD.score1;
                    TimerEventMan.Add(TimerEvent.Name.TriggerGameOver, new TriggerGameOverCmd(this.pSceneContext), 2f);
                }
            }

            if (Azul.Keyboard.KeyPressed(Azul.AZUL_KEY.KEY_T) == true)
            {
                TurnOffHitBoxes();
            }

            if (Azul.Keyboard.KeyPressed(Azul.AZUL_KEY.KEY_Y) == true)
            {
                TurnOnHitBoxes();
            }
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

            // Update timer since last pause
            float t0 = GlobalTimer.GetTime();
            float t1 = this.TimeAtPause;
            float delta = t0 - t1;
            TimerEventMan.PauseUpdate(delta);
        }
        public override void Leaving()
        {

            // Need a better way to do this
            this.TimeAtPause = GlobalTimer.GetTime();
        }

        private void TurnOffHitBoxes()
        {
            SpriteBatch pSB = SpriteBatchMan.Find(SpriteBatch.Name.HitBoxGrid);
            Debug.Assert(pSB != null);
            pSB.Disable();

            pSB = SpriteBatchMan.Find(SpriteBatch.Name.HitBoxColumn);
            Debug.Assert(pSB != null);
            pSB.Disable();

            pSB = SpriteBatchMan.Find(SpriteBatch.Name.HitBoxInvader);
            Debug.Assert(pSB != null);
            pSB.Disable();

            pSB = SpriteBatchMan.Find(SpriteBatch.Name.HitBoxProjectile);
            Debug.Assert(pSB != null);
            pSB.Disable();

            pSB = SpriteBatchMan.Find(SpriteBatch.Name.HitBoxShield);
            Debug.Assert(pSB != null);
            pSB.Disable();

            pSB = SpriteBatchMan.Find(SpriteBatch.Name.Wall);
            Debug.Assert(pSB != null);
            pSB.Disable();
        }

        private void TurnOnHitBoxes()
        {
            SpriteBatch pSB = SpriteBatchMan.Find(SpriteBatch.Name.HitBoxGrid);
            Debug.Assert(pSB != null);
            pSB.Enable();

            pSB = SpriteBatchMan.Find(SpriteBatch.Name.HitBoxColumn);
            Debug.Assert(pSB != null);
            pSB.Enable();

            pSB = SpriteBatchMan.Find(SpriteBatch.Name.HitBoxInvader);
            Debug.Assert(pSB != null);
            pSB.Enable();

            pSB = SpriteBatchMan.Find(SpriteBatch.Name.HitBoxProjectile);
            Debug.Assert(pSB != null);
            pSB.Enable();

            pSB = SpriteBatchMan.Find(SpriteBatch.Name.HitBoxShield);
            Debug.Assert(pSB != null);
            pSB.Enable();

            pSB = SpriteBatchMan.Find(SpriteBatch.Name.Wall);
            Debug.Assert(pSB != null);
            pSB.Enable();
        }

        // ---------------------------------------------------
        // Data
        // ---------------------------------------------------
        public SpriteBatchMan poSpriteBatchMan;
    }
}

// --- End of File ---
