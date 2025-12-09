using UnityEngine;
using UnityEngine.Rendering.Universal; // URPのアセットにアクセスするため
using UnityEngine.SceneManagement;      // シーン管理のため

public class SceneCameraStack
{
    // 指定されたシーン名とカメラタグで一致するCameraを返す関数（静的版）
    public static Camera FindCameraInSceneByTag(string sceneName, string cameraTag)
    {
        Scene scene = SceneManager.GetSceneByName(sceneName);
        if (!scene.IsValid() || !scene.isLoaded)
        {
            return null;
        }

        GameObject[] rootObjects = scene.GetRootGameObjects();
        foreach (GameObject root in rootObjects)
        {
            Camera[] camerasInScene = root.GetComponentsInChildren<Camera>(true);
            foreach (Camera cam in camerasInScene)
            {
                if (cam.CompareTag(cameraTag))
                {
                    return cam;
                }
            }
        }

        return null;
    }

    // Scene1のBaseカメラにScene2のOverlayカメラをスタックする
    public static bool SetCameraStack(string baseSceneName, string overlaySceneName)
    {
        const string defaultBaseTag = "MainCamera";
        const string defaultOverlayTag = "OverlayCamera";

        var baseCamera = FindCameraInSceneByTag(baseSceneName, defaultBaseTag);
        var overlayCamera = FindCameraInSceneByTag(overlaySceneName, defaultOverlayTag);

        if (baseCamera == null || overlayCamera == null)
        {
            Debug.LogWarning($"SetCameraStack: {baseSceneName} -> {overlaySceneName} not found");
            return false;
        }

        var baseData = baseCamera.GetUniversalAdditionalCameraData();
        if (baseData == null || baseData.renderType != CameraRenderType.Base)
        {
            Debug.LogWarning($"SetCameraStack: {baseSceneName} -> {overlaySceneName} baseCamera is not Base");
            return false;
        }

        var overlayData = overlayCamera.GetUniversalAdditionalCameraData();
        if (overlayData == null || overlayData.renderType != CameraRenderType.Overlay)
        {
            Debug.LogWarning($"SetCameraStack: {baseSceneName} -> {overlaySceneName} overlayCamera is not Overlay");
            return false;
        }

        if (!baseData.cameraStack.Contains(overlayCamera))
        {
            baseData.cameraStack.Add(overlayCamera);
        }

        return true;
    }
}