using System;
using System.Collections.Generic;

namespace Ex04.Menus.Interfaces
{
    public class MenuMenuItem : MenuItem
    {
        public readonly List<MenuItem> r_SubMenuItems;

        public MenuMenuItem(string i_Title, MenuItem i_PrevItem) : base(i_Title, i_PrevItem)
        {
            this.r_SubMenuItems = new List<MenuItem>();
        }

        public List<MenuItem> GetSubMenuItems()
        {
            return r_SubMenuItems;
        }

        public void AddNewItem(MenuItem i_ItemToAdd)
        {
            r_SubMenuItems.Add(i_ItemToAdd);
        }
    }
}
