using UnityEngine;
using UniRx;
using UniRx.Triggers;
using Project.Note.Interface;

namespace Project.Player
{
    /// <summary>
    /// 当たり判定のあったノーツをnoteBasesとnoteInteractivesにそれぞれ追加する
    /// </summary>
    public class PlayerCollisionManager : MonoBehaviour
    {
        private ReactiveCollection<INoteBase> _noteBases = new ReactiveCollection<INoteBase>();
        public IReadOnlyReactiveCollection<INoteBase> noteBases => _noteBases;

        private ReactiveCollection<INoteInteractive> _noteInteractives = new ReactiveCollection<INoteInteractive>();
        public IReadOnlyReactiveCollection<INoteInteractive> noteInteractives => _noteInteractives;

        public PlayerInteract playerInteract => GetComponent<PlayerInteract>();
        public PlayerAttacked playerAttacked => GetComponent<PlayerAttacked>();

        private void Start()
        {
            this.OnCollisionEnter2DAsObservable()
                .Where(collision => collision.gameObject.CompareTag("Note"))
                .Subscribe(collision =>
            {
                if (collision.gameObject.TryGetComponent<INoteInteractive>(out var noteInteractive)) _noteInteractives.Add(noteInteractive);
                else if (collision.gameObject.TryGetComponent<INoteBase>(out var noteBase)) _noteBases.Add(noteBase);
            });
            this.OnCollisionExit2DAsObservable()
                .Where(collision => collision.gameObject.CompareTag("Note"))
                .Subscribe(collision =>
                {
                    if (collision.gameObject.TryGetComponent<INoteInteractive>(out var noteInteractive)) _noteInteractives.Remove(noteInteractive);
                    else if (collision.gameObject.TryGetComponent<INoteBase>(out var noteBase)) _noteBases.Remove(noteBase);
                });
        }
    }
}

