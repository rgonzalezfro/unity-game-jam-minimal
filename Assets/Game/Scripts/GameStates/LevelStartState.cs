using UnityEngine;
using Core.StateMachine;

namespace Game.Scripts.GameStates
{
    public class LevelStartState : BaseState
    {
        private readonly IGameStateController _controller;

        public LevelStartState(IGameStateController controller)
        {
            _controller = controller;
        }

        public override void Enter()
        {
            Debug.Log("[State] Enter LevelStart");
            // Set up level (spawn, reset timers, enable player)
        }

        public override void Exit()
        {
            Debug.Log("[State] Exit LevelStart");
            // Tear down or pause level logic if needed
        }

        public override void Tick()
        {
            // Example debug: press F to simulate failure, G to complete
        }
    }
}
