using System;
using System.Diagnostics;

namespace SE456
{
    public class AudioClip : SLink
    {
        public enum Name
        {
            sndVader0,
            sndVader1,
            sndVader2,
            sndVader3,

            missileFired,
            missileCollision,
            playerCollision,
            alienDeath,

            UFOSound,

            Uninitialized
        }

        public AudioClip(AudioClip.Name name, IrrKlang.ISoundSource poSoundSource)
            : base()
        {
            Debug.Assert(name != AudioClip.Name.Uninitialized);
            Debug.Assert(poSoundSource != null);

            this.name = name;
            this.poSoundSource = poSoundSource;
        }

        public override Enum GetName()
        {
            return this.name;
        }

        public override void Wash()
        {
            this.name = AudioClip.Name.Uninitialized;
            this.poSoundSource = null;
        }

        public override void Dump()
        {
        }

        public AudioClip.Name name;
        public IrrKlang.ISoundSource poSoundSource;
    }
}
