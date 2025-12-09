using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public StageSelector stageSelector;  // InspectorでStageSelectorを指定

    void Update()
    {
        // Enterキーが押されたらStartボタンと同じ処理を呼ぶ
        if (Input.GetKeyDown(KeyCode.Return))
        {
            LoadSelectedStage();
        }
    }

    public void LoadSelectedStage()
    {
        int selectedStage = stageSelector.currentIndex;
        Debug.Log("選択されたステージ番号: " + selectedStage);

        // currentIndexに応じてシーン遷移
        if (selectedStage == 0)
        {
            SceneManager.LoadScene("main stage");
        }
        else if (selectedStage == 1)
        {
            SceneManager.LoadScene("StageSelect");
        }
        else if (selectedStage == 2)
        {
            SceneManager.LoadScene("Title");
        }
    }
}