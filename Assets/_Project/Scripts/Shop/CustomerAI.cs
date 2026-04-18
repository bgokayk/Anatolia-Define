using UnityEngine;
using UnityEngine.AI;

namespace Define.Shop
{
    /// <summary>
    /// Turist/musteri davranisi. NavMeshAgent tabanli. Prototype:
    /// dukkana gir -> rastgele rafa git -> urunu "al" -> kasaya git -> odeme yap -> cik.
    /// NavMesh bake edilmis olmali.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class CustomerAI : MonoBehaviour
    {
        public enum State { Entering, Browsing, GoingToShelf, TakingItem, GoingToCheckout, Paying, Leaving }

        [SerializeField] private State currentState = State.Entering;
        [SerializeField] private Transform entryPoint;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private CheckoutStation targetCheckout;

        private NavMeshAgent agent;
        private ShelfSlot targetShelf;
        private float stateTimer;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        void Start()
        {
            // Eger entry atanmissa oraya git
            if (entryPoint != null) agent.SetDestination(entryPoint.position);
            ChangeState(State.Entering);
        }

        void Update()
        {
            stateTimer += Time.deltaTime;

            switch (currentState)
            {
                case State.Entering:
                    if (ReachedDestination())
                    {
                        targetShelf = FindRandomShelf();
                        if (targetShelf != null)
                        {
                            agent.SetDestination(targetShelf.transform.position);
                            ChangeState(State.GoingToShelf);
                        }
                        else
                        {
                            GoExit();
                        }
                    }
                    break;
                case State.GoingToShelf:
                    if (ReachedDestination())
                    {
                        ChangeState(State.TakingItem);
                    }
                    break;
                case State.TakingItem:
                    if (stateTimer > 1.2f)
                    {
                        if (targetShelf != null) targetShelf.TakeOne();
                        if (targetCheckout != null)
                        {
                            agent.SetDestination(targetCheckout.transform.position);
                            ChangeState(State.GoingToCheckout);
                        }
                        else
                        {
                            GoExit();
                        }
                    }
                    break;
                case State.GoingToCheckout:
                    if (ReachedDestination())
                    {
                        targetCheckout?.EnqueueCustomer();
                        ChangeState(State.Paying);
                    }
                    break;
                case State.Paying:
                    if (stateTimer > 2f)
                    {
                        // Oyuncu/cashier urunu gecti varsay
                        if (targetShelf != null && targetShelf.AssignedProduct != null)
                            ShopManager.Instance?.SellOne(targetShelf.AssignedProduct);
                        GoExit();
                    }
                    break;
                case State.Leaving:
                    if (ReachedDestination())
                    {
                        Destroy(gameObject);
                    }
                    break;
            }
        }

        private void GoExit()
        {
            if (exitPoint != null) agent.SetDestination(exitPoint.position);
            ChangeState(State.Leaving);
        }

        private void ChangeState(State s)
        {
            currentState = s;
            stateTimer = 0f;
        }

        private bool ReachedDestination()
        {
            if (agent.pathPending) return false;
            return agent.remainingDistance <= agent.stoppingDistance + 0.1f;
        }

        private ShelfSlot FindRandomShelf()
        {
            var all = Object.FindObjectsByType<ShelfSlot>(FindObjectsSortMode.None);
            for (int i = 0; i < 8; i++)
            {
                if (all.Length == 0) return null;
                var candidate = all[Random.Range(0, all.Length)];
                if (!candidate.IsEmpty) return candidate;
            }
            return null;
        }
    }
}
