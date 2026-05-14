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
        public void InstructorStart()
        {
            Console.WriteLine("...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. Create assignment\n2. View assignments\n3. View student submission\n4. View Assignment Solution Details\n5. Update Assignment Submissions\n6. Go back");
            string option = Console.ReadLine();
            if (option == "1")
            {
                CreateAssignmentMenu();
                InstructorStart();
            }
            else if (option == "2")
            {
                ViewMyAssignments();
                InstructorStart();
            }
            else if (option == "3")
            {
                ViewAllStudentSubmission();
                InstructorStart();
            }
            else if (option == "4")
            {
                ViewAssignmentSolutionDetailsMenu();
                InstructorStart();
            }
            else if (option == "5")
            {
                UpdateStudentSubmission();
                InstructorStart();
            }
            else if (option == "6")
            {
                Start();
            }
            else
            {
                Console.WriteLine("Invalid option");
                InstructorStart();
            }
        }


        public void CreateAssignmentMenu()
        {
            Console.WriteLine("Select batch:");
            var batches = batchService.GetBatches();
            foreach (var item in batches)
            {
                Console.WriteLine($" {item.Id} {item.Name}");
            }
            int batchId = int.Parse(Console.ReadLine());
            Console.Write("Enter submission date: mm/dd/year: ");
            DateTime submissionDate = DateTime.Parse(Console.ReadLine());
            while (submissionDate < DateTime.UtcNow)
            {
                Console.Write("Enter a valid date: ");
                submissionDate = DateTime.Parse(Console.ReadLine());
            }
            Console.Write("Enter question path: ");
            string assignmentQuestion = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(assignmentQuestion))
            {
                Console.WriteLine("Enter a valid path");
                assignmentQuestion = Console.ReadLine();
            }
            AssignmentRequestModel assignmentRequest = new AssignmentRequestModel(batchId, assignmentQuestion, submissionDate);

            var response = assignmentService.CreateAssignment(assignmentRequest);
            if (response == null)
            {
                Console.WriteLine("Assignment already exist");
            }
            else
            {
                Console.WriteLine("Assignment created successfully");
            }
        }
        public void ViewMyAssignments()
        {
            var response = assignmentService.GetAssignmentsByInstructorId();
            if (response.Count == 0)
            {
                Console.WriteLine("You haven't created any assignments!");
            }
            else
            {
                foreach (var item in response)
                {
                    Console.WriteLine($"{item.Id} : {item.QuestionStoragePath}");
                }
            }
        }
        public void ViewAllStudentSubmission()
        {
            Console.WriteLine("Enter assignment id: ");
            int assignmentId = int.Parse(Console.ReadLine());
            var submission = submissionService.GetSubmissions(assignmentId);
            if (submission.Count == 0)
            {
                Console.WriteLine("Submissions not available");
            }
            else
            {
                foreach (var item in submission)
                {
                    Console.WriteLine($"{item.AssignmentId}\n{item.StudentId}\n{item.SolutionStoragePath}");
                }
            }
        }

        public void ViewAssignmentSolutionDetailsMenu()
        {
            Console.Write("Enter assignment id: ");
            if (!int.TryParse(Console.ReadLine(), out int assignmentId))
            {
                Console.WriteLine("Invalid input! (Assignment ID must be a number)");
                assignmentId = int.Parse(Console.ReadLine());
            }

            var response = submissionService.GetSubmissionById(assignmentId);
            var path = $"{response.SolutionStoragePath}.txt";
            var mySubmission = File.ReadAllLines(path);
            foreach (var item in mySubmission)
            {
                Console.WriteLine(item);
            }
        }

        public void UpdateStudentSubmission()
        {
            Console.WriteLine("Enter assignment id: ");
            if (!int.TryParse(Console.ReadLine(), out int studentAssignmentId))
            {
                Console.WriteLine("Invalid input, Assignment ID must be a number.");
                return;
            }

            Console.WriteLine("Enter submission score: ");
            if (!double.TryParse(Console.ReadLine(), out double score))
            {
                Console.WriteLine("Invalid input, Score must be a number.");
                return;
            }

            Console.WriteLine("Enter feedback: ");
            string feedback = Console.ReadLine();


            var model = new UpdateSubmissionRequestModel(score, feedback);
            var submission = submissionService.Update(studentAssignmentId, model);

            if (submission == null)
            {
                Console.WriteLine("Submission not found.");
            }
            else
            {
                Console.WriteLine($"Submission updated successfully!");
                Console.WriteLine($"Score: {submission.Score}");
                Console.WriteLine($"Feedback: {submission.Feedback}");
            }
        }
    }
}