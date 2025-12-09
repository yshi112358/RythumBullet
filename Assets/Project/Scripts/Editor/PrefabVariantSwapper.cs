using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Project.Note.Interface;

/// <summary>
/// プレハブバリアントの差し替え機能を提供するクラス
/// </summary>
public static class PrefabVariantSwapper
{
    /// <summary>
    /// 指定パス内のプレハブを検索してリストを返す
    /// </summary>
    public static List<GameObject> FindPrefabsInPath(string searchPath)
    {
        List<GameObject> foundPrefabs = new List<GameObject>();

        if (!AssetDatabase.IsValidFolder(searchPath))
        {
            Debug.LogWarning($"パスが無効です: {searchPath}");
            return foundPrefabs;
        }

        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { searchPath });

        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);

            if (prefab != null)
            {
                foundPrefabs.Add(prefab);
            }
        }

        Debug.Log($"パス {searchPath} から {foundPrefabs.Count} 個のPrefabを見つけました。");

        return foundPrefabs;
    }

    /// <summary>
    /// 指定したGameObjectのプレハブバリアントを差し替える
    /// </summary>
    public static void SwapVariant(GameObject targetObject, GameObject newVariantAsset)
    {
        if (targetObject == null || newVariantAsset == null)
        {
            Debug.LogError("無効なオブジェクトが渡されました。");
            return;
        }

        Undo.RecordObject(targetObject, "Change Prefab Variant");

        try
        {
            string targetName = targetObject.name;
            Transform parent = targetObject.transform.parent;
            int siblingIndex = targetObject.transform.GetSiblingIndex();
            Vector3 localPosition = targetObject.transform.localPosition;
            Quaternion localRotation = targetObject.transform.localRotation;
            Vector3 localScale = targetObject.transform.localScale;

            // 元のインスタンスからtimeOnMusicを取得
            float timeOnMusic = 0f;
            INoteBase oldNoteBase = targetObject.GetComponent<INoteBase>();
            if (oldNoteBase != null)
            {
                timeOnMusic = oldNoteBase.timeOnMusic;
            }

            GameObject newInstance = PrefabUtility.InstantiatePrefab(newVariantAsset, parent) as GameObject;

            if (newInstance != null)
            {
                Undo.RegisterCreatedObjectUndo(newInstance, "Change Prefab Variant");
                Undo.DestroyObjectImmediate(targetObject);

                newInstance.transform.SetSiblingIndex(siblingIndex);
                newInstance.transform.localPosition = localPosition;
                newInstance.transform.localRotation = localRotation;
                newInstance.transform.localScale = localScale;

                // 名前をT時間_新しいPrefab名の形式に設定
                string timePart = targetName.Substring(0, 8); // "T000.00_"まで
                string newName = timePart + newVariantAsset.name;
                newInstance.name = newName;

                // 新しいインスタンスにtimeOnMusicを設定
                if (oldNoteBase != null)
                {
                    SetTimeOnMusic(newInstance, timeOnMusic);
                }

                Debug.Log($"差し替え完了: {targetName} は {newVariantAsset.name} のインスタンスになりました。", newInstance);

                Selection.activeGameObject = newInstance;
            }

            GUI.FocusControl(null);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Prefabの差し替えに失敗しました: {e.Message}");
        }
    }

    /// <summary>
    /// GameObjectのtimeOnMusicフィールドを設定する（リフレクションを使用）
    /// </summary>
    private static void SetTimeOnMusic(GameObject obj, float time)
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
