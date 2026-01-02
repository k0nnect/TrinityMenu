using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(Trinity.TrinityMod), "Trinity Menu", "0.4.0", "github.com/k0nnect")]
[assembly: MelonGame("MDickie", "Infinite Lives")]

namespace Trinity
{
    public class TrinityMod : MelonMod
    {
        private static GameObject _menuObject;

        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Trinity Menu v0.4.0 initializing...");
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            LoggerInstance.Msg($"Scene loaded: {sceneName}");
            
            if (_menuObject == null)
            {
                _menuObject = new GameObject("TrinityMenu");
                _menuObject.AddComponent<TrinityMenu>();
                Object.DontDestroyOnLoad(_menuObject);
                LoggerInstance.Msg("Trinity Menu created! Press INSERT or F1 to open.");
            }
        }

        public override void OnDeinitializeMelon()
        {
            if (_menuObject != null)
            {
                Object.Destroy(_menuObject);
                _menuObject = null;
            }
        }
    }
}
