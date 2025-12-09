using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Project.Note.Interface;

// NoteRootコンポーネントのインスペクターをカスタムする
[CustomEditor(typeof(NoteRoot))]
public class NoteRootEditor : Editor
{
    private GameObject newVariantAsset;

    // プレハブ検索パス
    [SerializeField] private string prefabSearchPath = "Assets/Project/Prefab/Game/Note/Variant";
    private List<GameObject> foundPrefabs = new List<GameObject>();
    private int selectedPrefabIndex = 0;

    private void OnEnable()
    {
        // インスペクターが開かれた時に自動で検索
        RefreshPrefabList();
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        NoteRoot script = (NoteRoot)target;
        GameObject targetObject = script.gameObject;

        // セクション分けのための区切り線
        EditorGUILayout.Space(10);
        DrawSectionDivider("Prefab Variant 差し替え (PrefabVariantSwapper機能)");

        if (PrefabUtility.GetPrefabInstanceStatus(targetObject) != PrefabInstanceStatus.NotAPrefab)
        {
            EditorGUILayout.HelpBox("指定したパス内のPrefabから選択します。", MessageType.Info);

            // プレハブ検索パスの設定
            EditorGUILayout.LabelField("プレハブ検索パス", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            prefabSearchPath = EditorGUILayout.TextField(prefabSearchPath);
            if (GUILayout.Button("検索", GUILayout.Width(60)))
            {
                RefreshPrefabList();
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(5);

            // 見つかったプレハブの表示
            if (foundPrefabs.Count > 0)
            {
                EditorGUILayout.LabelField($"見つかったPrefab: {foundPrefabs.Count}個");
            }
            else
            {
                EditorGUILayout.HelpBox("検索ボタンを押してプレハブを検索してください。", MessageType.Info);
            }

            EditorGUILayout.Space(10);

            // プルダウンで選択
            if (foundPrefabs.Count > 0)
            {
                List<string> prefabNames = foundPrefabs.Select(p => p.name).ToList();

                if (selectedPrefabIndex >= prefabNames.Count)
                {
                    selectedPrefabIndex = 0;
                }

                selectedPrefabIndex = EditorGUILayout.Popup("選択したPrefab", selectedPrefabIndex, prefabNames.ToArray());
                newVariantAsset = foundPrefabs[selectedPrefabIndex];
            }

            // バリデーション
            bool isValid = newVariantAsset != null &&
                           PrefabUtility.GetPrefabAssetType(newVariantAsset) != PrefabAssetType.NotAPrefab;

            if (newVariantAsset != null && !isValid)
            {
                EditorGUILayout.HelpBox("プロジェクト内のPrefabアセットを指定してください。", MessageType.Error);
            }

            EditorGUILayout.Space(10);

            // 実行ボタン
            EditorGUI.BeginDisabledGroup(!isValid);
            if (GUILayout.Button("このインスタンスのVariantを差し替え", GUILayout.Height(30)))
            {
                PrefabVariantSwapper.SwapVariant(targetObject, newVariantAsset);
                newVariantAsset = null;
            }
            EditorGUI.EndDisabledGroup();
        }
        else
        {
            EditorGUILayout.HelpBox("このオブジェクトはプレハブインスタンスではありません。", MessageType.Info);
        }

        EditorGUILayout.Space(20);
        DrawSectionDivider("位置設定 (NotePositionSetter機能)");

        // 5x5グリッドボタン
        EditorGUILayout.HelpBox("5x5マスのボタンをクリックして位置を設定します。\nX軸: -5.0 ~ 5.0\nY軸: 3.5 ~ -3.5（上から下へ）\nZ軸: 0固定\n※親オブジェクトに対する相対位置", MessageType.Info);
        EditorGUILayout.Space(5);

        Draw5x5Grid(targetObject);
    }

    /// <summary>
    /// プレハブリストを更新する
    /// </summary>
    private void RefreshPrefabList()
    {
        foundPrefabs = PrefabVariantSwapper.FindPrefabsInPath(prefabSearchPath);
    }

    /// <summary>
    /// セクション区切り線を描画
    /// </summary>
    private void DrawSectionDivider(string title)
    {
        EditorGUILayout.Space(5);
        Rect rect = EditorGUILayout.GetControlRect(false, 2);
        EditorGUI.DrawRect(rect, Color.gray);
        EditorGUILayout.Space(5);
        EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
        EditorGUILayout.Space(5);
    }

    /// <summary>
    /// 5x5グリッドボタンを描画
    /// </summary>
    private void Draw5x5Grid(GameObject targetObject)
    {
        const int columns = 5;
        const int rows = 5;
        float buttonSize = 30f;

        // 列ヘッダー（X座標）
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("", GUILayout.Width(50)); // 空白
        for (int col = 0; col < columns; col++)
        {
            EditorGUILayout.LabelField($"X{col}", EditorStyles.miniLabel, GUILayout.Width(buttonSize));
        }
        EditorGUILayout.EndHorizontal();

        // グリッドボタン
        for (int row = 0; row < rows; row++)
        {
            EditorGUILayout.BeginHorizontal();
            // 行ヘッダー（Y座標）
            EditorGUILayout.LabelField($"Y{row}", EditorStyles.miniLabel, GUILayout.Width(50));

            // 各ボタン
            for (int col = 0; col < columns; col++)
            {
                // 現在の相対位置を取得
                Vector3 currentPos = targetObject.transform.localPosition;
                float expectedX = NotePositionSetter.GetXPosition(col);
                float expectedY = NotePositionSetter.GetYPosition(row);

                // 現在の位置かどうかを判定（微小誤差を考慮）
                bool isCurrentPosition = Mathf.Approximately(currentPos.x, expectedX) &&
                                       Mathf.Approximately(currentPos.y, expectedY);

                // ボタンの色を設定
                Color originalColor = GUI.color;
                if (isCurrentPosition)
                {
                    GUI.color = Color.green;
                }

                string buttonLabel = isCurrentPosition ? "●" : "";
                if (GUILayout.Button(buttonLabel, GUILayout.Width(buttonSize), GUILayout.Height(buttonSize)))
                {
                    NotePositionSetter.SetPosition(targetObject, col, row);
                }

                GUI.color = originalColor;
            }
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.Space(5);
        EditorGUILayout.HelpBox("●印が現在の位置を示します。", MessageType.None);
    }
}
