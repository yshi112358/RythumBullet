using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class StageImageChanger : MonoBehaviour
{
    [Header("ステージ画像を登録 (3つ)")]
    public List<Sprite> stageSprites;   // ステージ0,1,2に対応する画像
    public Image stageImage;            // 表示用のImageコンポーネント

    [Header("StageSelectorを参照")]
    public StageSelector stageSelector;

    void Update()
    {
        if (stageSelector == null || stageImage == null) return;

        int index = stageSelector.currentIndex;

        // currentIndexが0,1,2に収まることを確認
        if (index >= 0 && index < stageSprites.Count)
        {
            stageImage.sprite = stageSprites[index];
        }
    }
}
