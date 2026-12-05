using Enemies.Data;
using Events;
using Helpers;
using Managers;
using Pools;
using PrimeTween;
using UnityEngine;

namespace Enemies
{
    /// <summary>
    /// A <see cref="TrafficVehicle"/> should be attached to any instances of oncoming vehicles
    /// the player has to avoid. Moves where its forward axis is pointing until it hits a destruction zone.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class TrafficVehicle : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Rigidbody rigidbody;
        [Tooltip("Raycast searches for other vehicles will originate from this transform. Defaults to this transform if empty.")]
        [SerializeField] private Transform avoidanceOrigin;
        [SerializeField] private VehicleConfigurationSO configuration;
        [SerializeField] private AudioSource engineSound;

        private bool isDriving = true;
        private bool isGameOver = false;
        
        /// <summary>
        /// The current move speed.
        /// </summary>
        private float moveSpeed;

        /// <summary>
        /// The target move speed.
        /// </summary>
        private float desiredSpeed;

        /// <summary>
        /// Used by the <see cref="GameManager"/> to keep track of how many vehicles are in each lane.
        /// </summary>
        private TrafficLane lane;

        private Tween volumeFadeTween;

        private TrafficVehiclePool pool;

        private float initialEngineVolume;

        /// <summary>
        /// The speed value used in the last physics update.
        /// </summary>
        public float CurrentSpeed => moveSpeed;

        private const string PLAYER_TAG = "Player";
        private const string DESTRUCTION_ZONE_TAG = "DestructionZone";
        private const string VOLUME_FADE_ZONE_TAG = "VolumeFadeZone";

        private void Start()
        {
            // Default to this object's transform if null.
            if (avoidanceOrigin == null) avoidanceOrigin = transform;

            // Grab the engine sound at the beginning of this object's lifetime.
            if (engineSound) initialEngineVolume = engineSound.volume;
        }

        private void Reset()
        {
            rigidbody = GetComponent<Rigidbody>();
        }

        private void OnEnable()
        {
            EventBus.Subscribe<GameStateEvent>(OnGameStateChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<GameStateEvent>(OnGameStateChanged);
            
            // Stop the tween if neccessary.
            // Complete() makes sure the tween reaches its final state.
            volumeFadeTween.Complete();
        }

        private void FixedUpdate()
        {
            // Don't do any physics calculations if we're not driving.
            if (!isDriving) return;

            moveSpeed = GetMoveSpeed();
            
            // Calculate the movement vector and add it to the current position of the rigidbody.
            Vector3 movement = moveSpeed * Time.fixedDeltaTime * transform.forward;
            rigidbody.MovePosition(rigidbody.position + movement);
        }

        /// <summary>
        /// Callback for when the game state changes.
        /// </summary>
        /// <param name="stateEvent">The event arguments.</param>
        private void OnGameStateChanged(GameStateEvent stateEvent)
        {
            isGameOver = stateEvent.CurrentState == GameManager.GameState.PlayerHit;
        }

        /// <summary>
        /// Sets the position and rotation to match the given <paramref name="lane"/> using the vehicle's Rigidbody.
        /// </summary>
        /// <param name="lane">The lane to place in.</param>
        /// <param name="pool">The pool this vehicle belongs to. Will be used when we hit a destruction zone.</param>
        public void Initialize(TrafficLane lane, TrafficVehiclePool pool)
        {
            rigidbody.position = lane.referencePoint.position;
            rigidbody.rotation = lane.referencePoint.rotation;

            isDriving = true;
            isGameOver = false;

            this.lane = lane;
            this.pool = pool;

            PickDesiredMoveSpeed();
            RestoreEngineVolume();
        }

        /// <summary>
        /// Sets the position and rotation of this vehicle using the vehicle's Rigidbody.
        /// </summary>
        /// <param name="worldPos">The world coordinate.</param>
        /// <param name="rotation">The rotation Quaternion.</param>
        /// <param name="lane">The lane this vehicle will belong to.</param>
        /// <param name="pool">The pool this vehicle belongs to. Will be used when we hit a destruction zone.</param>
        public void Initialize(Vector3 worldPos, Quaternion rotation, TrafficLane lane, TrafficVehiclePool pool)
        {
            rigidbody.position = worldPos;
            rigidbody.rotation = rotation;

            isDriving = true;
            isGameOver = false;

            this.lane = lane;
            this.pool = pool;

            PickDesiredMoveSpeed();
            RestoreEngineVolume();
        }

        /// <summary>
        /// Sets the desired move speed of the vehicle. Note that the vehicle may not reach this speed under specific circumstances.
        /// For example, it might slow down if there is another <see cref="TrafficVehicle"/> in front of it.
        /// </summary>
        /// <param name="speed">The new speed of the vehicle.</param>
        public void SetDesiredSpeed(float speed)
        {
            // Don't allow small speeds.
            if (speed < 2f) return;

            desiredSpeed = speed;
        }

        /// <summary>
        /// Picks a random move speed between the min and max move speeds defined inside of <see cref="configuration"/> and applies it.
        /// </summary>
        private void PickDesiredMoveSpeed()
        {
            float speed = configuration.RandomMoveSpeed;

            SetDesiredSpeed(speed);
        }

        /// <summary>
        /// Restores the engine volume back to what it was on Start().
        /// </summary>
        private void RestoreEngineVolume()
        {
            // Depends on startup logic.
            if (!didStart) Start();
            
            // Only do this if we have an engine sound.
            if (engineSound)
            {
                // Make sure the tween is complete.
                volumeFadeTween.Complete();

                // Then reset the volume.
                engineSound.volume = initialEngineVolume;
            }
        }

        /// <summary>
        /// Gets the speed for the next physics update. Tries to reach <see cref="desiredSpeed"/> but may slow down if there
        /// are obstacles ahead.
        /// </summary>
        /// <returns>The move speed closest to the <see cref="desiredSpeed"/> that the situation allows.</returns>
        private float GetMoveSpeed()
        {
            // If the player got hit, gradually reduce speed until we come to a full stop.
            if (isGameOver)
            {
                return Mathf.Lerp(moveSpeed, 0f, Time.deltaTime * configuration.StoppingSpeed);
            }
            
            // Initialize the result to the desiredSpeed. We will return the desiredSpeed if the raycast below doesn't hit anything.
            float result = desiredSpeed;

            // Check if we hit another TrafficVehicle ahead.
            if (Physics.Raycast(avoidanceOrigin.position, transform.forward, out RaycastHit hit, 
                configuration.DetectionDistance, configuration.VehiclesMask))
            {
                // Get the distance to hit vehicle expressed as value between 0 and 1.
                float normalizedDistance = hit.distance / configuration.DetectionDistance;

                // Interpolate between 0 and the desired speed based on how close we are to the vehicle the raycast hit.
                // The further away we are, the closest the speed will be to desiredSpeed.
                // The closest we are, the closest the speed  will be to 0.
                // That way, we're effectively slowing down as we approach another vehicle.
                result = Mathf.Lerp(0f, desiredSpeed, normalizedDistance);
            }
            
            return result;
        }

        private void OnCollisionEnter(Collision collision)
        {
            // Stop driving if we collided with the player.
            if (collision.collider.CompareTag(PLAYER_TAG))
            {
                isDriving = false;

                // Calculate the position the collision occured in.
                Vector3 collisionPosition = collision.transform.position;
                Vector3 direction = (collision.transform.position - transform.position).normalized;

                if (Physics.Raycast(transform.position, direction, out RaycastHit hit, 999f, ~configuration.VehiclesMask))
                {
                    collisionPosition = hit.point;
                }

                // Fire a traffic collision event.
                EventBus.Publish(new TrafficCollisionEvent(collisionPosition));
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            // Return this TrafficVehicle to its pool if we collide with a destruction zone trigger.
            if (other.CompareTag(DESTRUCTION_ZONE_TAG))
            {
                // Publish the event before returning to pool.
                EventBus.Publish(new VehicleDestroyedEvent(lane, this));

                // Return this vehicle to its pool.
                pool.Release(this);
            }

            // Fade out the engine audio in 0.2 seconds if we hit a volume fade trigger.
            if (other.CompareTag(VOLUME_FADE_ZONE_TAG))
            {
                // Also, store the tween so we can kill it if this object gets destroyed (or disabled) before this Tween completes.
                volumeFadeTween = Tween.AudioVolume(engineSound, 0f, 0.2f);
            }
        }
    }
}