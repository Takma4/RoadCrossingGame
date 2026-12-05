using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
    /// <summary>
    /// A plain C# class that allows you to restrict the <see cref="EventSystem.currentSelectedGameObject"/> to a collection
    /// of objects. You can use this to restrict the selection to only a subset of the buttons in a menu, for example.
    /// Users of this class must manually call <see cref="CheckConstraint"/>.
    /// </summary>
    public class RestrictInterfaceSelection
    {
        private bool isRestricting = false;
        private IReadOnlyList<GameObject> selectables;

        private GameObject lastSelectable;

        public RestrictInterfaceSelection()
        {
            isRestricting = false;
            
            selectables = null;
            lastSelectable = null;
        }

        /// <summary>
        /// Enable the restriction of objects.
        /// </summary>
        /// <param name="selectables">The collection of objects to restrict the selection to.</param>
        /// <param name="firstSelectable">The first selectable (optional).</param>
        public void StartRestricting(IReadOnlyList<GameObject> selectables, GameObject firstSelectable = null)
        {
            isRestricting = true;

            this.selectables = selectables;

            if (firstSelectable != null) lastSelectable = firstSelectable;
            else lastSelectable = EventSystem.current.currentSelectedGameObject;
        }

        /// <summary>
        /// Enforce the restriction if it is active. Should be called each frame.
        /// </summary>
        public void CheckConstraint()
        {
            if (!isRestricting) return;

            // Check if the selection has changed.
            GameObject selected = EventSystem.current.currentSelectedGameObject;
            if (selected != lastSelectable) OnSelectionChanged(lastSelectable, selected);
        }

        /// <summary>
        /// Prevents <see cref="CheckConstraint"/> from enforcing any constraint.
        /// </summary>
        public void StopRestricting()
        {
            isRestricting = false;

            selectables = null;
            lastSelectable = null;
        }

        /// <summary>
        /// Called when the <see cref="EventSystem.currentSelectedGameObject"/> changes. Enforces selection if
        /// <paramref name="newSelectable"/> is not inside of <see cref="selectables"/>.
        /// </summary>
        /// <param name="oldSelectable">The selectable that was selected before.</param>
        /// <param name="newSelectable">The selectable that is selected now.</param>
        private void OnSelectionChanged(GameObject oldSelectable, GameObject newSelectable)
        {
            if (!selectables.Contains(newSelectable))
            {
                EventSystem.current.SetSelectedGameObject(oldSelectable);
                lastSelectable = oldSelectable;
            }
            else
            {
                lastSelectable = newSelectable;
            }
        }
    }
}