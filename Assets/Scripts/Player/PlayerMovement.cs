using Events;
using Globals;
using Managers;
using PrimeTween;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using Utilities;

namespace Player
{
    /// <summary>
    /// Handles player movement. Only moves sideways. Place on the object that holds the player's 3D model.
    /// </summary>
    public class PlayerMovement : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterController controller;
        [Tooltip("Will rotate based on the forward axis (the blue arrow) of this transform. Will use the main camera if empty.")]
        [SerializeField] private Transform movePlane;
        [SerializeField] private Transform characterSpawnLocation;
        [SerializeField] private CharacterSelectionSO characterPreset;
        [Tooltip("The character to be used if character preset is null.")]
        [SerializeField] private PlayerCharacterSO defaultCharacter;
        [SerializeField] private ParticleSystem stepParticle;
        [SerializeField] private Transform stepParticleReferencePoint;

        [Header("Settings")]
        [SerializeField, Min(0.5f)] private float moveSpeed = 2f;
        [SerializeField, Min(0.5f)] private float sprintSpeed = 5.7f;
        [SerializeField] private float speedChangeRate = 1f;
        [SerializeField] private GlobalFloat staminaCapacity;
        [SerializeField] private float staminaPerMeter = 1f;
        [SerializeField, Range(0f, 1f)] private float rotationSpeed = 1f;
        [Tooltip("The offset used to send the player upwards when they get hit by a traffic vehicle.")]
        [SerializeField] private Vector3 hitOffset = new(0f, 8f, -0.5f);
        [SerializeField] private float hitAnimationDuration = 2f;
        [SerializeField] private Ease hitAnimationEase;

        [Header("Audio")]
        [SerializeField] private List<AudioClip> footstepSounds = new();
        [SerializeField, Range(0f, 1f)] private float foostepVolume = 0.3f;
        [SerializeField] private float footstepPitch = 1f;
        [SerializeField] private AudioMixerGroup audioMixer;

        [Header("Global Variables - Write")]
        [SerializeField] private GlobalFloat currentStaminaVar;

        private Animator animator;

        private float rotationVelocity;
        private bool movementPaused = true;
        private bool useStamina = false;
        private float stamina = 0f;
        private bool isSprinting = false;

        /// <summary>
        /// The id for the move animator float parameter.
        /// </summary>
        private int moveId;

        /// <summary>
        /// If the current move speed is not within <c>[targetSpeed - SPEED_OFFSET, targetSpeed + SPEED_OFFSET]</c>,
        /// we'll smooth the move speed in order to reach target speed smoothly.
        /// This constant is used as the "deadzone".
        /// </summary>
        private const float SPEED_OFFSET = 0.1f;

        private const string WIN_ZONE_TAG = "WinZone";
        
        /// <summary>
        /// The move speed animator parameter name.
        /// </summary>
        private const string MOVE_SPEED_NAME = "MoveSpeed";

        private void Start()
        {
            // Default to the camera plane if empty.
            if (movePlane == null) movePlane = Camera.main.transform;

            // Start paused by default.
            movementPaused = true;

            SpawnPlayerCharacter();
            AssignAnimatorIDs();

            // Use stamina if we're playing in hard mode.
            useStamina = GameManager.Instance.IsHardMode;

            // Initialize stamina.
            stamina = staminaCapacity.value;
        }

        private void Reset()
        {
            // Grab the references automatically.
            controller = GetComponent<CharacterController>();
        }

        private void OnEnable()
        {
            // Listen to events when enabled.
            EventBus.Subscribe<GameStateEvent>(OnGameStateChanged);
        }

        private void OnDisable()
        {
            // Stop listening to events when disabled.
            EventBus.Unsubscribe<GameStateEvent>(OnGameStateChanged);
        }

        private void Update()
        {
            // Get the input from the user.
            GetInput();

            Vector2 moveInput = GetMoveVectorFromInput();
            
            // Rotate the player towards the input direction.
            RotatePlayer(moveInput);

            // Move the player using the input.
            Move(moveInput);

            // Update the global variable.
            currentStaminaVar.value = stamina;
        }

        /// <summary>
        /// Gets the required input from the user.
        /// </summary>
        private void GetInput()
        {
            isSprinting = Keyboard.current.shiftKey.isPressed;
        }

        /// <summary>
        /// Spawns the player character as defined in <see cref="characterPreset"/> 
        /// (or <see cref="defaultCharacter"/> - in that order - if empty), initializes it and attempts to grab its animator.
        /// </summary>
        private void SpawnPlayerCharacter()
        {
            // Grab the selected character from the main menu.
            // If one doesn't exist, try to grab the default character.
            // If that doesn't exist either, do nothing.
            PlayerCharacterSO character;

            if (!characterPreset || !characterPreset.character)
            {
                if (defaultCharacter) character = defaultCharacter;
                // Cannot resolve to a character - return.
                else return;
            }
            else character = characterPreset.character;

            // Get the prefab and the offset from the character preset.
            GameObject prefab = character.Prefab;
            Vector3 offset = character.SpawnOffset;

            // Instantiate a new GameObject and set the local position to the spawn offset
            // and reset its rotation.
            GameObject player = Instantiate(prefab, characterSpawnLocation);
            player.transform.SetLocalPositionAndRotation(offset, Quaternion.identity);

            // Attempt to find an Animator.
            animator = player.GetComponent<Animator>();
        }

        /// <summary>
        /// Callback for when the game state changes.
        /// </summary>
        /// <param name="stateEvent">The event arguments.</param>
        private void OnGameStateChanged(GameStateEvent stateEvent)
        {
            // Pause movement when we're not playing.
            movementPaused = stateEvent.CurrentState != GameManager.GameState.Playing;

            // If the player just got hit, then send them in the air using their Rigidbody.
            if (stateEvent.CurrentState == GameManager.GameState.PlayerHit)
            {
                // Animate the player's position to what it is right now plus an upwards offset.
                Tween.Position(transform, transform.position + hitOffset, hitAnimationDuration, hitAnimationEase).OnComplete(() =>
                {
                    // Re-enable the controller on complete to get out of potentially unwanted positions (clipping into a vehicle for eaxmple).
                    controller.enabled = true;
                });

                // Disable the character controller.
                controller.enabled = false;

                // Also reset the animator speed to 0.
                if (animator != null) animator.SetFloat(moveId, 0f);
            }
        }

        /// <summary>
        /// Moves the <see cref="controller"/> given the input vector.
        /// </summary>
        /// <param name="moveInput">The move input vector.</param>
        private void Move(Vector2 moveInput)
        {
            // Attempting to move a disabled CharacterController will throw an error.
            // We avoid that by just checking if the controller is enabled first.
            if (!controller.enabled) return;

            float speed = GetDesiredSpeed();

            // Calculate the movment vector using the speed and the move input.
            Vector3 nextMovement = speed * moveInput;

            // Calculate gravity.
            nextMovement -= new Vector3(0f, 9.81f, 0f);

            // Make sure the movement is frame-rate independent by multiplying by Time.deltaTime.
            nextMovement *= Time.deltaTime;

            // Vector2 equality operators use approximation.
            if (moveInput != Vector2.zero)
            {
                // Check if we're sprinting.
                if (isSprinting)
                {
                    // Reduce the current stamina over time.
                    stamina -= Time.deltaTime * staminaPerMeter;
                }
                else
                {
                    // Increase the current stamina over time at 70% of the speed it reduces if we're moving but not sprinting.
                    stamina += Time.deltaTime * (staminaPerMeter * 0.7f);
                }
            }
            else
            {
                // Increase the stamina if we're not moving in 90% of the speed it reduces.
                stamina += Time.deltaTime * (staminaPerMeter * 0.9f);
            }

            // Clamp the stamina.
            stamina = Mathf.Clamp(stamina, 0f, staminaCapacity.value);

            // Update the animator.
            if (animator != null) animator.SetFloat(moveId, speed);

            // Move the controller.
            controller.Move(nextMovement);
        }

        /// <summary>
        /// Checks the input and returns a vector that represents the intended movement.
        /// </summary>
        /// <returns>A normalized vector where Y is always 0 (horizontal movement only) or <see cref="Vector2.zero"/> if the movement is paused.</returns>
        private Vector2 GetMoveVectorFromInput()
        {
            // No movement allowd when paused.
            if (movementPaused) return Vector2.zero;

            Vector2 move = Vector2.zero;

            if (Keyboard.current.aKey.isPressed) move = new(-1f, 0);
            if (Keyboard.current.dKey.isPressed) move = new(1f, 0);

            return move;
        }

        /// <summary>
        /// Gets the next speed to use in the <see cref="controller"/>'s <see cref="CharacterController.Move(Vector3)"/>.
        /// Checks input to determine whether we should simply move or sprint.
        /// </summary>
        /// <returns>The next speed value to use (smoothened).</returns>
        private float GetDesiredSpeed()
        {
            // Normally, we would only use the horizontal move speed, but since we can only ever move sideways, we can just
            // grab the magnitude of the controller's velocity.
            float currentSpeed = controller.velocity.magnitude;
            
            // Get the desired speed.
            // The input handling is to be replaced.
            float targetSpeed;
            if (isSprinting && CanSprint()) targetSpeed = sprintSpeed;
            else targetSpeed = moveSpeed;

            // If we're moving faster or slower than the desired speed, smoothly reach that value.
            // SPEED_OFFSET is the "deadzone".
            if (currentSpeed < targetSpeed - SPEED_OFFSET ||
                currentSpeed > targetSpeed + SPEED_OFFSET)
            {
                return Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * speedChangeRate);
            }
            // Otherwise, return the target speed.
            else return targetSpeed;
        }

        /// <summary>
        /// Rotates the object this script belongs to the input direction.
        /// Uses <see cref="movePlane"/> as the reference point.
        /// </summary>
        /// <param name="move">The move input</param>
        private void RotatePlayer(Vector2 move)
        {
            // Don't apply rotation if there is no input because the player will just return to 0 rotation.
            if (move == Vector2.zero) return;
            
            // Get the angle between the input direction and the camera rotation.
            float targetRotation = Mathf.Atan2(move.x, move.y) * Mathf.Rad2Deg + movePlane.eulerAngles.y;

            // Smoothly rotate towards that rotation (euler angles).
            float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetRotation, ref rotationVelocity, rotationSpeed);

            // Only rotate on the Y axis.
            transform.rotation = Quaternion.Euler(0f, rotation, 0f);
        }

        /// <summary>
        /// Checks if the player can sprint at this frame.
        /// </summary>
        /// <returns>true if not in hard mode or the current stamina is greater than 0. false otherwise.</returns>
        private bool CanSprint()
        {
            // We can always sprint if we're not in hard mode.
            if (!useStamina) return true;

            return stamina > 0f;
        }

        /// <summary>
        /// Assigns the animator parameters to ID integers. It is more performant to change animator parameters
        /// by using integers (IDs) than it is to use strings (just the parameter name). Use this once at the beginning of the game
        /// and before any <see cref="animator"/> calls.
        /// </summary>
        private void AssignAnimatorIDs()
        {
            moveId = Animator.StringToHash(MOVE_SPEED_NAME);
        }

        /// <summary>
        /// Called by the <see cref="PlayerCharacter"/> instances. Essentially transfers the <see cref="AnimationEvent"/>
        /// from the child to the parent object.
        /// </summary>
        /// <param name="animationEvent">The event arguments.</param>
        public void OnFootstep(AnimationEvent animationEvent)
        {
            // Don't do anything if there is not a particle system or a reference point transform.
            // Or if we have paused the movement.
            if (!stepParticle || !stepParticleReferencePoint || movementPaused) return;

            // Only play if the weight is larger than 0.3 to prevent slightly blended animations from triggering this event.
            if (animationEvent.animatorClipInfo.weight > 0.3f)
            {
                stepParticle.transform.position = stepParticleReferencePoint.position;
                stepParticle.Play();

                // Grab a random footstep sound.
                AudioClip clip = GetRandomFromList(footstepSounds);

                // Play the random footstep sound if there is one.
                if (clip)
                {
                    // Spatial blend of 1 to make it 3D and doppler level of 0.
                    AudioUtils.PlayClipAtPoint(clip, transform.position, foostepVolume, footstepPitch, 1f, 0f, audioMixer);
                }
            }
        }

        /// <summary>
        /// Gets a random <see cref="AudioClip"/> from a given list.
        /// </summary>
        /// <param name="list">The list to grab a random from.</param>
        /// <returns>A random <see cref="AudioClip"/> from inside <paramref name="list"/> or null if the list is empty.</returns>
        private AudioClip GetRandomFromList(List<AudioClip> list)
        {
            // Return null if the list is empty.
            if (list.Count <= 0) return null;

            // Generate a random within the bounds of the list.
            int rand = Random.Range(0, list.Count);

            // Return the element at the random's index.
            return list[rand];
        }

        private void OnTriggerEnter(Collider other)
        {
            // Check if we just crossed a win zone trigger.
            if (other.CompareTag(WIN_ZONE_TAG))
            {
                // Publish the event.
                EventBus.Publish(new WinZoneReachedEvent());

                // Pause the movement.
                movementPaused = true;
            }
        }
    }
}