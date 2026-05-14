using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHubSql.Presentation
{
    public partial class MainMenu
    {
        public void AdminStart()
        {
            Console.WriteLine(@"...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. Language Mgt\n2. Batch Mgt\n3. Staff Mgt\n4. Logout");
            string option = Console.ReadLine();
            if (option == "1")
            {
                StackManagementMenu();
                AdminStart();
            }
            else if (option == "2")
            {
                BatchMgtMenu();
            }
            else if (option == "3")
            {
                StaffMgtMenu();
            }
            else if (option == "4")
            {
                Start();
            }
            else
            {
                Console.WriteLine("Invalid input");
                AdminStart();
            }
        }
    }
}