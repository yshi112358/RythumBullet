using UnityEngine;
using System.Collections.Generic;

public class StageSelector : MonoBehaviour
{
    [Header("ステージUIを登録")]
    public List<RectTransform> stages;
    public int currentIndex = 0;

    [Header("スケール設定")]
    public float normalScale = 1f;       // 選択されていないときの倍率
    public float selectedScale = 1.3f;   // 選択されたときの倍率
    public float smooth = 5f;            // 1秒あたりの拡大縮小速度

    void Update()
    {
        // スケール制御（MoveTowardsで安全に拡大縮小）
        for (int i = 0; i < stages.Count; i++)
        {
            Vector3 targetScale = (i == currentIndex) ?
                Vector3.one * selectedScale :
                Vector3.one * normalScale;

            // MoveTowardsを使うと、目標値を超えないので極端に小さくなる問題が解消される
            stages[i].localScale = Vector3.MoveTowards(
                stages[i].localScale,
                targetScale,
                smooth * Time.deltaTime
            );
        }

        // --- キーボード操作 ---
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            currentIndex = Mathf.Max(0, currentIndex - 1);
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            currentIndex = Mathf.Min(stages.Count - 1, currentIndex + 1);
        }
    }

        public void SelectStage(int index)
    {
        if (index >= 0 && index < stages.Count)
        {
           currentIndex = index;
        }
    }

    

}