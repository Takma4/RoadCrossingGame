using Enemies;
using UnityEngine;
using UnityEngine.Pool;

namespace Pools
{
    public class TrafficVehiclePool : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TrafficVehicle prefab;

        [Header("Settings")]
        [SerializeField] private bool collectionCheck = true;
        [SerializeField] private int defaultCapacity = 10;

        private ObjectPool<TrafficVehicle> pool;

        private void Awake()
        {
            /* 
                We'll use Unity's ObjectPool<>.
                It needs to know:
            
                * 1.How to create an instance.
                * 2.What to do when someone requests an element from the pool.
                * 3.What to do when someone releases an instance of the pool.
                * 4.What to do when an instance must be destroyed.
                * 5.Whether or not to do collection checks.
                * 6.The default capacity of the pool. 
            */
            pool = new(
                Create,
                OnGet,
                OnRelease,
                OnDestroyInstance,
                collectionCheck,
                defaultCapacity
            );
        }

        /// <summary>
        /// Grab an instance from the pool.
        /// </summary>
        /// <returns>The new instance.</returns>
        public TrafficVehicle Get()
        {
            return pool.Get();
        }

        /// <summary>
        /// Return a previously retrieved instance back to the pool.
        /// </summary>
        /// <param name="vehicle">The instance to return.</param>
        public void Release(TrafficVehicle vehicle)
        {
            pool.Release(vehicle);
        }

        /// <summary>
        /// Instantiates a <see cref="TrafficVehicle"/> and returns it.
        /// </summary>
        /// <returns>The new <see cref="TrafficVehicle"/>.</returns>
        private TrafficVehicle Create()
        {
            TrafficVehicle newVehicle = Instantiate(prefab);

            return newVehicle;
        }

        /// <summary>
        /// Called when an instance is requested by <see cref="Get"/>.
        /// </summary>
        /// <param name="vehicle">The instance retrieved.</param>
        private void OnGet(TrafficVehicle vehicle)
        {
            vehicle.gameObject.SetActive(true);
        }

        /// <summary>
        /// Called when an instance returns to the pool.
        /// </summary>
        /// <param name="vehicle">The instance being released.</param>
        private void OnRelease(TrafficVehicle vehicle)
        {
            vehicle.gameObject.SetActive(false);
        }

        /// <summary>
        /// Called when the pool decides to destroy a <see cref="TrafficVehicle"/>.
        /// </summary>
        /// <param name="vehicle">The <see cref="TrafficVehicle"/> about to get destroyed.</param>
        private void OnDestroyInstance(TrafficVehicle vehicle)
        {
            if (vehicle != null && vehicle.gameObject != null) Destroy(vehicle.gameObject);
        }
    }
}
