using UnityEngine;
using UniRx;

namespace Project.Input
{
    public interface IInputEventProvider
    {
        ReadOnlyReactiveProperty<Vector2> DeltaMove { get; }
        ReadOnlyReactiveProperty<bool> IsInteracting { get; }
        ReadOnlyReactiveProperty<bool> IsShootPressed { get; }
        ReadOnlyReactiveProperty<bool> IsBlinkPressed { get; }

        void UpdateInput();
    }
}

