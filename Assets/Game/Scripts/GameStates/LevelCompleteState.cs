using UnityEngine;
using Core.StateMachine;

namespace Game.Scripts.GameStates
{
    public class LevelCompleteState : BaseState
    {
        private readonly IGameStateController _controller;

        public LevelCompleteState(IGameStateController controller)
        {
            _controller = controller;
        }

        public override void Enter()
        {
            Debug.Log("[State] Enter LevelComplete");
            // Show complete UI
        }

        public override void Exit()
        {
            Debug.Log("[State] Exit LevelComplete");
            // Hide complete UI
        }

        public override void Tick()
        {
            // Example: press N to go next level or M to menu
        }
    }
}
