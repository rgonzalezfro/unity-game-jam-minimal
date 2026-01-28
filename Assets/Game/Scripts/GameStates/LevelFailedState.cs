using UnityEngine;
using Core.StateMachine;

namespace Game.Scripts.GameStates
{
    public class LevelFailedState : BaseState
    {
        private readonly IGameStateController _controller;

        public LevelFailedState(IGameStateController controller)
        {
            _controller = controller;
        }

        public override void Enter()
        {
            Debug.Log("[State] Enter LevelFailed");
            // Show fail UI
        }

        public override void Exit()
        {
            Debug.Log("[State] Exit LevelFailed");
            // Hide fail UI
        }

        public override void Tick()
        {
            // Example: press R to restart, M to go to menu
        }
    }
}
