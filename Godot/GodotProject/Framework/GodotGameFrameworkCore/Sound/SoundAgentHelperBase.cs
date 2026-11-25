//------------------------------------------------------------
// Game Framework
// Copyright © 2013-2021 Jiang Yin. All rights reserved.
// Homepage: https://gameframework.cn/
// Feedback: mailto:ellan@gameframework.cn
//------------------------------------------------------------

using GameFramework.Sound;
using Godot;
using System;

namespace GodotGameFramework.Sound
{
    public abstract partial class SoundAgentHelperBase : AudioStreamPlayer, ISoundAgentHelper
    {
        public abstract float Length { get; }

        public abstract float Time { get; set; }
        public abstract bool Mute { get; set; }
        public abstract int Priority { get; set; }
        public abstract float Volume { get; set; }
        public abstract float Pitch { get; set; }
        public abstract float PanStereo { get; set; }
        public abstract float SpatialBlend { get; set; }
        public abstract float MaxDistance { get; set; }
        public abstract float DopplerLevel { get; set; }
        bool ISoundAgentHelper.IsPlaying => this.Playing;
        public abstract event EventHandler<ResetSoundAgentEventArgs> ResetSoundAgent;

        public abstract void Pause(float fadeOutSeconds);
        new public abstract void Play(float fadeInSeconds);
        public abstract void Reset();

        public abstract void Resume(float fadeInSeconds);

        public abstract bool SetSoundAsset(object soundAsset);

        public abstract void Stop(float fadeOutSeconds);
    }
}
