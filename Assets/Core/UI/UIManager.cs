using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Core.UI
{
    /// <summary>
    /// UI Manager genérico responsable de instanciar y controlar vistas basadas en componentes (MonoBehaviour).
    /// Asignar en el inspector los prefabs de las vistas (cada prefab debe contener el componente que representa la vista).
    /// Se pueden solicitar vistas por tipo (GetView&lt;T&gt; / Show&lt;T&gt; / Hide&lt;T&gt; / Toggle&lt;T&gt;), y el manager instanciará el prefab
    /// automáticamente si no existe una instancia en escena. Soporta fades cuando el root del prefab tiene CanvasGroup.
    /// </summary>
    public class UIManager : MonoBehaviour, IUIManager
    {
        [Header("Assign view prefabs (each prefab must contain the view component)")]
        [Tooltip(
            "Prefabs which contain the view component (e.g. MainMenuView : MonoBehaviour). The manager will detect the component types present in each prefab and register them.")]
        public GameObject[] viewPrefabs;

        [Tooltip(
            "Parent transform under which views will be instantiated. If null, instantiated objects won't be parented.")]
        public Transform uiRoot;

        [Tooltip("Fade duration used when a view root has a CanvasGroup component.")]
        public float fadeDuration = 0.2f;

        // Maps a view type -> prefab (first prefab that contains that component type)
        private readonly Dictionary<Type, GameObject> _prefabMap = new Dictionary<Type, GameObject>();

        // Maps a view type -> instantiated MonoBehaviour instance
        private readonly Dictionary<Type, MonoBehaviour> _instances = new Dictionary<Type, MonoBehaviour>();
        
        private IObjectResolver _objectResolver;
        
        [Inject]
        public void Construct(IObjectResolver objectResolver)
        {
            _objectResolver = objectResolver;
        }

        private void Awake()
        {
            BuildPrefabMap();
        }

        private void BuildPrefabMap()
        {
            _prefabMap.Clear();
            if (viewPrefabs == null) return;

            foreach (var prefab in viewPrefabs)
            {
                if (prefab == null) continue;

                var component = prefab.GetComponent<IView>();

                if (component == null) continue;
                var t = component.GetType();
                _prefabMap.TryAdd(t, prefab);
                Debug.Log($"Added view prefab mapping: {t} -> {prefab.name}");
            }
        }


        // --- Public generic API ---

        private T GetView<T>(bool instantiateIfMissing = true) where T : MonoBehaviour, IView
        {
            return (T)GetView(typeof(T), instantiateIfMissing);
        }

        private MonoBehaviour GetView(Type viewType, bool instantiateIfMissing = true)
        {
            if (viewType == null) throw new ArgumentNullException(nameof(viewType));
            if (!typeof(MonoBehaviour).IsAssignableFrom(viewType))
                throw new ArgumentException("viewType must derive from MonoBehaviour", nameof(viewType));
            if (!typeof(IView).IsAssignableFrom(viewType))
                throw new ArgumentException("viewType must implement IView", nameof(viewType));

            // If we already have an instance, return it
            if (_instances.TryGetValue(viewType, out var existing) && existing != null)
                return existing;

            if (!instantiateIfMissing)
                return null;

            // Try to find a prefab for this type
            if (!_prefabMap.TryGetValue(viewType, out var prefab) || prefab == null)
            {
                Debug.LogWarning(
                    $"UIManager: No prefab registered for view type {viewType}. Make sure a prefab containing that component is assigned in viewPrefabs.");
                return null;
            }

            // Instantiate and cache
            var go = _objectResolver.Instantiate(prefab, uiRoot != null ? uiRoot : null);
            var instance = (MonoBehaviour)go.GetComponentInChildren(viewType, true);
            if (instance == null)
            {
                Debug.LogWarning(
                    $"UIManager: Instantiated prefab for {viewType} but couldn't find the component of that type on the instantiated object.");
                return null;
            }

            _instances[viewType] = instance;
            return instance;
        }

        public void Show<T>() where T : MonoBehaviour, IView
        {
            var view = GetView<T>();
            if (view == null) return;
            StopAllCoroutines();
            StartCoroutine(DoShow(view.gameObject));
        }

        public void Hide<T>() where T : MonoBehaviour, IView
        {
            if (!_instances.TryGetValue(typeof(T), out var view) || view == null) return;
            StopAllCoroutines();
            StartCoroutine(DoHide(view.gameObject));
        }

        public void Toggle<T>() where T : MonoBehaviour, IView
        {
            if (_instances.TryGetValue(typeof(T), out var view) && view != null && view.gameObject.activeSelf)
                Hide<T>();
            else
                Show<T>();
        }

        public void ShowOnly<T>() where T : MonoBehaviour, IView
        {
            // Hide all other instantiated views, then show requested one
            var targetType = typeof(T);
            foreach (var kv in _instances)
            {
                if (kv.Key == targetType) continue;
                if (kv.Value == null) continue;
                SetActiveImmediate(kv.Value.gameObject, false);
            }

            Show<T>();
        }

        public bool IsVisible<T>() where T : MonoBehaviour, IView
        {
            return _instances.TryGetValue(typeof(T), out var view) && view != null && view.gameObject.activeSelf;
        }

        // --- Helpers for immediate set + fade coroutines ---

        private void SetActiveImmediate(GameObject go, bool active)
        {
            if (go == null) return;
            var cg = go.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = active ? 1f : 0f;
                cg.interactable = active;
                cg.blocksRaycasts = active;
                go.SetActive(active);
            }
            else
            {
                go.SetActive(active);
            }
        }

        private IEnumerator DoShow(GameObject go)
        {
            if (go == null) yield break;

            var cg = go.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                go.SetActive(true);
                cg.interactable = true;
                cg.blocksRaycasts = true;
                float t = 0f;
                while (t < fadeDuration)
                {
                    t += Time.unscaledDeltaTime;
                    cg.alpha = Mathf.Clamp01(t / Mathf.Max(0.0001f, fadeDuration));
                    yield return null;
                }

                cg.alpha = 1f;
            }
            else
            {
                go.SetActive(true);
            }
        }

        private IEnumerator DoHide(GameObject go)
        {
            if (go == null) yield break;

            var cg = go.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.interactable = false;
                cg.blocksRaycasts = false;
                float start = cg.alpha;
                float t = 0f;
                while (t < fadeDuration)
                {
                    t += Time.unscaledDeltaTime;
                    cg.alpha = Mathf.Clamp01(Mathf.Lerp(start, 0f, t / Mathf.Max(0.0001f, fadeDuration)));
                    yield return null;
                }

                cg.alpha = 0f;
                go.SetActive(false);
            }
            else
            {
                go.SetActive(false);
            }
        }

        // Optional: allow clearing cached instances (useful for scene unload/cleanup)
        public void ClearInstances()
        {
            _instances.Clear();
        }
    }
}