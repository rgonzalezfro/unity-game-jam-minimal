using System;
using System.Collections.Generic;
using UnityEngine;
using Core.UI;
using Core.StateMachine;
using System.Threading.Tasks;
using VContainer;

namespace Game.Scripts.GameStates
{
    /// <summary>
    /// Central MonoBehaviour that owns the StateMachine and provides transition helpers.
    /// Attach this to a GameObject in your initial scene (e.g. GameManager).
    /// Receives dependencies (GameStateMachine, IUIManager) via the public Construct(...) method so the DI container
    /// can provide them. Decides the initial state based on the serialized StartState.
    /// </summary>
    public class GameStateController : IGameStateController
    {
        // Optional injected services (IUIManager is accepted in Construct but not used here)
        private readonly GameStateMachine _machine;
        private readonly Stack<IState> _stateStack;

        // Constructor: the IObjectResolver must be provided by the DI container. The controller will create
        // the GameStateMachine using that resolver.
        public GameStateController(IObjectResolver resolver)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));

            _stateStack = new Stack<IState>();
            _machine = new GameStateMachine(resolver);
        }
        

        // Helper to change root to a DI-resolved state type
        public void ChangeRootStateResolved<TState>() where TState : IState
        {
            _stateStack.Clear();
            _machine.ChangeState<TState>();
        }

        public void PushStateResolved<TState>() where TState : IState
        {
            if (_machine.CurrentState != null)
                _stateStack.Push(_machine.CurrentState);

            var subState = _machine.Resolve<TState>();
            _machine.ChangeState(subState);
        }

        public void PopState()
        {
            if (_stateStack.Count > 0)
            {
                var previous = _stateStack.Pop();
                _machine.ChangeState(previous);
            }
            else
            {
                // If no previous state, fallback to LevelStart (resolve via DI if possible)
                try
                {
                    var level = _machine.Resolve<LevelStartState>();
                    _machine.ChangeState(level);
                    return;
                }
                catch (System.Exception ex)
                {
                    Debug.LogWarning($"GameStateController: Failed resolving LevelStartState from DI: {ex.Message}");
                }
                var s = new LevelStartState(this);
                _machine.ChangeState(s);
            }
        }
    }
}
