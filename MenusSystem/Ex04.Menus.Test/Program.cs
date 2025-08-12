using System;

namespace Ex04.Menus.Test
{
    public class Program
    {
        public static void Main()
        {
            InterfacesMenuManager menuByInterfaceManager = new InterfacesMenuManager();
            DelegatesMenuManager menuByEventManager = new DelegatesMenuManager();
            menuByInterfaceManager.RunInterfacesMenu();
            menuByEventManager.RunDelegatesMenu();
        }
    }
}
