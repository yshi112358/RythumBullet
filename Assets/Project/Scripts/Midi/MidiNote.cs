using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Midi
{
    [System.Serializable]
    public class MidiNote
    {
        [SerializeField]
        private int _pitch;
        [SerializeField]
        private float _time;
        public int pitch => _pitch;
        public float time => _time;

        public MidiNote(int pitch, int time, float bpm, int bpqn)
        {
            _pitch = pitch;
            _time = ((float)time / bpqn) * (60f / bpm);
        }
    }
}