using Managers;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Events
{
    /// <summary>
    /// This component uses an <see cref="EventTrigger"/> to hook onto the Move, Submit and Pointer Click events of a <see cref="Selectable"/>.
    /// It automatically plays the sound effects assosciated with these actions.
    /// </summary>
    [RequireComponent(typeof(EventTrigger))]
    public class SelectableEventListener : MonoBehaviour
    {
        [SerializeField] private EventTrigger eventTrigger;

        private void Awake()
        {
            // Grab the entries with the events we're interested in.
            EventTrigger.Entry moveEntry = GetEntry(EventTriggerType.Move);
            EventTrigger.Entry submitEntry = GetEntry(EventTriggerType.Submit);
            EventTrigger.Entry clickEntry = GetEntry(EventTriggerType.PointerClick);

            // Add the listeners to them.
            moveEntry.callback.AddListener(OnNavigate);
            submitEntry.callback.AddListener(OnConfirm);
            clickEntry.callback.AddListener(OnConfirm);
        }

        private void Reset()
        {
            // Grab the reference automatically.
            eventTrigger = GetComponent<EventTrigger>();
        }

        private void OnDestroy()
        {
            // Remove all listeners from all event types on destroy.
            foreach (EventTrigger.Entry trigger in eventTrigger.triggers)
            {
                trigger.callback.RemoveAllListeners();
            }
        }

        /// <summary>
        /// Attempts to find the <see cref="EventTrigger.Entry"/> with the given <paramref name="triggerType"/>.
        /// If it succeeds, it returns the match.
        /// If it doesn't succeed, it creates a new entry, adds it to the list and returns it.
        /// </summary>
        /// <param name="triggerType">The event type.</param>
        /// <returns>The <see cref="EventTrigger.Entry"/> asscosciated with the <paramref name="triggerType"/>.</returns>
        private EventTrigger.Entry GetEntry(EventTriggerType triggerType)
        {
            // Attempt to find the entry with this type inside of the triggers list.
            EventTrigger.Entry match = eventTrigger.triggers.FirstOrDefault(t => t.eventID == triggerType);

            // If we have a match, return it.
            if (match != null) return match;

            // If we don't have a match, create a new entry with this type.
            match = new()
            {
                eventID = triggerType
            };
            
            // Add it to the list.
            eventTrigger.triggers.Add(match);

            // And return it.
            return match;
        }

        /// <summary>
        /// Callback for when the user executes the "move" action on this selectable.
        /// </summary>
        /// <param name="eventData">The event arguments.</param>
        private void OnNavigate(BaseEventData eventData)
        {
            InterfaceSoundEffectsManager.Instance.PlayNavigateSound();
        }

        /// <summary>
        /// Callback for when the user executes the "submit" action on this selectable.
        /// </summary>
        /// <param name="eventData">The event arguments.</param>
        private void OnConfirm(BaseEventData eventData)
        {
            InterfaceSoundEffectsManager.Instance.PlayConfirmSound();
        }
    }
}