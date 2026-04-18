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
    /// Duplicate EventSystem varsa ilkini birakir digerlerini siler.
    /// Otomatik save eder.
    /// New Input System aktifken eski module InvalidOperationException atar.
    /// Menu: Define > Tools > Fix EventSystem Input Module
    /// </summary>
    public static class FixEventSystemMenu
    {
        [MenuItem("Define/Tools/Fix EventSystem Input Module")]
        public static void FixEventSystem()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Play Modundasin",
                    "Once Play modundan cik (Stop), sonra bu menuyu tekrar tikla.", "Tamam");
                return;
            }

            var allEventSystems = Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.InstanceID);
            int fixedCount = 0;
            int removedDuplicates = 0;

            // Birden fazla varsa ilkini tut, digerlerini sil
            for (int i = 1; i < allEventSystems.Length; i++)
            {
                Debug.Log($"[FixEventSystemMenu] Duplicate EventSystem siliniyor: '{allEventSystems[i].gameObject.name}'");
                Object.DestroyImmediate(allEventSystems[i].gameObject);
                removedDuplicates++;
            }

            // Kalan tekine inputmodule fix
            if (allEventSystems.Length > 0 && allEventSystems[0] != null)
            {
                var es = allEventSystems[0];
                var oldModule = es.GetComponent<StandaloneInputModule>();
                if (oldModule != null)
                {
                    Object.DestroyImmediate(oldModule);
                    fixedCount++;
                }

                // BaseInputModule baska variantlar da olabilir, kontrol et
                var allModules = es.GetComponents<BaseInputModule>();
                foreach (var m in allModules)
                {
                    if (!(m is InputSystemUIInputModule))
                    {
                        Object.DestroyImmediate(m);
                        fixedCount++;
                    }
                }

                if (es.GetComponent<InputSystemUIInputModule>() == null)
                {
                    es.gameObject.AddComponent<InputSystemUIInputModule>();
                    Debug.Log($"[FixEventSystemMenu] InputSystemUIInputModule eklendi: '{es.gameObject.name}'");
                }
            }
            else
            {
                // Hic EventSystem yoksa yeni ekle
                var go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                Debug.Log("[FixEventSystemMenu] Yeni EventSystem olusturuldu.");
                fixedCount++;
            }

            // Otomatik save
            var activeScene = EditorSceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(activeScene);
            EditorSceneManager.SaveScene(activeScene);

            EditorUtility.DisplayDialog("Fix EventSystem Tamam",
                $"Duzeltme tamam:\n- {removedDuplicates} duplicate silindi\n- {fixedCount} modul degistirildi/eklendi\n\nSahne otomatik kaydedildi.", "Tamam");
        }
    }
}
#endif
