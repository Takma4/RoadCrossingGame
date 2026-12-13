using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Utilities
{
    /// <summary>
    /// This script automatically scrolls a <see cref="ScrollRect"/> based on what object is selected.
    /// To use in dropdowns, attach this script to the "Template" object.
    /// </summary>
    [RequireComponent(typeof(ScrollRect))]
    public class AutoScrollRect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private List<Selectable> exclusions = new();

        private List<Selectable> selectables = new();
        private bool isMouseOver = false;

        private void Start()
        {
            // Grab all selectables that are children of this game object. Exclude inactive objects.
            selectables = GetComponentsInChildren<Selectable>(false).ToList();

            // Exlucde selectables from our query.
            foreach (Selectable selectable in exclusions)
            {
                selectables.Remove(selectable);
            }
        }

        private void Reset()
        {
            // Grab the reference automatically.
            scrollRect = GetComponent<ScrollRect>();
        }

        private void Update()
        {
            ScrollToSelection();
        }

        private void ScrollToSelection()
        {
            // Skip action if the mouse is over the scroll rect (may intervene with keyboard/gamepad input).
            if (isMouseOver) return;

            // The index of the current selection.
            int selectionIndex;

            // The currently selected Selectable.
            Selectable selectedElement = null;

            // If there is a selected game object.
            if (EventSystem.current.currentSelectedGameObject)
            {
                // Try to grab the Selectable component off it.
                selectedElement = EventSystem.current.currentSelectedGameObject.GetComponent<Selectable>();
            }

            // If we grabbed a Selectable component.
            if (selectedElement)
            {
                // Find the index on our selectables list.
                selectionIndex = selectables.IndexOf(selectedElement);

                // Place the scroll rect accordingly.
                // Y position is the inverse of the "percentage" of the selection index against the total count.
                float normalizedPosition = 1f - (selectionIndex / ((float)selectables.Count - 1));
                scrollRect.verticalNormalizedPosition = normalizedPosition;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isMouseOver = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isMouseOver = false;
        }
    }
}