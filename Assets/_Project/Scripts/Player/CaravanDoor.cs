using UnityEngine;
using UnityEngine.SceneManagement;

namespace Define.Player
{
    /// <summary>
    /// Karavan kapisi. E tusu ile icmekan sahneye gecis.
    /// </summary>
    public class CaravanDoor : MonoBehaviour, IInteractable
    {
        [SerializeField] private string targetScene = "CaravanInterior";
        [SerializeField] private string prompt = "E — Karavana Gir";

        public string GetInteractPrompt() => prompt;

        public void Interact(GameObject interactor)
        {
            var scene = SceneManager.GetSceneByName(targetScene);
            if (!scene.isLoaded)
            {
                try
                {
                    SceneManager.LoadScene(targetScene);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"[CaravanDoor] Sahne yuklenemedi: {e.Message}. Build Settings'e ekle.");
                }
            }
        }
    }
}
