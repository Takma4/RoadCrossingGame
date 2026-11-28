using Events;
using PrimeTween;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Splines;

namespace Player
{
    /// <summary>
    /// Has a <see cref="CinemachineCamera"/> that moves on a <see cref="Spline"/> and uses the player's position
    /// to place the camera on the correct point of the <see cref="Spline"/>.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CinemachineCamera camera;
        [SerializeField] private Transform player;
        [SerializeField] private Transform startPoint;
        [SerializeField] private Transform endPoint;

        [Header("Noise")]
        [SerializeField] private NoiseSettings normalNoise;
        [SerializeField] private NoiseSettings crashNoise;
        [SerializeField] private float crashShakeDuration = 1f;

        private CinemachineSplineDolly spline;
        private CinemachineComponentBase aimComponent;
        private CinemachineBasicMultiChannelPerlin noise;

        private void Awake()
        {
            // Grab the Cinemachine Components.
            spline = camera.GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachineSplineDolly;
            aimComponent = camera.GetCinemachineComponent(CinemachineCore.Stage.Aim);
            noise = camera.GetCinemachineComponent(CinemachineCore.Stage.Noise) as CinemachineBasicMultiChannelPerlin;

            // Apply the normal noise used for gameplay.
            noise.NoiseProfile = normalNoise;
        }

        private void OnEnable()
        {
            EventBus.Subscribe<GameStateEvent>(OnGameStateChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<GameStateEvent>(OnGameStateChanged);
        }

        /// <summary>
        /// Callback for when the game state changes.
        /// </summary>
        /// <param name="e">The event arguments.</param>
        private void OnGameStateChanged(GameStateEvent e)
        {
            if (e.CurrentState == Managers.GameManager.GameState.PlayerHit)
            {
                // Stop looking at the player when they get hit.
                aimComponent.enabled = false;

                // Apply the crash noise.
                noise.NoiseProfile = crashNoise;

                // Wait crashShakeDuration seconds and restore the shake profile.
                Tween.Delay(crashShakeDuration, () =>
                {
                    noise.NoiseProfile = normalNoise;
                });
            }
        }

        /// <summary>
        /// Camera updates should happen on LateUpdate().
        /// </summary>
        private void LateUpdate()
        {
            ResolveCameraPosition();
        }

        /// <summary>
        /// Places the camera on the approriate spot depending on where the player is located.
        /// </summary>
        private void ResolveCameraPosition()
        {
            float splinePosition;

            // Get the X position coordinates from the player, the start point and the end point.
            float horizontalPosition = player.position.x;
            float minPosition = startPoint.position.x;
            float maxPosition = endPoint.position.x;

            // Set the spline position to the minimum if we're past the left-most point of the playable area.
            if (horizontalPosition < minPosition) splinePosition = 0f;
            // Set the spline position to the maximum if we're past the right-most point of the playable area.
            else if (horizontalPosition > maxPosition) splinePosition = 1f;
            // Otherwise, set the spline position based on how far away we are from the ending position.
            else splinePosition = Mathf.Lerp(0f, 1f, (horizontalPosition - minPosition) / maxPosition);

            // Make sure the spline position is always normalized.
            splinePosition = Mathf.Clamp01(splinePosition);

            // Apply the position to the camera.
            spline.CameraPosition = splinePosition;
        }
    }
}