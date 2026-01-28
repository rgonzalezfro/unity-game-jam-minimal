using UnityEngine;
using Core.StateMachine;

namespace Game.Scripts.GameStates
{
    public class PauseState : BaseState
    {
        private readonly IGameStateController _controller;

        public PauseState(IGameStateController controller)
        {
            _controller = controller;
        }

        public override void Enter()
        {
            Debug.Log("[State] Enter Pause");
            Time.timeScale = 0f;
            // Show pause UI
        }

        public override void Exit()
        {
            Debug.Log("[State] Exit Pause");
            Time.timeScale = 1f;
            // Hide pause UI
        }

        public override void Tick()
        {
            // Resume with Escape or continue button
        }
    }
}
