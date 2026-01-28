using Core.UI;
using Game.Scripts.GameStates;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts.DI
{
    /// <summary>
    /// Installer para VContainer. Añadir este instalador a un LifetimeScope (component IInstaller) en la escena
    /// o crear un GameObject "Bootstrap" con LifetimeScope y registrar este instalador en su lista de Installers.
    /// </summary>
    public class GameLifetimeScope : LifetimeScope
    {
        [Header("Prefab References")]
        [Tooltip("Prefab of UIManager to instantiate and register in the DI container.")]
        [SerializeField]
        private UIManager _uiManagerPrefab;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<IGameStateController, GameStateController>(Lifetime.Singleton);
            
            RegisterUIManager(builder);
            
            // Register Game States
            builder.Register<LevelCompleteState>(Lifetime.Singleton);
            builder.Register<LevelFailedState>(Lifetime.Singleton);
            builder.Register<LevelStartState>(Lifetime.Singleton);
            builder.Register<LoadingState>(Lifetime.Singleton);
            builder.Register<MainMenuState>(Lifetime.Singleton);
            builder.Register<PauseState>(Lifetime.Singleton);

        }
        
        private void RegisterUIManager(IContainerBuilder builder)
        {
            if (_uiManagerPrefab != null)
            {
                builder.RegisterComponentInNewPrefab(_uiManagerPrefab, Lifetime.Singleton)
                    .AsImplementedInterfaces();
            }
        }
    }
}