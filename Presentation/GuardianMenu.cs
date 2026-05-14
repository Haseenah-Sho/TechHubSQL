using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Application.Dtos;

namespace TechHubSql.Presentation
{
    public partial class MainMenu
    {
        public void GuardianStart()
        {
            Console.WriteLine("...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. View student detail\n2. View student performance\n3. Go back");
            string option = Console.ReadLine();
            if (option == "1")
            {
                
            }
            else if (option == "2")
            {
                
            }
            else if (option == "3")
            {
                
            }
        }

        public void ViewStudentDetail()
        {
            Console.Write("Enter email: ");
            string email = ReadEmail();
            RegisterStudentResponseModel studentResponse = new RegisterStudentResponseModel(email);
            var response = instructorService.GetInstructor(email);
            if (response == null)
            {
                Console.WriteLine("Student not found");
            }
            else
            {
                Console.WriteLine($"Student's detail: \nName: {response.Name}\nEmail: {response.Email}\nPhone number: {response.PhoneNo}");
            }
        }
    }
}