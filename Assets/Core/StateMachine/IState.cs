namespace Core.StateMachine
{
    /// <summary>
    /// Minimal state contract for game states.
    /// </summary>
    public interface IState
    {
        /// Called when the state becomes active.
        void Enter();

        /// Called when the state is exited.
        void Exit();

        /// Called each frame while the state is active.
        void Tick();
    }
}
