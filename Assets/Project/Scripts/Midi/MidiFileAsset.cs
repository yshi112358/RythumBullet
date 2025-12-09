using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Midi
{
    // ScriptableObject class used for storing a MIDI file asset
    sealed public class MidiFileAsset : ScriptableObject
    {
        [SerializeField]
        private string _trackName;
        [SerializeField]
        private List<MidiNote> _tracks = new List<MidiNote>();
        public string trackName => _trackName;
        public List<MidiNote> tracks => _tracks;
        public void SetTrackName(string input)
        {
            _trackName = input;
        }
        public void AddTrack(MidiNote input)
        {
            _tracks.Add(input);
        }
    }
}