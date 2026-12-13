using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Utilities
{
    /// <summary>
    /// A utility script that allows scrolling while over a dropdown item element.
    /// </summary>
    public class DropdownElement : MonoBehaviour, IScrollHandler
    {
        [SerializeField] private ScrollRect scrollRect;

        private void Reset()
        {
            // Grab the reference automatically.
            scrollRect = GetComponentInParent<ScrollRect>();
        }

        public void OnScroll(PointerEventData eventData)
        {
            // If there is a scroll rect on the parent.
            if (scrollRect)
            {
                // Pass the scroll message.
                scrollRect.OnScroll(eventData);
            }
        }
    }
}
