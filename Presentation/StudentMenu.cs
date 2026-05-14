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
        public void StudentStart()
        {
            Console.WriteLine(@"...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. View assignments\n2. Submit assignment\n3. View assignment Details\n4. Exit");
            string option = Console.ReadLine();
            if (option == "1")
            {
                ViewAssignmentMenu();
                StudentStart();
            }
            else if (option == "2")
            {
                SubmitAssignmentMenu();
                StudentStart();
            }
            else if (option == "3")
            {
                ViewAssignmentDetailsMenu();
                StudentStart();
            }
            else if (option == "4")
            {
                Start();
            }
            else
            {
                Console.WriteLine("Incorrect input");
                StudentStart();
            }
        }
        public void ViewAssignmentMenu()
        {
            var response = assignmentService.GetAssignmentsByBatchId();
            if (response.Count == 0)
            {
                Console.WriteLine("Assignment not available for your batch!");
            }
            else
            {
                foreach (var item in response)
                {
                    Console.WriteLine($"Assignment submitted successfully!");
                    Console.WriteLine($"{item.Id} : {item.QuestionStoragePath}");   
                }
            }
        }
        public void ViewAssignmentDetailsMenu()
        {
            Console.Write("Enter assignment id: ");
            if (!int.TryParse(Console.ReadLine(), out int assignmentId))
            {
                Console.WriteLine("Inalid input! (Assignment ID must be a number)");
                assignmentId = int.Parse(Console.ReadLine());
            }

            var response = assignmentService.GetAssignment(assignmentId);
            var path = $"{response.QuestionStoragePath}.txt";
            var asd = File.ReadAllLines(path);
            foreach (var item in asd)
            {
                Console.WriteLine(item);
            }
        }
        public void SubmitAssignmentMenu()
        {
            Console.Write("Enter assignment id: ");
            if (!int.TryParse(Console.ReadLine(), out int assignmentId))
            {
                Console.WriteLine("Inalid input! (Assignment ID must be a number)");
                assignmentId = int.Parse(Console.ReadLine());
            }
            Console.Write("Enter assignment solution: ");
            string assignmentSolution = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(assignmentSolution))
            {
                Console.WriteLine("Enter a valid name");
                assignmentSolution = Console.ReadLine();
            }

            SubmissionRequestModel submissionRequest = new SubmissionRequestModel(assignmentId, assignmentSolution);

            var response = submissionService.CreateSubmission(submissionRequest);
            if (response == null)
            {
                Console.WriteLine("You haven't submitted");
            }
            else
            {
                Console.WriteLine($"{response.AssignmentId} : {response.SolutionStoragePath}");
            }
        }
    }
}