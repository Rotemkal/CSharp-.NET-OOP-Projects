using System;
using System.Collections.Generic;
using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
    public class InterfacesMenuManager
    {
        public MainMenu m_MainMenu;

        public void CreateInterfacesMenu()
        {
            m_MainMenu = new MainMenu("Interfaces Main Menu");
            m_MainMenu.AddSubMenuItem("Letters and Version");
            m_MainMenu.AddSubMenuItem("Show Current Date/Time");

            m_MainMenu.FindSubItemByTitleAndSetAsCurrent("Letters and Version");
            m_MainMenu.AddSubActionItem("Show Version", new ShowVersion());
            m_MainMenu.AddSubActionItem("Count Lowercase Letters", new CountLowercaseLetters());

            m_MainMenu.FindSiblingItemByTitleAndSetAsCurrent("Show Current Date/Time");
            m_MainMenu.AddSubActionItem("Show Current Time", new ShowCurrentTime());
            m_MainMenu.AddSubActionItem("Show Current Date", new ShowCurrentDate());
        }

        public void RunInterfacesMenu()
        {
            this.CreateInterfacesMenu();
            this.m_MainMenu.Show();
        } 
    }
}
