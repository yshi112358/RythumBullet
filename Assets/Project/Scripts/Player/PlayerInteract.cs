using UnityEngine;
using UniRx;
using UniRx.Triggers;
using Project.Note.Interface;
using Project.Input;
using Project.Score;

namespace Project.Player
{
    /// <summary>
    /// ImpactNoteなどの当たり判定の上でアクションをすることでスコアが増えるものなどの処理をする
    /// </summary>
    public class PlayerInteract : MonoBehaviour
    {
        private ReactiveProperty<bool> _isInteracting = new ReactiveProperty<bool>(false);
        public ReadOnlyReactiveProperty<bool> isInteracting => _isInteracting.ToReadOnlyReactiveProperty();

        private PlayerCollisionManager _playerCollisionManager => GetComponent<PlayerCollisionManager>();

        private void Start()
        {
            // InputManagerが初期化されるまで待つ
            StartCoroutine(InitializeInputSubscription());

            // noteInteractivesとの相互作用をSubscribe
            InitializeInteractiveNoteSubscription();
        }

        private void InitializeInteractiveNoteSubscription()
        {
            // 相互作用可能なノーツが追加されたら購読
            _playerCollisionManager.noteInteractives
                .ObserveAdd()
                .Subscribe(addEvent =>
                {
                    var noteInteractive = addEvent.Value;
                    // 入力でスコア増加
                    _isInteracting
                        .Where(interacting => interacting)
                        .Subscribe(_ =>
                        {
                            if (ScoreManager.Instance != null)
                            {
                                ScoreManager.Instance.scoreData.IncreaseScore(noteInteractive.scoreUpAmount);
                                ScoreManager.Instance.scoreData.IncreaseCombo();
                                Debug.Log($"Interact! Score +{noteInteractive.scoreUpAmount}, Combo increased");
                            }
                        })
                        .AddTo(this);
                })
                .AddTo(this);
        }

        private System.Collections.IEnumerator InitializeInputSubscription()
        {
            // 1フレーム待つことでInputManagerのStart()が実行されることを保証
            yield return null;

            // InputManager経由で入力イベントを購読
            if (InputManager.Instance != null && InputManager.Instance.CurrentProvider != null)
            {
                InputManager.Instance.CurrentProvider.IsInteracting
                    .Subscribe(isInteracting =>
                    {
                        _isInteracting.Value = isInteracting;
                        Debug.Log("isInteracting: " + isInteracting);
                    })
                    .AddTo(this);

                Debug.Log("Input subscription initialized successfully");
            }
            else
            {
                Debug.LogError("InputManager.Instance or CurrentProvider is null");
            }
        }
    }
}

