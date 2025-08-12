using System;
using System.Collections.Generic;
using System.Text;

namespace Ex04.Menus.Interfaces
{
    public class MainMenu
    {
        private MenuItem m_MainItem;
        public MenuItem CurrentItem { get; set; }

        public MainMenu(string i_Title)
        {
            m_MainItem = new MenuMenuItem(i_Title, null);
            CurrentItem = m_MainItem;
        }

        public void FindSubItemByTitleAndSetAsCurrent(string i_Title)
        {
            MenuItem newCurrItem;

            if (CurrentItem is MenuMenuItem)
            {
                newCurrItem = (CurrentItem as MenuMenuItem).GetSubMenuItems().Find(item => item.Title == i_Title);

                if (newCurrItem != null)
                {
                    CurrentItem = newCurrItem;
                }
                else
                {
                    throw new Exception("Item does not exist");
                }
            }
            else
            {
                throw new ArgumentException("The item does not have sub items.");
            }
        }

        public void FindSiblingItemByTitleAndSetAsCurrent(string i_Title)
        {
            MenuItem newCurrItem;

            newCurrItem = (CurrentItem.PrevItem as MenuMenuItem).GetSubMenuItems().Find(item => item.Title == i_Title);

            if (newCurrItem != null)
            {
                CurrentItem = newCurrItem;
            }
            else
            {
                throw new Exception("Item does not exist");
            }
        }

        public void AddSubMenuItem(string i_Title)
        {
            MenuItem itemToAdd;

            if (CurrentItem is MenuMenuItem)
            {
                itemToAdd = new MenuMenuItem(i_Title, CurrentItem);
                (CurrentItem as MenuMenuItem).AddNewItem(itemToAdd);
            }
        }

        public void AddSubActionItem(string i_Title, IExecutable i_Action)
        {
            MenuItem itemToAdd;

            if (CurrentItem is MenuMenuItem)
            {
                itemToAdd = new ActionMenuItem(i_Title, CurrentItem, i_Action);
                (CurrentItem as MenuMenuItem).AddNewItem(itemToAdd);
            }
        }


        public void Show()
        {
            CurrentItem = m_MainItem;
            bool isExit = false;
            List<MenuItem> subItems;
            MenuItem selectedItem;

            
            while (!isExit && (CurrentItem is MenuMenuItem))
            {
                Console.Clear();
                Console.WriteLine($"** {CurrentItem.Title} **");
                Console.WriteLine(new string('-', CurrentItem.Title.Length + 6));

                subItems = (CurrentItem as MenuMenuItem).GetSubMenuItems();

                for (int i = 0; i < subItems.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {subItems[i].Title}");
                }

                if (CurrentItem == m_MainItem)
                {
                    Console.WriteLine("0. Exit");
                }
                else
                {
                    Console.WriteLine("0. Back");
                }

                Console.WriteLine($"Please enter your choice (1-{subItems.Count} or 0 to {(CurrentItem == m_MainItem ? "exit" : "go back")}): ");
                string input = Console.ReadLine();
                int choice;

                if (int.TryParse(input, out choice) && choice >= 0 && choice <= subItems.Count)
                {
                    if (choice == 0)
                    {
                        if (CurrentItem == m_MainItem)
                        {
                            isExit = true;
                        }
                        else
                        {
                            CurrentItem = CurrentItem.PrevItem;
                        }
                    }
                    else
                    {
                        selectedItem = subItems[choice - 1];
                        if (selectedItem is MenuMenuItem)
                        {
                            CurrentItem = selectedItem;
                        }
                        else
                        {
                            (selectedItem as ActionMenuItem).Execute();
                            Console.WriteLine("Press any key to return...");
                            Console.ReadKey();
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Press any key to try again...");
                    Console.ReadKey();
                }
            }
        }
    }
}
