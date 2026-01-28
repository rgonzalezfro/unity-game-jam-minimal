using UnityEngine;
using Game.Scripts.GameStates;
using VContainer;

namespace Game.Scripts.Managers
{
    public class GameManager : MonoBehaviour
    {
        // Injected by DI (VContainer) via the Construct method
        private IGameStateController _gameStateController;

        // This method follows the project's DI convention: the container will call Construct(...) to provide dependencies
        [Inject]
        public void Construct(IGameStateController gameStateController)
        {
            _gameStateController = gameStateController;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (_gameStateController != null)
            {
                // Change root to the MainMenu state resolved by DI
                _gameStateController.ChangeRootStateResolved<MainMenuState>();
            }
            else
            {
                Debug.LogWarning("GameManager: IGameStateController not injected. Main menu state not started.");
            }
        }
    }
}
