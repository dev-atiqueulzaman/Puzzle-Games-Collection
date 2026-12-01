using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    [CreateAssetMenu(fileName = "Audio Clips", menuName = "Data/Core/Audio Clips")]
    public class BrickAudioClips : ScriptableObject
    {
        [BrickBoxGroup("UI", "UI")]
        public AudioClip buttonSound;

        [BrickBoxGroup("Gameplay", "Gameplay")]
        public AudioClip blockPick;
        
        [BrickBoxGroup("Gameplay")]
        public AudioClip blockDestroy;

        [BrickBoxGroup("Gameplay")]
        public AudioClip win;
        
        [BrickBoxGroup("Gameplay")]
        public AudioClip lose;

        [BrickBoxGroup("Gameplay")]
        public AudioClip revive;

        [BrickBoxGroup("Gameplay")]
        public AudioClip actionDone;
    }
}

// -----------------
// Audio Controller v 0.4
// -----------------