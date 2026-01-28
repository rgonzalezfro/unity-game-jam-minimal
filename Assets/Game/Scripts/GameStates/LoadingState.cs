using UnityEngine;
using Core.StateMachine;

namespace Game.Scripts.GameStates
{
    public class LoadingState : BaseState
    {
        private readonly IGameStateController _controller;

        public LoadingState(IGameStateController controller)
        {
            _controller = controller;
        }

        public override void Enter()
        {
            Debug.Log("[State] Enter Loading");
            // Could show a loading screen here
        }

        public override void Exit()
        {
            Debug.Log("[State] Exit Loading");
            // Hide loading UI
        }

        public override void Tick()
        {
            // Loading logic is typically driven by the controller (coroutines) so nothing required here.
        }
    }
}
