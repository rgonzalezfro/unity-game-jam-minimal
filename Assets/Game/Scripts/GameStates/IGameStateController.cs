using Core.StateMachine;

namespace Game.Scripts.GameStates
{
    /// <summary>
    /// Minimal interface that the core state machine can depend on.
    /// Implement this in your concrete controller (in the higher-level assembly) or have your controller in core implement this.
    /// </summary>
    public interface IGameStateController
    {
        void ChangeRootStateResolved<TState>() where TState : IState;
        void PushStateResolved<TState>() where TState : IState;
        void PopState();
    }
}
