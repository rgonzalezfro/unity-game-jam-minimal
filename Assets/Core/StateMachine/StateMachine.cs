using System;
using VContainer;
using VContainer.Unity;

namespace Core.StateMachine
{
    /// <summary>
    /// Simple non-MonoBehaviour state machine. A MonoBehaviour (controller) should call Update() each frame.
    /// Now supports resolving states from a DI container via an injected IObjectResolver.
    /// </summary>
    public class GameStateMachine
    {
        private IState _currentState;
        private readonly IObjectResolver _resolver;

        public IState CurrentState => _currentState;

        public GameStateMachine(IObjectResolver resolver)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        }

        public void ChangeState(IState newState)
        {
            if (_currentState == newState) return;

            _currentState?.Exit();
            _currentState = newState;
            _currentState?.Enter();
        }

        // Resolve and initialize a state of type TState from the DI container
        public void Initialize<TState>() where TState : IState
        {
            var state = _resolver.Resolve<TState>();
            ChangeState(state);
        }

        // Resolve and change to a state of type TState from the DI container
        public void ChangeState<TState>() where TState : IState
        {
            var state = _resolver.Resolve<TState>();
            ChangeState(state);
        }

        // Resolve and change to a state by Type using the resolver
        public void ChangeState(Type stateType)
        {
            if (!typeof(IState).IsAssignableFrom(stateType))
                throw new ArgumentException("stateType must implement IState", nameof(stateType));

            var state = (IState)_resolver.Resolve(stateType);
            ChangeState(state);
        }

        // Expose resolver helpers for callers who need a concrete instance (e.g. PushState)
        public TState Resolve<TState>() where TState : IState
        {
            return _resolver.Resolve<TState>();
        }

        public IState Resolve(Type stateType)
        {
            if (!typeof(IState).IsAssignableFrom(stateType))
                throw new ArgumentException("stateType must implement IState", nameof(stateType));

            return (IState)_resolver.Resolve(stateType);
        }

        public void Update()
        {
            _currentState?.Tick();
        }
    }
}
