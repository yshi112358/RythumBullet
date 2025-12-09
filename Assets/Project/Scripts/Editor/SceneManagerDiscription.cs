using UnityEngine;
using UnityEditor;
using Project.Scene;

namespace Project.Scene.Editor
{
    [CustomEditor(typeof(SceneManager))]
    public class SceneManagerDescriptionEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            // タイトルと説明
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("シーン管理システム", EditorStyles.boldLabel);
            EditorGUILayout.Space(5);

            EditorGUILayout.HelpBox(
                "このコンポーネントは非同期シーン読み込みを管理します。\n" +
                "シーンの読み込み順序：\n" +
                "1. LoadingシーンをAdditiveでロード\n" +
                "2. 3秒間待機\n" +
                "3. 目的のシーンをAdditiveでロード\n" +
                "4. 前のシーンをアンロード\n" +
                "5. isLoadedをtrueに設定",
                MessageType.Info
            );

            EditorGUILayout.Space(10);

            // デフォルトのインスペクターを表示
            DrawDefaultInspector();

            EditorGUILayout.Space(10);

            // 使用方法セクション
            EditorGUILayout.LabelField("使用方法", EditorStyles.boldLabel);
            EditorGUILayout.Space(5);

            EditorGUILayout.HelpBox(
                "【基本的な使い方】\n" +
                "SceneManager.Instance.LoadScene(\"シーン名\");\n\n" +
                "【進行状況の監視】\n" +
                "SceneManager.Instance.LoadScene(\n" +
                "    \"シーン名\",\n" +
                "    progress => Debug.Log($\"読み込み中: {progress * 100}%\"),\n" +
                "    () => Debug.Log(\"読み込み完了\")\n" +
                ");\n\n" +
                "【ロード状態の監視】\n" +
                "SceneManager.Instance.isLoaded.Subscribe(loaded => \n" +
                "    Debug.Log(loaded ? \"ロード完了\" : \"ロード中\")\n" +
                ");\n\n" +
                "【Loadingシーンのアンロード】\n" +
                "SceneManager.Instance.UnloadLoadingScene();",
                MessageType.None
            );

            EditorGUILayout.Space(5);

            // 注意事項
            EditorGUILayout.LabelField("注意事項", EditorStyles.boldLabel);
            EditorGUILayout.Space(5);

            EditorGUILayout.HelpBox(
                "• Loadingシーンは必ずAdditiveで読み込むようにBuild Settingsに追加してください\n" +
                "• Loadingシーン内のSceneAnimationコンポーネントが自動でNextパラメータを発火します\n" +
                "• LoadingシーンのアンロードはSceneAnimationのDestroyAnimation()で行うことを推奨します",
                MessageType.Warning
            );
        }
    }
}

