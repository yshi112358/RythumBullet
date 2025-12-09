using UnityEngine;
using UnityEditor;
using Project.Midi;
using Project.Note.Interface;
using Project.Note;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Project.Editor
{
    /// <summary>
    /// MidiFileAssetを選択してGenerateNotesManagerボタンを押すとNotesManagerを作成し、その子オブジェクトに各ノーツのプレハブを配置する。
    /// Editorスクリプトなのでコンパイル時には含まれない。
    /// </summary>
    public class Midi2NotesGenerator : EditorWindow
    {
        [SerializeField] private MidiFileAsset _midiFileAsset;

        // プレハブ検索パス
        [SerializeField] private string prefabSearchPath = "Assets/Project/Prefab/Game/Note/Variant";
        private List<GameObject> foundPrefabs = new List<GameObject>();

        // PitchごとのPrefabインデックス
        [SerializeField] private List<IntPrefabPair> _pitchPrefabMap = new List<IntPrefabPair>();

        // 削除されたpitch（再度追加しない）
        [SerializeField] private List<int> _excludedPitches = new List<int>();

        // 頭合わせノーツ（pitch 0）を生成しない
        [SerializeField] private bool skipHeadNote = true;
        private bool _previousSkipHeadNote = true;

        [System.Serializable]
        private class IntPrefabPair
        {
            public int pitch;
            public int selectedPrefabIndex;

            public IntPrefabPair(int p, int index)
            {
                pitch = p;
                selectedPrefabIndex = index;
            }
        }

        [MenuItem("Tools/Midi2NotesGenerator")]
        public static void ShowWindow()
        {
            GetWindow<Midi2NotesGenerator>("Midi2NotesGenerator");
        }

        private void OnEnable()
        {
            // ウィンドウが開かれた時に自動で検索
            FindPrefabsInPath();

            // デフォルトで頭合わせノーツ（pitch 0）を除外
            if (skipHeadNote && !_excludedPitches.Contains(0))
            {
                _excludedPitches.Add(0);
            }
        }

        private void OnGUI()
        {
            // MidiFileAssetの選択
            _midiFileAsset = EditorGUILayout.ObjectField("Midi File Asset", _midiFileAsset, typeof(MidiFileAsset), false) as MidiFileAsset;

            if (_midiFileAsset == null)
            {
                EditorGUILayout.HelpBox("MidiFileAssetを選択してください", MessageType.Warning);
                return;
            }

            GUILayout.Space(10);

            // プレハブ検索パスの設定
            EditorGUILayout.LabelField("プレハブ検索パス", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            prefabSearchPath = EditorGUILayout.TextField(prefabSearchPath);
            if (GUILayout.Button("検索", GUILayout.Width(60)))
            {
                FindPrefabsInPath();
            }
            EditorGUILayout.EndHorizontal();

            GUILayout.Space(5);

            // 見つかったプレハブの表示
            if (foundPrefabs.Count > 0)
            {
                EditorGUILayout.LabelField($"見つかったPrefab: {foundPrefabs.Count}個");
            }
            else
            {
                EditorGUILayout.HelpBox("検索ボタンを押してプレハブを検索してください。", MessageType.Info);
            }

            GUILayout.Space(10);

            // PitchからPrefabのマッピング設定
            if (foundPrefabs.Count > 0)
            {
                EditorGUILayout.LabelField("Pitch to Prefab Mapping", EditorStyles.boldLabel);

                List<string> prefabNames = foundPrefabs.Select(p => p.name).ToList();

                // 現在マッピングされているpitchを取得
                var existingPitches = _pitchPrefabMap.Select(p => p.pitch).ToList();

                // MidiFileAssetからユニークなpitchを取得
                var uniquePitches = _midiFileAsset.tracks.Select(t => t.pitch).Distinct().OrderBy(p => p).ToList();

                // 既存のマッピングにないpitchを追加（除外リストにないもののみ）
                foreach (var pitch in uniquePitches)
                {
                    if (!existingPitches.Contains(pitch) && !_excludedPitches.Contains(pitch))
                    {
                        _pitchPrefabMap.Add(new IntPrefabPair(pitch, 0));
                    }
                }

                // マッピングの表示と編集
                List<int> indicesToRemove = new List<int>();
                List<int> pitchesToRemove = new List<int>();
                for (int i = 0; i < _pitchPrefabMap.Count; i++)
                {
                    // 選択されたインデックスが範囲外にならないように調整
                    if (_pitchPrefabMap[i].selectedPrefabIndex >= prefabNames.Count)
                    {
                        _pitchPrefabMap[i].selectedPrefabIndex = 0;
                    }

                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField($"Pitch {_pitchPrefabMap[i].pitch}", GUILayout.Width(100));
                    _pitchPrefabMap[i].selectedPrefabIndex = EditorGUILayout.Popup(_pitchPrefabMap[i].selectedPrefabIndex, prefabNames.ToArray());
                    if (GUILayout.Button("Remove", GUILayout.Width(60)))
                    {
                        indicesToRemove.Add(i);
                        pitchesToRemove.Add(_pitchPrefabMap[i].pitch);
                    }
                    EditorGUILayout.EndHorizontal();
                }

                // 削除を後で実行
                if (indicesToRemove.Count > 0)
                {
                    // 削除されたpitchを除外リストに追加
                    foreach (var pitch in pitchesToRemove)
                    {
                        if (!_excludedPitches.Contains(pitch))
                        {
                            _excludedPitches.Add(pitch);
                        }
                    }

                    // リストから削除
                    for (int i = indicesToRemove.Count - 1; i >= 0; i--)
                    {
                        _pitchPrefabMap.RemoveAt(indicesToRemove[i]);
                    }

                    // GUIの再描画を強制
                    Repaint();
                }
            }

            GUILayout.Space(10);

            // 頭合わせノーツを生成しないチェックボックス
            skipHeadNote = EditorGUILayout.Toggle("頭合わせノーツを生成しない", skipHeadNote);

            // チェックボックスの状態が変わった時の処理
            if (skipHeadNote != _previousSkipHeadNote)
            {
                SkipHeadNoteChanged();
                Repaint();
            }

            EditorGUILayout.HelpBox("チェックすると、pitch 0のノーツは生成されません。", MessageType.Info);

            GUILayout.Space(10);

            // Generateボタン
            if (GUILayout.Button("Generate NoteGroup"))
            {
                if (_midiFileAsset != null)
                {
                    GenerateNoteGroup(_midiFileAsset);
                }
            }
        }

        private void SkipHeadNoteChanged()
        {
            if (skipHeadNote)
            {
                // ONになった時：excludedPitchesに追加し、_pitchPrefabMapから削除
                if (!_excludedPitches.Contains(0))
                {
                    _excludedPitches.Add(0);
                }

                // _pitchPrefabMapからpitch 0を削除
                var pitch0Item = _pitchPrefabMap.FirstOrDefault(p => p.pitch == 0);
                if (pitch0Item != null)
                {
                    _pitchPrefabMap.Remove(pitch0Item);
                }

                Debug.Log("頭合わせノーツを除外しました");
            }
            else
            {
                // OFFになった時：excludedPitchesから削除
                _excludedPitches.Remove(0);

                Debug.Log("頭合わせノーツを再び有効にしました");
            }

            _previousSkipHeadNote = skipHeadNote;
        }

        private void FindPrefabsInPath()
        {
            foundPrefabs.Clear();

            if (!AssetDatabase.IsValidFolder(prefabSearchPath))
            {
                Debug.LogWarning($"パスが無効です: {prefabSearchPath}");
                return;
            }

            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { prefabSearchPath });

            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);

                if (prefab != null)
                {
                    foundPrefabs.Add(prefab);
                }
            }

            Debug.Log($"パス {prefabSearchPath} から {foundPrefabs.Count} 個のPrefabを見つけました。");
        }

        private void GenerateNoteGroup(MidiFileAsset midiFileAsset)
        {
            GameObject noteGroup = new GameObject("NoteGroup");

            // Prefabマッピングの検証（除外されたpitchはスキップ）
            var missingPitches = new List<int>();
            foreach (var track in midiFileAsset.tracks)
            {
                // 除外リストに含まれているpitchはスキップ
                if (_excludedPitches.Contains(track.pitch))
                {
                    continue;
                }

                var mapping = _pitchPrefabMap.FirstOrDefault(p => p.pitch == track.pitch);
                if (mapping == null || mapping.selectedPrefabIndex >= foundPrefabs.Count)
                {
                    if (!missingPitches.Contains(track.pitch))
                    {
                        missingPitches.Add(track.pitch);
                    }
                }
            }

            if (missingPitches.Count > 0)
            {
                string missingPitchStr = string.Join(", ", missingPitches);
                EditorUtility.DisplayDialog("エラー", $"以下のpitchに対応するPrefabが設定されていません:\nPitch: {missingPitchStr}", "OK");
                DestroyImmediate(noteGroup);
                return;
            }

            // 各MidiNoteに対してGameObjectを生成
            foreach (var midiNote in midiFileAsset.tracks)
            {
                // 頭合わせノーツ（pitch 0）をスキップする場合
                if (skipHeadNote && midiNote.pitch == 0)
                {
                    continue;
                }

                var mapping = _pitchPrefabMap.FirstOrDefault(p => p.pitch == midiNote.pitch);
                if (mapping != null && mapping.selectedPrefabIndex < foundPrefabs.Count)
                {
                    GameObject prefabToUse = foundPrefabs[mapping.selectedPrefabIndex];

                    // PrefabUtility.InstantiatePrefabを使ってプレハブ接続を保持したままインスタンス化
                    GameObject noteInstance = PrefabUtility.InstantiatePrefab(prefabToUse, noteGroup.transform) as GameObject;

                    // 名前を形式 "T(秒数)_プレハブ名" で設定（秒数は3桁.2桁）
                    string prefabName = prefabToUse.name;
                    noteInstance.name = $"T{midiNote.time:000.00}_{prefabName}";

                    // INoteBaseを実装しているコンポーネントを取得してtimeOnMusicを設定
                    INoteBase noteBase = noteInstance.GetComponent<INoteBase>();
                    if (noteBase != null)
                    {
                        SetTimeOnMusic(noteInstance, midiNote.time);
                    }
                }
            }

            // NoteActivationOnMusicコンポーネントを追加
            noteGroup.AddComponent<NoteActivationOnMusic>();

            Debug.Log($"NoteGroup生成完了: {midiFileAsset.tracks.Count}個のノーツを配置しました");
            Selection.activeGameObject = noteGroup;
        }

        /// <summary>
        /// GameObjectのtimeOnMusicフィールドを設定する（リフレクションを使用）
        /// </summary>
        private void SetTimeOnMusic(GameObject obj, float time)
        {
            var components = obj.GetComponents<MonoBehaviour>();
            foreach (var component in components)
            {
                if (component is INoteBase)
                {
                    // リフレクションでSerializeFieldフィールド "_timeOnMusic" を取得
                    var fieldInfo = component.GetType().GetField("_timeOnMusic", BindingFlags.NonPublic | BindingFlags.Instance);
                    if (fieldInfo != null)
                    {
                        fieldInfo.SetValue(component, time);
                    }
                }
            }
        }
    }
}
