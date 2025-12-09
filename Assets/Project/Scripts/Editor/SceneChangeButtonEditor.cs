using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using Project.Scene.UI;

/// <summary>
/// SceneChangeButton のインスペクター拡張
/// Build Settings に登録されているシーンの中からプルダウンで選択できるようにする
/// </summary>
[CustomEditor(typeof(SceneChangeButton))]
public class SceneChangeButtonEditor : Editor
{
    private SerializedProperty _sceneNameProp;
    private SerializedProperty _useCustomSceneManagerProp;

    private void OnEnable()
    {
        _sceneNameProp = serializedObject.FindProperty("_sceneName");
        _useCustomSceneManagerProp = serializedObject.FindProperty("_useCustomSceneManager");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // 使い方と注意点（ヘルプ）
        EditorGUILayout.HelpBox(
            "使い方:\n" +
            "1) 対象のボタンに SceneChangeButton をアタッチ\n" +
            "2) 下の 'Scene Name' で Build Settings に登録済みのシーン名を選択\n" +
            "3) 'Use Custom Scene Manager' をオンにするとカスタムの非同期ロード(Loading演出)で遷移します\n\n" +
            "注意:\n" +
            "• シーン名を変更/削除/追加した場合は、'Scene Name' を再設定してください（Build Settings に依存）\n" +
            "• Build Settings に含まれないシーンはプルダウンに表示されません\n" +
            "• 複数のボタンで同じシーンを指定している場合、シーン名変更時は全て再設定が必要です",
            MessageType.Info);

        // 見出し
        EditorGUILayout.LabelField("Scene Settings", EditorStyles.boldLabel);

        // Build Settings のシーン名を収集
        var scenes = EditorBuildSettings.scenes;
        var options = new System.Collections.Generic.List<string>();
        if (scenes != null)
        {
            foreach (var s in scenes)
            {
                if (s.enabled && !string.IsNullOrEmpty(s.path))
                {
                    var name = System.IO.Path.GetFileNameWithoutExtension(s.path);
                    options.Add(name);
                }
            }
        }

        if (options.Count == 0)
        {
            // シーンがない場合は通常の文字列フィールド
            EditorGUILayout.PropertyField(_sceneNameProp, new GUIContent("Scene Name"));
        }
        else
        {
            int currentIndex = Mathf.Max(0, options.IndexOf(_sceneNameProp.stringValue));
            int newIndex = EditorGUILayout.Popup("Scene Name", currentIndex, options.ToArray());
            _sceneNameProp.stringValue = options[Mathf.Clamp(newIndex, 0, options.Count - 1)];
        }

        EditorGUILayout.Space(4);
        // EditorGUILayout.LabelField("Options", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(_useCustomSceneManagerProp, new GUIContent("Use Custom Scene Manager"));

        // 残りのプロパティ（必要なら）
        // DrawDefaultInspector は重複するので使わず、必要最小限のみ描画

        serializedObject.ApplyModifiedProperties();
    }
}
#endif


