#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace Define.EditorTools
{
    /// <summary>
    /// Sahnedeki eski StandaloneInputModule'leri yeni InputSystemUIInputModule ile degistirir.
    /// New Input System aktifken eski module InvalidOperationException atar.
    /// Menu: Define > Tools > Fix EventSystem Input Module
    /// </summary>
    public static class FixEventSystemMenu
    {
        [MenuItem("Define/Tools/Fix EventSystem Input Module")]
        public static void FixEventSystem()
        {
            var allEventSystems = Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
            int fixedCount = 0;

            foreach (var es in allEventSystems)
            {
                var oldModule = es.GetComponent<StandaloneInputModule>();
                if (oldModule != null)
                {
                    Object.DestroyImmediate(oldModule);
                    if (es.GetComponent<InputSystemUIInputModule>() == null)
                    {
                        es.gameObject.AddComponent<InputSystemUIInputModule>();
                    }
                    fixedCount++;
                    Debug.Log($"[FixEventSystemMenu] '{es.gameObject.name}' EventSystem guncellendi (StandaloneInputModule -> InputSystemUIInputModule).");
                }
                else if (es.GetComponent<InputSystemUIInputModule>() == null)
                {
                    es.gameObject.AddComponent<InputSystemUIInputModule>();
                    fixedCount++;
                }
            }

            if (fixedCount > 0)
            {
                EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
                EditorUtility.DisplayDialog("Fix EventSystem",
                    $"{fixedCount} EventSystem duzeltildi. Sahneyi kaydetmeyi unutma (Ctrl+S).", "Tamam");
            }
            else
            {
                EditorUtility.DisplayDialog("Fix EventSystem",
                    "Duzeltme gereken EventSystem yok.", "Tamam");
            }
        }
    }
}
#endif
