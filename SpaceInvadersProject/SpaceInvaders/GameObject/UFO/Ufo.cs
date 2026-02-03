//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using System;
using System.Diagnostics;

namespace SE456
{
    public class Ufo : UfoCategory
    {
        public Ufo(SpriteGame.Name spriteName, float posX, float posY)
            : base(GameObject.Name.UFO, spriteName, posX, posY)
        {
            this.x = posX;
            this.y = posY;
            this.pSpriteProxy.pRealSprite.SwapColor(Ufo.psRed);
            this.Update();

            this.dx = 0f;

            AudioPlaylistMan.psSoundEngine.Play2D(pUFOSound.poSoundSource, false, false, false);
        }

        public Ufo(SpriteGame.Name spriteName, float posX, float posY, bool ignore)
            : base(GameObject.Name.UFO, spriteName, posX, posY)
        {
            this.x = posX;
            this.y = posY;
            this.Update();
            this.dx = 0f;
        }

        public void Splat()
        {
            SpriteGameProxy pSplat = SpriteGameProxyMan.Add(SpriteGame.Name.SaucerExplosion);
            pSplat.pRealSprite.SwapColor(Ufo.psRed);
            pSplat.x = this.x;
            pSplat.y = this.y;
            pSplat.Update();
            (SpriteBatchMan.Find(SpriteBatch.Name.Invader)).Attach(pSplat);

            TimerEventMan.Add(TimerEvent.Name.RemoveSplat, new RemoveSplatCmd(pSplat), 0.5f);
            TimerEventMan.Add(TimerEvent.Name.ShowPoints, new ShowPointsCmd("50", this.x - 20f, this.y), 0.5f);

            Remove();
        }

        public override void Remove()
        {
            // Since the Root object is being drawn
            // 1st set its size to zero
            this.poColObj.poColRect.Set(0, 0, 0, 0);
            base.Update();

            // Update the parent (missile root)
            GameObject pParent = (GameObject)this.pParent;
            pParent.Update();

            // Now remove it
            base.Remove();
        }

        public void SafeRemove()
        {
            base.Remove();
            //Debug.WriteLine("Safe Removal");
        }

        public override void Accept(ColVisitor other)
        {         
            other.Visit(this);
        }

        public override void Visit(MissileGroup m)
        {
            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(m);
            ColPair.Collide(pGameObj, this);
        }

        public override void Visit(Missile m)
        {
            ColPair pColPair = ColPairMan.GetActiveColPair();
            pColPair.SetCollision(m, this);
            pColPair.NotifyListeners();
        }

        public override void Update()
        {
            this.x += this.dx;
            base.Update();
        }

        static Azul.Color psRed = new Azul.Color(1f, 0f, 0f);
        public float dx;
        static AudioClip pUFOSound = new AudioClip(AudioClip.Name.UFOSound, AudioPlaylistMan.psSoundEngine.AddSoundSourceFromFile("ufo_lowpitch.wav"));
    }
}
