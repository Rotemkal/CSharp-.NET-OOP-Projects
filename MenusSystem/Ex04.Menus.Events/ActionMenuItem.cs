using System;
using System.Collections.Generic;

namespace Ex04.Menus.Events
{
    public class ActionMenuItem : MenuItem
    {
        private event Action ActionItem;

        public ActionMenuItem(string i_Title, MenuItem i_PrevItem, Action i_Action) : base(i_Title, i_PrevItem)
        {
            ActionItem = i_Action;
        }

        protected virtual void OnSelected()
        {
            ActionItem.Invoke();
        }

        public void SelectedByUser()
        {
            this.OnSelected();
        }
    }
}
