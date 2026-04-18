using System;
using System.Collections.Generic;

namespace Define.Core
{
    /// <summary>
    /// Basit, static global event dispatcher. Loose coupling icin.
    /// Kullanim:
    ///   EventBus.Subscribe("ProductSold", OnProductSold);
    ///   EventBus.Publish("ProductSold", productData);
    /// </summary>
    public static class EventBus
    {
        /// <summary>Her event'te yayilir (name, payload).</summary>
        public static event Action<string, object> OnEvent;

        private static readonly Dictionary<string, Action<object>> handlers
            = new Dictionary<string, Action<object>>();

        public static void Subscribe(string eventName, Action<object> handler)
        {
            if (string.IsNullOrEmpty(eventName) || handler == null) return;
            if (handlers.TryGetValue(eventName, out var existing))
                handlers[eventName] = existing + handler;
            else
                handlers[eventName] = handler;
        }

        public static void Unsubscribe(string eventName, Action<object> handler)
        {
            if (string.IsNullOrEmpty(eventName) || handler == null) return;
            if (handlers.TryGetValue(eventName, out var existing))
            {
                existing -= handler;
                if (existing == null)
                    handlers.Remove(eventName);
                else
                    handlers[eventName] = existing;
            }
        }

        public static void Publish(string eventName, object payload = null)
        {
            if (string.IsNullOrEmpty(eventName)) return;
            if (handlers.TryGetValue(eventName, out var existing))
                existing?.Invoke(payload);
            OnEvent?.Invoke(eventName, payload);
        }

        /// <summary>Tum handler'lari temizle (scene reload gibi durumlar icin).</summary>
        public static void ClearAll()
        {
            handlers.Clear();
            OnEvent = null;
        }
    }
}
