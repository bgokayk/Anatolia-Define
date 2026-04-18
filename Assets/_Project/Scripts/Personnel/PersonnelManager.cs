using System.Collections.Generic;
using UnityEngine;
using Define.Core;

namespace Define.Personnel
{
    /// <summary>
    /// Tum personelin merkezi yoneticisi. Gunluk maas odeme TimeSystem.OnDayStart ile tetiklenir.
    /// </summary>
    public class PersonnelManager : MonoBehaviour
    {
        public static PersonnelManager Instance { get; private set; }

        [SerializeField] private List<Employee> employees = new List<Employee>();

        public IReadOnlyList<Employee> Employees => employees;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        void Start()
        {
            if (TimeSystem.Instance != null)
                TimeSystem.Instance.OnDayStart += HandleDayStart;
        }

        void OnDestroy()
        {
            if (TimeSystem.Instance != null)
                TimeSystem.Instance.OnDayStart -= HandleDayStart;
        }

        public void Hire(Employee e)
        {
            if (e != null && !employees.Contains(e)) employees.Add(e);
        }

        public void Fire(Employee e)
        {
            if (e != null) employees.Remove(e);
        }

        private void HandleDayStart(int day)
        {
            int totalWage = 0;
            foreach (var e in employees)
            {
                if (e == null) continue;
                totalWage += e.DailyWage;
            }
            if (GameManager.Instance != null && totalWage > 0)
            {
                GameManager.Instance.AddMoney(-totalWage);
                Debug.Log($"[PersonnelManager] Gunluk maas odendi: -{totalWage}TL ({employees.Count} personel)");
            }
        }
    }
}
