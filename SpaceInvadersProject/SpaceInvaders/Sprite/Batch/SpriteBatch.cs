//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    public class SpriteBatch : DLink
    {
        //------------------------------------
        // Enum
        //------------------------------------
        public enum Name
        {
            Wall,
            HitBoxInvader,
            HitBoxColumn,
            HitBoxGrid,
            Invader,
            Projectile,
            HitBoxProjectile,
            Player,
            Texts,
            Shield,
            HitBoxShield,

            Uninitialized
        }

        //------------------------------------
        // Constructors
        //------------------------------------
        public SpriteBatch()
            : base()
        {
            this.mName = SpriteBatch.Name.Uninitialized;

            this.poSpriteNodeMan = new SpriteNodeMan();
            Debug.Assert(this.poSpriteNodeMan != null);

            this.isEnabled = true;
            this.priority = 0;
        }

        public override bool HasIndexGTE(object thatPriority)
        {
            Debug.Assert(thatPriority is int);

            return this.priority >= (int)thatPriority;
        }

        public void Enable()
        {
            this.isEnabled = true;
        }

        public void Disable()
        {
            this.isEnabled = false;
        }

        public bool IsEnabled()
        {
            return this.isEnabled;
        }

        public void Draw()
        {
            if (this.isEnabled) this.poSpriteNodeMan.Draw();
        }

        //------------------------------------
        // Methods
        //------------------------------------
        public void Set(SpriteBatch.Name _name, int priority, int _reserveNum = 3, int _reserveGrow = 1)
        {
			Debug.Assert(_name != SpriteBatch.Name.Uninitialized);

            this.mName = _name;
            this.priority = priority;
            this.poSpriteNodeMan.Set(_name, _reserveNum, _reserveGrow);
            this.isEnabled = true;
        }

        public void SetName(SpriteBatch.Name _name)
        {
            this.mName = _name;
        }

        public SpriteNodeMan GetSpriteNodeMan()
        {
            return this.poSpriteNodeMan;
        }
        public SpriteNode Attach(GameObject pGameObj)
        {
            Debug.Assert(pGameObj != null);
            SpriteNode pNode = this.poSpriteNodeMan.Attach(pGameObj.pSpriteProxy);


            // Initialize SpriteBatchNode
            pNode.Set(pGameObj.pSpriteProxy, this.poSpriteNodeMan);

            // Back pointer
            this.poSpriteNodeMan.SetSpriteBatch(this);

            return pNode;
        }

        public SpriteNode Attach(SpriteBase _pNode)
        {
            SpriteNode pNode = this.poSpriteNodeMan.Attach(_pNode);

            // Initialize SpriteBatchNode
            pNode.Set(_pNode, this.poSpriteNodeMan);

            // Back pointer
            this.poSpriteNodeMan.SetSpriteBatch(this);

            return pNode;
        }

        //------------------------------------
        // Override
        //------------------------------------
        override public Enum GetName()
		{
			return this.mName;
		}
        override public void Wash()
        {
            this.mName = Name.Uninitialized;
            this.isEnabled = true;
            this.priority = 0;

            base.baseWash();
        }
        override public void Dump()
        {
            // we are using HASH code as its unique identifier 
            Debug.WriteLine("   {0} ({1})", this.GetName(), this.GetHashCode());

            // Data:
            Debug.WriteLine("   Name: {0} ({1})", this.GetName(), this.GetHashCode());

			base.baseDump();
		}

        //------------------------------------
        // Data
        //------------------------------------
        public Name mName;
        private readonly SpriteNodeMan poSpriteNodeMan;

        protected int priority;
        protected bool isEnabled;
    }
}

// --- End of File ---
