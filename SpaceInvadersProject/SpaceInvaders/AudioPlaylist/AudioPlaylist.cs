using System;
using System.Diagnostics;

namespace SE456
{
    public class AudioPlaylist : SLink
    {
        public enum Name
        {
            March,

            Uninitialized
        }

        public AudioPlaylist()
        {
            this.name = AudioPlaylist.Name.Uninitialized;
            this.poAudioClips = new SLinkMan();
            this.pIterator = this.poAudioClips.GetIterator();
        }

        public void Set(AudioPlaylist.Name name)
        {
            this.name = name;
            this.poAudioClips = new SLinkMan();
            this.pIterator = this.poAudioClips.GetIterator();
        }

        public AudioClip Add(AudioClip.Name name, string file)
        {
            Debug.Assert(name != AudioClip.Name.Uninitialized);

            AudioClip pNode = new AudioClip(AudioClip.Name.sndVader0, AudioPlaylistMan.psSoundEngine.AddSoundSourceFromFile(file));
            this.poAudioClips.AddToFront(pNode);
            this.pIterator = poAudioClips.GetIterator();

            return pNode;
        }

        public IrrKlang.ISoundSource GetFrame()
        {
            if (this.pIterator.IsDone()) this.pIterator.First();

            AudioClip pNode = (AudioClip)this.pIterator.Current();
            Debug.Assert(pNode != null);

            this.pIterator.Next();

            return pNode.poSoundSource;
        }

        public override Enum GetName()
        {
            return this.name;
        }

        public override void Wash()
        {
            this.name = AudioPlaylist.Name.Uninitialized;
            while (this.poAudioClips.GetIterator().First() != null)
            {
                this.poAudioClips.RemoveFromFront();
            }
            this.pIterator = null;

            base.baseWash();
        }

        public override void Dump()
        {
            Debug.WriteLine("   Name: {0} ({1})", this.GetName(), this.GetHashCode());

            base.baseDump();
        }

        public AudioPlaylist.Name name;
        protected SLinkMan poAudioClips;
        protected Iterator pIterator;
    }
}
