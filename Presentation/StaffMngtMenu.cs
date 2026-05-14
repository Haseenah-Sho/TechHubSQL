using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Application.Dtos;
using TechHubSql.Application.Interfaces.IServices;
using TechHubSql.Application.Sevices;

namespace TechHubSql.Presentation
{
    public partial class MainMenu
    {
        public void StaffMgtMenu()
        {
            Console.WriteLine(@"...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. Register instructor\n2. View instructor details\n3. View all instructors\n4. Go Back\n5. Logout");
            string option = Console.ReadLine();
            if (option == "1")
            {
                RegisterInstructor();
                StaffMgtMenu();

            }
            else if (option == "2")
            {
                ViewInstructorDetails();
                StaffMgtMenu();

            }
            else if (option == "3")
            {
                ViewAllInstructors();
                StaffMgtMenu();

            }
            else if (option == "4")
            {
                AdminStart();
            }
            else if (option == "5")
            {
                Start();
            }
            else
            {
                Console.WriteLine("Invalid input");
                Start();
            }
        }

        public void RegisterInstructor()
        {
            Console.Write("Enter Email: ");
            string email = ReadEmail();
            Console.Write("Enter Password: ");
            string password = ReadPassword();
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Enter a valid name");
                name = Console.ReadLine();
            }
            Console.Write("Enter Phone Number: ");
            string phoneNo = Console.ReadLine();
            if (phoneNo.Length != 11)
            {
                Console.WriteLine("Invalid phone number! (phone number must be up to 11 digits)");
                Console.WriteLine("Enter phone number");
                phoneNo = Console.ReadLine();
            }
            var languages = languageService.GetLanguages();
            if (languages.Count == 0)
            {
                Console.WriteLine("No stack registered yet");
                StaffMgtMenu();
            }
            Console.WriteLine("Select Stack: ");
            foreach (var item in languages)
            {
                Console.WriteLine($" {item.Id} {item.Name}");
            }

            int langId = int.Parse(Console.ReadLine());

            RegisterInstructorRequestModel instructorRequest = new RegisterInstructorRequestModel(email, password, name, phoneNo);
            var response = instructorService.Register(instructorRequest);
            if (response == null)
            {
                Console.WriteLine("Registration failed");
            }
            else
            {
                Console.WriteLine("Instructor successfully registered");
            }
        }
        public void ViewInstructorDetails()
        {
            {
                string email;
                do
                {
                    Console.Write("Enter email: ");
                    email = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(email))
                    {
                        Console.WriteLine("Enter a valid email.");
                    }

                } while (string.IsNullOrWhiteSpace(email));

                var response = instructorService.GetInstructor(email);

                if (response == null)
                {
                    Console.WriteLine("Instructor not found.");
                }
                else
                {
                    Console.WriteLine($"Instructor Details: Name: {response.Name}\nEmail: {response.Email}\nPhone Number: {response.PhoneNo}");
                }
            }

        }
        public void ViewAllInstructors()
        {
            var instructor = instructorService.GetInstructors();
            if (instructor.Count == 0)
            {
                Console.WriteLine("Instructors not found.");
            }
            else
            {
                foreach (var item in instructor)
                {
                    Console.WriteLine($"{item.Id}\t{item.Name}\t{item.Email}\t{item.PhoneNo}");
                }
            }
        }

    }
}