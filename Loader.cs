using System;
using System.Threading;
using UnityEngine;
using System.IO;

namespace Trinity
{
    /// <summary>
    /// Entry point for Unity Doorstop/mono injection
    /// Minimal, no threads, just attach TrinityMenu once Unity is ready.
    /// </summary>
    public static class Loader
    {
        private static GameObject _menuObject;
        private static bool _isLoaded = false;

        /// <summary>
        /// Initialize the menu - must be called from Unity's main thread
        /// </summary>
        public static void Init()
        {
            if (_isLoaded) return;

            try
            {
                TryWriteMarker();
                _menuObject = new GameObject("TrinityMenu");
                _menuObject.AddComponent<TrinityMenu>();
                UnityEngine.Object.DontDestroyOnLoad(_menuObject);
                _isLoaded = true;
                
                Debug.Log("[Trinity] ========================================");
                Debug.Log("[Trinity] Trinity Menu v1.0 Loaded Successfully!");
                Debug.Log("[Trinity] Press INSERT or F1 to open the menu");
                Debug.Log("[Trinity] ========================================");
            }
            catch (Exception ex)
            {
                Debug.LogError("[Trinity] Failed to initialize: " + ex.Message);
                Debug.LogError("[Trinity] Stack trace: " + ex.StackTrace);
            }
        }

        private static void TryWriteMarker()
        {
            try
            {
                string dataPath = Application.dataPath; // .../Infinite Lives_Data
                string root = Directory.GetParent(dataPath).FullName;
                string marker = Path.Combine(root, "Trinity_loaded.txt");
                File.WriteAllText(marker, DateTime.Now.ToString("u") + " - TrinityMenu loaded");
            }
            catch { /* ignore */ }
        }

        /// <summary>
        /// Unload the menu
        /// </summary>
        public static void Unload()
        {
            if (!_isLoaded) return;

            try
            {
                if (_menuObject != null)
                {
                    UnityEngine.Object.Destroy(_menuObject);
                    _menuObject = null;
                }
                _isLoaded = false;
                Debug.Log("[Trinity] Menu unloaded.");
            }
            catch (Exception ex)
            {
                Debug.LogError("[Trinity] Failed to unload: " + ex.Message);
            }
        }

        /// <summary>
        /// Check if menu is loaded
        /// </summary>
        public static bool IsLoaded => _isLoaded;
    }

    /// <summary>
    /// Unity runtime hook to attach the menu after scene load
    /// </summary>
    public static class TrinityEntrypoint
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void OnAfterSceneLoad()
        {
            Loader.Init();
        }
    }

    /// <summary>
    /// Startup class that Unity Doorstop uses (calls Main on load)
    /// </summary>
    public static class Startup
    {
        public static void Main()
        {
            Loader.Init();
        }
    }

    /// <summary>
    /// Generic entrypoint signature some loaders expect: Main(string[] args)
    /// </summary>
    public static class Entrypoint
    {
        public static void Main(string[] args)
        {
            Loader.Init();
        }
    }

    /// <summary>
    /// Doorstop entry point for older versions
    /// </summary>
    public static class Doorstop
    {
        public static void Start()
        {
            Loader.Init();
        }
    }
}
