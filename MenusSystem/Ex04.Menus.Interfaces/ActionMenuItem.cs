using System;
using System.Collections.Generic;

namespace Ex04.Menus.Interfaces
{
    public class ActionMenuItem : MenuItem, IExecutable
    {
        private readonly IExecutable r_ActionItem;

        public ActionMenuItem(string i_Title, MenuItem i_PrevItem, IExecutable i_Action) : base(i_Title, i_PrevItem)
        {
            r_ActionItem = i_Action;
        }

        public void Execute()
        {
            r_ActionItem.Execute();
        }

    }
}
