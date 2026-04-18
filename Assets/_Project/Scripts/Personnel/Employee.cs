using UnityEngine;

namespace Define.Personnel
{
    /// <summary>
    /// Tum personelin temel sinifi. Gunluk maas, moral, verim.
    /// Cashier, Stocker, Crafter, Guide gibi ozel turler bundan turer.
    /// </summary>
    public abstract class Employee : MonoBehaviour
    {
        [Header("Employee")]
        [SerializeField] protected string employeeName = "Yusuf";
        [SerializeField, Range(0, 100)] protected int morale = 70;
        [SerializeField, Range(0f, 2f)] protected float efficiency = 1f; // 1 = normal
        [SerializeField] protected int dailyWage = 50;

        public string EmployeeName => employeeName;
        public int Morale => morale;
        public float Efficiency => efficiency;
        public int DailyWage => dailyWage;

        public virtual void TickWork(float deltaTime)
        {
            // Override: alt siniflar calisma davranisini burada uygular
        }

        public virtual void PayWage()
        {
            // ShopManager/GameManager'dan para cikar (implementasyon TBD)
        }

        public void AdjustMorale(int delta)
        {
            morale = Mathf.Clamp(morale + delta, 0, 100);
        }
    }
}
