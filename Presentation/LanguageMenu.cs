using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Application.Dtos;

namespace TechHubSql.Presentation
{
    public partial class MainMenu
    {
        public void StackManagementMenu()
        {
            Console.WriteLine("...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. To Create Stack\n2. View Stacks\n3. Exit");
            string option = Console.ReadLine();
            if (option == "1")
            {
                CreateStack();
                StackManagementMenu();
            }
            else if (option == "2")
            {
                ViewStacks();
                StackManagementMenu();
            }
            else if (option == "3")
            {
                AdminStart();
            }
            else
            {
                Console.WriteLine("Invalid option");
            }
        }

        public void CreateStack()
        {
            Console.WriteLine("Enter Stack name: ");
            string stackName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(stackName))
            {
                Console.WriteLine("Enter a valid input");
                stackName = Console.ReadLine();
            }
            CreateLanguageRequestModel languageRequest = new CreateLanguageRequestModel(stackName)
            {
                 Name = stackName
            };
            var response = languageService.Create(languageRequest);
            if (response == null)
            {
                Console.WriteLine("Stack creation unsuccessful");
            }
            else
            {
                Console.WriteLine("Stack created successfully");
            }
        }
        public void ViewStacks()
        {
            var response = languageService.GetLanguages();
            foreach (var item in response)
            {
                Console.WriteLine($"{item.Id}\t{item.Name}");
            }
        }
    }
}