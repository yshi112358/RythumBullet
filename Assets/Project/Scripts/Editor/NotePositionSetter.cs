using UnityEditor;
using UnityEngine;

/// <summary>
/// ノーツの位置を設定する機能を提供するクラス
/// </summary>
public static class NotePositionSetter
{
    private const float gridWidth = 10f; // X軸: -5.0 ~ 5.0
    private const float gridHeight = 7f;  // Y軸: -3.5 ~ 3.5
    private const int gridColumns = 5;
    private const int gridRows = 5;

    /// <summary>
    /// グリッドの列インデックスからX座標を計算する
    /// </summary>
    public static float GetXPosition(int column)
    {
        float cellWidth = (float)gridWidth / gridColumns;
        float startX = -5.0f;
        float result = startX + (column * cellWidth) + (cellWidth / 2f);
        return Mathf.Round(result * 100f) / 100f; // 小数点2桁まで丸める
    }

    /// <summary>
    /// グリッドの行インデックスからY座標を計算する（Y軸は逆順：row=0が上、row=4が下）
    /// </summary>
    public static float GetYPosition(int row)
    {
        float cellHeight = (float)gridHeight / gridRows;
        float startY = 3.5f; // Y軸を逆転させるため上から開始
        float result = startY - (row * cellHeight) - (cellHeight / 2f); // 逆順にするため引き算
        return Mathf.Round(result * 100f) / 100f; // 小数点2桁まで丸める
    }

    /// <summary>
    /// 指定したGameObjectの位置を設定する
    /// </summary>
    public static void SetPosition(GameObject targetObject, int column, int row)
    {
        if (targetObject == null)
        {
            Debug.LogError("無効なオブジェクトが渡されました。");
            return;
        }

        if (column < 0 || column >= gridColumns || row < 0 || row >= gridRows)
        {
            Debug.LogError($"グリッド範囲外: column={column}, row={row}");
            return;
        }

        Undo.RecordObject(targetObject.transform, "Set Note Position");

        try
        {
            float x = GetXPosition(column);
            float y = GetYPosition(row);
            float z = 0f; // Z軸は常に0

            // 親オブジェクトに対する相対位置を設定
            targetObject.transform.localPosition = new Vector3(x, y, z);

            Debug.Log($"位置を設定しました: ({column}, {row}) -> X: {x:F2}, Y: {y:F2}, Z: {z:F2}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"位置設定に失敗しました: {e.Message}");
        }
    }
}
