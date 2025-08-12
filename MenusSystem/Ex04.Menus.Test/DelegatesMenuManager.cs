using System;
using Ex04.Menus.Events;

namespace Ex04.Menus.Test
{
    public class DelegatesMenuManager
    {
        public MainMenu m_MainMenu;

        public void CreateDelegatesMenu()
        {
            m_MainMenu = new MainMenu("Delegates Main Menu");
            m_MainMenu.AddSubMenuItem("Letters and Version");
            m_MainMenu.AddSubMenuItem("Show Current Date/Time");

            m_MainMenu.FindSubItemByTitleAndSetAsCurrent("Letters and Version");
            m_MainMenu.AddSubActionItem("Show Version", ActionMethods.ShowVersion);
            m_MainMenu.AddSubActionItem("Count Lowercase Letters", ActionMethods.CountLowercaseLetters);

            m_MainMenu.FindSiblingItemByTitleAndSetAsCurrent("Show Current Date/Time");
            m_MainMenu.AddSubActionItem("Show Current Time", ActionMethods.ShowCurrentTime);
            m_MainMenu.AddSubActionItem("Show Current Date", ActionMethods.ShowCurrentDate);
        }

        public void RunDelegatesMenu()
        {
            this.CreateDelegatesMenu();
            this.m_MainMenu.Show();
        }
    }
}
