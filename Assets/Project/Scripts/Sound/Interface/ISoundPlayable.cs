using UnityEngine;

namespace Project.Sound.Interface
{
    public interface ISoundPlayable
    {
        AudioSource audioSource { get; }
        AudioClip audioClip { get; }
        void PlaySound();
        void StopSound();
    }
}

