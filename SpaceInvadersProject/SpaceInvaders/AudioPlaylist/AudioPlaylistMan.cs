using System;
using System.Diagnostics;

namespace SE456
{
    public class AudioPlaylistMan : ManBase
    {
        protected AudioPlaylistMan(int minReserveCount, int growthRate)
            : base(new SLinkMan(), new SLinkMan(), minReserveCount, growthRate)
        {
            AudioPlaylistMan.psAudioPlaylistCompare = new AudioPlaylist();

            AudioPlaylistMan.psSoundEngine = new IrrKlang.ISoundEngine();
        }

        static public void Create(int minReserveCount = 0, int growthRate = 1)
        {
            Debug.Assert(minReserveCount >= 0);
            Debug.Assert(growthRate > 0);

            Debug.Assert(AudioPlaylistMan.psInstance == null);

            AudioPlaylistMan.psInstance = new AudioPlaylistMan(minReserveCount, growthRate);
        }

        static public void Destroy(bool showStats = false)
        {
            if (showStats)
            {
                AudioPlaylistMan.DumpStats();
            }
        }

        static public AudioPlaylist Add(AudioPlaylist.Name name)
        {
            Debug.Assert(name != AudioPlaylist.Name.Uninitialized);

            AudioPlaylistMan pPool = AudioPlaylistMan.privGetInstance();
            AudioPlaylist pNode = (AudioPlaylist)pPool.baseAdd();
            pNode.Set(name);
            return pNode;
        }

        static public AudioPlaylist Find(AudioPlaylist.Name name)
        {
            Debug.Assert(name != AudioPlaylist.Name.Uninitialized);

            AudioPlaylistMan.psAudioPlaylistCompare.name = name;

            AudioPlaylistMan pPool = AudioPlaylistMan.privGetInstance();
            return (AudioPlaylist)pPool.baseFind(AudioPlaylistMan.psAudioPlaylistCompare);
        }

        static public void Remove(AudioPlaylist pNode)
        {
            Debug.Assert(pNode != null);

            AudioPlaylistMan.privGetInstance().baseRemove(pNode);
        }

        public static void Dump()
        {
            Debug.WriteLine("\n   ------ AudioPlaylist Man: ------");

            AudioPlaylistMan.privGetInstance().baseDump();

        }

        public static void DumpStats()
        {
            Debug.WriteLine("\n   ------ AudioPlaylist Man: ------");

            AudioPlaylistMan.privGetInstance().baseDumpStats();

            Debug.WriteLine("   ------------\n");
        }

        protected override NodeBase derivedCreateNode()
        {
            return new AudioPlaylist();
        }

        static protected AudioPlaylistMan privGetInstance()
        {
            Debug.Assert(AudioPlaylistMan.psInstance != null);
            return AudioPlaylistMan.psInstance;
        }

        static protected AudioPlaylist psAudioPlaylistCompare;
        static protected AudioPlaylistMan psInstance = null;

        static public IrrKlang.ISoundEngine psSoundEngine;
    }
}
