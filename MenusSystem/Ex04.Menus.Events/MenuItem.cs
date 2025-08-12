using System;
using System.Collections.Generic;

namespace Ex04.Menus.Events
{
    public abstract class MenuItem
    {
        public MenuItem PrevItem { get; set; }
        public string Title { get; set; }

        public MenuItem(string i_Title, MenuItem i_PrevItem)
        {
            Title = i_Title;
            PrevItem = i_PrevItem;
        }
    }
}
