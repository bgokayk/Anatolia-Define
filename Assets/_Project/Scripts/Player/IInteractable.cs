using UnityEngine;

namespace Define.Player
{
    /// <summary>
    /// Oyuncunun E tusuyla etkilesebildigi nesnelerin interface'i.
    /// Kazi bloklari, pickup itemlari, karakter NPC'ler vb.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>E tusuyla etkilesime girildiginde cagirilir.</summary>
        void Interact(GameObject interactor);

        /// <summary>UI'da gosterilecek kisa prompt: "E - Kaz", "E - Topla" gibi.</summary>
        string GetInteractPrompt();
    }
}
