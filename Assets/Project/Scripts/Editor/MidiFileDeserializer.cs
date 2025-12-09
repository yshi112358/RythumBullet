using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Midi
{
    // SMF file deserializer implementation
    class MidiFileDeserializer
    {
        private int _index = 0;
        private byte[] _data;

        public MidiFileDeserializer(byte[] data)
        {
            _data = data;
        }

        public MidiFileAsset Load(float bpm)
        {
            MidiFileAsset midiFileAsset = new MidiFileAsset();
            for (int n = 0; n < _data.Length; n++)
                if (_data[n] == 143)
                    Debug.Log("Hity¥" + n);

            if (!IsByteString("MThd"))
                Debug.Log("Error");
            int _headerLength = ByteToInt(4);
            int _midiType = ByteToInt(2);
            int _trackCnt = ByteToInt(2);
            int _bpqn = ByteToInt(_headerLength - 4);
            Debug.Log("bpqn: " + _bpqn);
            if (!IsByteString("MTrk"))
                Debug.Log("Error");
            int _mainLength = ByteToInt(4);

            bool endFlag = false;
            int deltaTime = 0;

            while (!endFlag)
            {
                int deltaTimeTmp = 0;
                List<int> deltaTimeList = new List<int>();
                do
                {
                    deltaTimeTmp = ByteToInt(1);
                    deltaTimeList.Add(deltaTimeTmp);
                } while (deltaTimeTmp > 127);

                for (int i = 0; i < deltaTimeList.Count; i++)
                {
                    deltaTime += (int)Mathf.Pow(128, deltaTimeList.Count - 1 - i) * (deltaTimeList[i] > 127 ? deltaTimeList[i] - 128 : deltaTimeList[i]);
                }

                int type = ByteToInt(1);
                switch (type)
                {
                    case 144:
                        var tmp = new MidiNote(ByteToInt(1), deltaTime, bpm, _bpqn);
                        midiFileAsset.AddTrack(tmp);
                        ByteToInt(1);
                        break;
                    case 128:
                        ByteToInt(2);
                        break;
                    case 255:
                        switch (ByteToInt(1))
                        {
                            case 3:
                                int nameLength = ByteToInt(1);
                                midiFileAsset.SetTrackName(ByteToString(nameLength));
                                break;
                            case 47:
                                ByteToInt(1);
                                endFlag = true;
                                break;
                        }
                        break;
                }
            }
            return midiFileAsset;
        }
        private char ByteToChar()
        {
            byte[] reader = { _data[_index] };
            var text = System.Text.Encoding.ASCII.GetChars(reader);
            _index++;
            return text[0];
        }
        private string ByteToString(int length)
        {
            byte[] reader = new byte[length];
            for (int n = 0; n < length; n++)
                reader[n] = _data[_index + n];
            var text = System.Text.Encoding.ASCII.GetString(reader);
            _index += length;
            return text;
        }
        private bool IsByteChar(char letter)
        {
            return ByteToChar() == letter;
        }
        private bool IsByteString(string word)
        {
            bool _flag = true;
            for (int n = 0; n < word.Length; n++)
                if (IsByteChar(word[n]) == false)
                    _flag = false;
            return _flag;
        }
        private int ByteToInt(int cnt)
        {
            int output = 0;
            byte[] reader = new byte[cnt];
            for (int n = 0; n < cnt; n++) output += (int)_data[_index + cnt - 1 - n] * (int)Mathf.Pow(256, n);
            _index += cnt;
            return output;
        }
    }
}