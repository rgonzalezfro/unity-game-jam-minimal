using UnityEngine;
using Core.StateMachine;
using Core.UI;
using Game.Scripts.UI;

namespace Game.Scripts.GameStates
{
    public class MainMenuState : BaseState
    {
        private readonly IUIManager _uiManager;

        public MainMenuState(IUIManager uiManager)
        {
            _uiManager = uiManager;
        }

        public override void Enter()
        {
            Debug.Log("[State] Enter MainMenu");
            // TODO: enable main menu UI
            _uiManager.Show<MainMenuView>();
        }

        public override void Exit()
        {
            Debug.Log("[State] Exit MainMenu");
            // TODO: disable main menu UI
        }

        public override void Tick()
        {
            // Example: start game on Space (for quick manual testing)
        }
    }
}
