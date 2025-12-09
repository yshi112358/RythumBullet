using UnityEngine;
using UniRx;

namespace Project.Scene
{
    [RequireComponent(typeof(Animator))]
    public class SceneAnimation : MonoBehaviour
    {
        [SerializeField] private string nextBoolParameterName = "Next";
        private Animator _animator;
        private readonly CompositeDisposable _disposables = new CompositeDisposable();

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private void Start()
        {
            // isLoaded が true になったら Animator の Next を発火
            if (SceneManager.Instance != null)
            {
                SceneManager.Instance.isLoaded
                    .DistinctUntilChanged()
                    .Where(loaded => loaded)
                    .Subscribe(_ => _animator.SetBool(nextBoolParameterName, true))
                    .AddTo(_disposables);
            }
        }

        public void DestroyAnimation()
        {
            SceneManager.Instance.UnloadLoadingScene();
        }

        private void OnDestroy()
        {
            _disposables.Dispose();
        }
    }
}


