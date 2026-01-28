using System;
using UnityEngine;

namespace Core.UI
{
    /// <summary>
    /// Interfaz que expone las operaciones públicas del UIManager para poder inyectarla.
    /// </summary>
    public interface IUIManager
    {
        void Show<T>() where T : MonoBehaviour, IView;

        void Hide<T>() where T : MonoBehaviour, IView;

        void Toggle<T>() where T : MonoBehaviour, IView;
        void ShowOnly<T>() where T : MonoBehaviour, IView;

        bool IsVisible<T>() where T : MonoBehaviour, IView;

        void ClearInstances();
    }
}
