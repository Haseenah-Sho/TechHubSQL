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
        IAssignmentService assignmentService = new AssignmentService();
        IBatchService batchService = new BatchService();
        IInstructorService instructorService = new InstructorService();
        ILanguageService languageService = new LanguageService();
        IStudentService studentService = new StudentService();
        ISubmissionService submissionService = new SubmissionService();
        IUserService userService = new UserService();
        
        public void Start()
        {
            Console.WriteLine("Welcome to code learners hub");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("Select: \n 1. To Register\n 2. To Login\n 3. Quit");
            string option = Console.ReadLine();
            if (option == "1")
            {
                RegisterMenu();
                Start();
            }
            else if (option == "2")
            {
                Login();
            }
            else if (option == "3")
            {
                Console.WriteLine("thanks");
            }
            else
            {
                Console.WriteLine("Invalid input");
                Start();
            }
        }

        public void Login()
        {
            Console.WriteLine("Welcome to code learners hub");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.Write("Enter email: ");
            string email = ReadEmail();

            Console.Write("Enter password: ");
            string password = ReadPassword();

            LoginRequestModel loginRequest = new LoginRequestModel(email, password);
            var response = userService.Login(loginRequest);
            if (response == null)
            {
                Console.WriteLine("Invalid credentials");
                Start();
            }
            else
            {
                Console.WriteLine("Login successful");
                if (response.Role == "app_MD")
                {
                    AdminStart();
                }
                if (response.Role == "app_Student")
                {
                    StudentStart();
                }
                if (response.Role == "Instructor")
                {
                    InstructorStart();
                }
            }
        }

        public void RegisterMenu()
        {
            Console.Write("Enter name: ");
            string name = Console.ReadLine();
            while(string.IsNullOrWhiteSpace(name))
            {
                Console.Write("Enter a valid name: ");
                name = Console.ReadLine();
            }
            Console.Write("Enter phone number: ");
            string phoneNo = Console.ReadLine();
            while(string.IsNullOrWhiteSpace(name) || phoneNo.Length != 11)
            {
                Console.WriteLine("Invalid phone number! (phone number must be up to 11 digits)");
                Console.Write("Enter phone number: ");
                phoneNo = Console.ReadLine();
            }
            Console.Write("Enter address: ");
            string address = Console.ReadLine();
            Console.Write("Enter email: ");
            string email = ReadEmail();
            Console.Write("Enter password: ");
            string password = ReadPassword();

            var batches = batchService.GetBatches();
            Console.WriteLine("Select batch");
            foreach (var item in batches)
            {
                Console.WriteLine($" {item.Id} : {item.Name}");
            }
            int batchId = int.Parse(Console.ReadLine());
            RegisterStudentRequestModel studentRequest = new RegisterStudentRequestModel(email, password, name, phoneNo, address);
            var response = studentService.Register(studentRequest);
            if (response == null)
            {
                Console.WriteLine("Already exists");
            }
            else
            {
                Console.WriteLine("Registration successful!");
            }
        }
    }
}