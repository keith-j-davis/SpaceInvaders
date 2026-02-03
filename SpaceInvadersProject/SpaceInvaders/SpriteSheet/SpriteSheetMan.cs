using System;
using System.Diagnostics;

namespace SE456
{
    public class SpriteSheetMan : ManBase
    {
        protected SpriteSheetMan(int minReserveCount, int growthRate)
            : base(new SLinkMan(), new SLinkMan(), minReserveCount, growthRate)
        {
            psSpriteSheetCompare = new SpriteSheet();
        }

        static public void Create(int minReserveCount = 0, int growthRate = 1)
        {
            Debug.Assert(minReserveCount >= 0);
            Debug.Assert(growthRate > 0);

            Debug.Assert(SpriteSheetMan.psInstance == null);

            SpriteSheetMan.psInstance = new SpriteSheetMan(minReserveCount, growthRate);
        }

        static public void Destroy(bool showStats = false)
        {
            if (showStats)
            {
                SpriteSheetMan.DumpStats();
            }
        }

        static public SpriteSheet Add(SpriteSheet.Name name)
        {
            Debug.Assert(name != SpriteSheet.Name.Uninitialized);

            SpriteSheetMan pPool = SpriteSheetMan.privGetInstance();
            SpriteSheet pNode = (SpriteSheet)pPool.baseAdd();
            pNode.Set(name);
            return pNode;
        }

        static public SpriteSheet Find(SpriteSheet.Name name)
        {
            Debug.Assert(name != SpriteSheet.Name.Uninitialized);

            SpriteSheetMan.psSpriteSheetCompare.name = name;

            SpriteSheetMan pPool = SpriteSheetMan.privGetInstance();
            return (SpriteSheet)pPool.baseFind(SpriteSheetMan.psSpriteSheetCompare);
        }

        static public void Remove(SpriteSheet pNode)
        {
            Debug.Assert(pNode != null);

            SpriteSheetMan.privGetInstance().baseRemove(pNode);
        }

        public static void Dump()
        {
            Debug.WriteLine("\n   ------ SpriteSheet Man: ------");

            SpriteSheetMan.privGetInstance().baseDump();

        }

        public static void DumpStats()
        {
            Debug.WriteLine("\n   ------ SpriteSheet Man: ------");

            SpriteSheetMan.privGetInstance().baseDumpStats();

            Debug.WriteLine("   ------------\n");
        }

        protected override NodeBase derivedCreateNode()
        {
            return new SpriteSheet();
        }

        static protected SpriteSheetMan privGetInstance()
        {
            Debug.Assert(SpriteSheetMan.psInstance != null);
            return SpriteSheetMan.psInstance;
        }

        static protected SpriteSheet psSpriteSheetCompare;
        static protected SpriteSheetMan psInstance = null;
    }
}
