using UnityEngine;

namespace Managers
{
    /// <summary>
    /// This singleton is responsible for playing UI sound effects.
    /// </summary>
    public class InterfaceSoundEffectsManager : MonoBehaviour
    {
        public static InterfaceSoundEffectsManager Instance { get; private set; }

        private void Awake()
        {
            // Implement singleton pattern.
            if (Instance)
            {
                Debug.LogWarning($"Found another instance of the InterfaceSoundEffectsManager class ({name}). Destroying the newest one.");
                Destroy(gameObject);
                
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            // Reset the reference to null only if the destroyed InterfaceSoundEffectsManager is the static instance.
            if (Instance == this) Instance = null;
        }
    }
}