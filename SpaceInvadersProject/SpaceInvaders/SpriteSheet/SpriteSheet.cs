using System;
using System.Diagnostics;

namespace SE456
{
    public class SpriteSheet : SLink
    {
        public enum Name
        {
            Octopus,
            Crab,
            Squid,

            PlayerExplosion,
            SaucerExplosion,

            AlienPullY,
            AlienPullUpsideDownY,

            SquigglyShot,
            PlungerShot,
            RollingShot,

            Uninitialized
        }

        public SpriteSheet()
        {
            this.name = SpriteSheet.Name.Uninitialized;
            this.poImageNodes = new SLinkMan();
            this.pIterator = null;
        }

        public void Set(SpriteSheet.Name name)
        {
            Debug.Assert(name != SpriteSheet.Name.Uninitialized);
            Debug.Assert(this.poImageNodes.GetIterator().First() == null);

            this.name = name;
            this.pIterator = this.poImageNodes.GetIterator();
        }

        public ImageNode Attach(Image.Name name)
        {
            Debug.Assert(name != Image.Name.Uninitialized);

            ImageNode pNode = new ImageNode(ImageMan.Find(name));
            Debug.Assert(pNode != null);

            this.poImageNodes.AddToFront(pNode);
            this.pIterator = poImageNodes.GetIterator();

            return pNode;
        }

        public Image GetFrame()
        {
            if (this.pIterator.IsDone())
            {
                this.pIterator.First();
            }

            ImageNode pNode = (ImageNode)this.pIterator.Current();
            Debug.Assert(pNode != null);

            this.pIterator.Next();

            return pNode.pImage;
        }

        public override Enum GetName()
        {
            return this.name;
        }

        public override void Wash()
        {
            this.name = SpriteSheet.Name.Uninitialized;
            while (this.poImageNodes.GetIterator().First() != null)
            {
                this.poImageNodes.RemoveFromFront();
            }
            this.pIterator = null;

            base.baseWash();
        }

        public override void Dump()
        {
            Debug.WriteLine("   Name: {0} ({1})", this.GetName(), this.GetHashCode());

            base.baseDump();
        }

        public SpriteSheet.Name name;
        protected SLinkMan poImageNodes;
        protected Iterator pIterator;
    }
}
