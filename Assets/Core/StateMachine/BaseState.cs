namespace Core.StateMachine
{
    /// <summary>
    /// Base implementation for states. States should declare their own dependencies via constructor injection.
    /// BaseState no longer holds controller or machine context.
    /// </summary>
    public abstract class BaseState : IState
    {
        public virtual void Enter() { }
        public virtual void Exit() { }
        public virtual void Tick() { }
    }
}