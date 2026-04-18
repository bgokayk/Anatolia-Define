using UnityEngine;
using Define.Shop;

namespace Define.Personnel
{
    /// <summary>
    /// Kasiyer personeli. Atanmis CheckoutStation'da siradaki musteriyi otomatik isler.
    /// </summary>
    public class CashierEmployee : Employee
    {
        [SerializeField] private CheckoutStation assignedCheckout;
        [SerializeField] private float processTimePerCustomer = 3f;

        private float timer;

        public override void TickWork(float deltaTime)
        {
            if (assignedCheckout == null) return;
            timer += deltaTime * efficiency;
            if (timer >= processTimePerCustomer)
            {
                timer = 0f;
                // Placeholder: direkt musteri isleme
                assignedCheckout.Interact(gameObject);
            }
        }

        void Update()
        {
            TickWork(Time.deltaTime);
        }
    }
}
