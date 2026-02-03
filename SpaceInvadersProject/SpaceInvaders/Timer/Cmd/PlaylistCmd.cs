using System;
using System.Diagnostics;

namespace SE456
{
    public class PlaylistCmd : Command
    {
        public PlaylistCmd(AudioPlaylist.Name name, March pMarch)
            : base()
        {
            Debug.Assert(name != AudioPlaylist.Name.Uninitialized);

            this.pAudioPlaylist = AudioPlaylistMan.Find(name);
            Debug.Assert(this.pAudioPlaylist != null);

            this.pMarch = pMarch;
        }

        public override void Execute(float deltaTime)
        {
            Debug.Assert(deltaTime >= 0f);

            IrrKlang.ISoundSource pFrame = this.pAudioPlaylist.GetFrame();
            Debug.Assert(pFrame != null);

            AudioPlaylistMan.psSoundEngine.Play2D(pFrame, false, false, false);

            TimerEventMan.Add(TimerEvent.Name.PlaylistCmd, this, this.pMarch.delay);
        }

        protected AudioPlaylist pAudioPlaylist;
        protected March pMarch;
    }
}
