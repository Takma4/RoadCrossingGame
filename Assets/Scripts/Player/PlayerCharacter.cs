using UnityEngine;

namespace Player
{
    /// <summary>
    /// This component should be attached to any instances of the player visuals (the cube pets) so that they
    /// can transfer animation events to the <see cref="PlayerMovement"/> script in the parent.
    /// </summary>
    public class PlayerCharacter : MonoBehaviour
    {
        private PlayerMovement player;

        private void Awake()
        {
            // Find the component in the parent
            player = GetComponentInParent<PlayerMovement>();
        }

        /// <summary>
        /// Assign this method as an animation event when the player character touches the ground.
        /// </summary>
        /// <param name="animationEvent">The event arguments.</param>
        private void OnFootstep(AnimationEvent animationEvent)
        {
            // Transfer the message.
            player.OnFootstep(animationEvent);
        }
    }
}
