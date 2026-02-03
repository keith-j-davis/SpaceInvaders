//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System.Diagnostics;

namespace SE456
{
    abstract public class ColVisitor : DLink
    {
        public virtual void Visit(ShieldRoot s)
        {
            Debug.WriteLine("Visit by ShieldRoot not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(ShieldColumn s)
        {
            Debug.WriteLine("Visit by ShieldColumn not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(ShieldBrick s)
        {
            Debug.WriteLine("Visit by ShieldBrick not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(InvaderGrid pHost)
        {
            // no differed to subcass
            Debug.WriteLine("Visit by InvaderGrid not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(InvaderColumn pHost)
        {
            // no differed to subcass
            Debug.WriteLine("Visit by InvaderColumn not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(UfoRoot pHost)
        {
            // no differed to subcass
            Debug.WriteLine("Visit by UFORoot not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(Ufo pHost)
        {
            // no differed to subcass
            Debug.WriteLine("Visit by UFO not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(Crab pHost)
        {
            // no differed to subcass
            Debug.WriteLine("Visit by Crab not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(Octopus pHost)
        {
            // no differed to subcass
            Debug.WriteLine("Visit by Octopus not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(Squid pHost)
        {
            // no differed to subcass
            Debug.WriteLine("Visit by Squid not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(Missile pHost)
        {
            // no differed to subcass
            Debug.WriteLine("Visit by Missile not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(MissileGroup pHost)
        {
            // no differed to subcass
            Debug.WriteLine("Visit by MissileGroup not implemented");
            Debug.Assert(false);
        }
       
        public virtual void Visit(GameObjectNull pHost)
        {
            // no differed to subcass
            Debug.WriteLine("Visit by NullGameObject not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(WallGroup pHost)
        {
            Debug.WriteLine("Visit by WallGroup not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(WallRight pHost)
        {
            Debug.WriteLine("Visit by WallRight not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(BumperGroup pHost)
        {
            Debug.WriteLine("Visit by BumperGroup not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(BumperLeft pHost)
        {
            Debug.WriteLine("Visit by BumperLeft not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(BumperRight pHost)
        {
            Debug.WriteLine("Visit by BumperRight not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(WallLeft pHost)
        {
            Debug.WriteLine("Visit by WallLeft not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(WallTop pHost)
        {
            Debug.WriteLine("Visit by WallTop not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(WallBottom pHost)
        {
            Debug.WriteLine("Visit by WallBottom not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(Ship pHost)
        {
            Debug.WriteLine("Visit by WallTop not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(ShipRoot pHost)
        {
            Debug.WriteLine("Visit by WallTop not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(Bomb b)
        {
            // no differed to subcass
            Debug.WriteLine("Visit by Bomb not implemented");
            Debug.Assert(false);
        }

        public virtual void Visit(BombRoot b)
        {
            Debug.WriteLine("Visit by BombRoot not implemented");
            Debug.Assert(false);
        }

        abstract public void Accept(ColVisitor other);
    }

}

// --- End of File ---
