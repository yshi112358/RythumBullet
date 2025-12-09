using UnityEngine;
using Project.Note.Interface;
using Project.Game;
using Project.Setting;
using UniRx;
using System.Collections.Generic;

namespace Project.Note
{
    /// <summary>
    /// 音楽の進行に合わせて子オブジェクトをアクティベートする
    /// </summary>
    public class NoteActivationOnMusic : MonoBehaviour
    {
        private List<INoteBase> _noteBases = new List<INoteBase>();
        private HashSet<int> _activatedIndices = new HashSet<int>();

        private void Start()
        {
            // 全ての子オブジェクトからINoteBaseを取得（非アクティブも含む）
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                INoteBase noteBase = child.GetComponent<INoteBase>();
                if (noteBase != null)
                {
                    _noteBases.Add(noteBase);

                    // それぞれのノーツのタイミングでアクティベート
                    // timeOffsetを適用: プラス値はノートを早く（音楽が遅れている）、マイナス値はノートを遅く（音楽が進んでいる）
                    float timeOffset = SettingManager.Instance != null
                        ? SettingManager.Instance.GetTimeOffset()
                        : 0f;
                    float activationTime = noteBase.timeOnMusic - noteBase.timeToJudge - timeOffset;
                    int index = _noteBases.Count - 1; // 現在のインデックスをキャプチャ

                    Project.Game.GameManager.Instance.elapsedTimeOnMusic
                        .Where(elapsedTime => elapsedTime >= activationTime && !_activatedIndices.Contains(index))
                        .Subscribe(_ => ActivateChild(child, index))
                        .AddTo(this);
                }
            }

            if (_noteBases.Count == 0)
            {
                Debug.LogError($"INoteBase not found in children of {gameObject.name}.");
                return;
            }
        }

        /// <summary>
        /// 指定された子オブジェクトをアクティベートする
        /// </summary>
        private void ActivateChild(Transform child, int index)
        {
            _activatedIndices.Add(index);
            child.gameObject.SetActive(true);
        }
    }
}
