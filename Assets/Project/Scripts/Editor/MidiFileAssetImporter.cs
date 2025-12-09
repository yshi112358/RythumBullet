using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEditor.AssetImporters;

namespace Project.Midi
{
    // Custom importer for .mid files
    [ScriptedImporter(1, "mid")]
    sealed class MidiFileAssetImporter : ScriptedImporter
    {
        [SerializeField] float _tempo = 120;

        public override void OnImportAsset(AssetImportContext context)
        {
            var name = System.IO.Path.GetFileNameWithoutExtension(assetPath);

            // Main MIDI file asset
            var buffer = File.ReadAllBytes(context.assetPath);
            MidiFileDeserializer tmp = new MidiFileDeserializer(buffer);
            var asset = tmp.Load(_tempo);
            // asset.name = name;
            context.AddObjectToAsset("MidiFileAsset", asset);
            context.SetMainObject(asset);

            // // Contained tracks
            // for (var i = 0; i < asset.tracks.Length; i++)
            // {
            //     var track = asset.tracks[i];
            //     track.name = name + " Track " + (i + 1);
            //     track.template.tempo = _tempo;
            //     context.AddObjectToAsset(track.name, track);
            // }
        }
    }
}