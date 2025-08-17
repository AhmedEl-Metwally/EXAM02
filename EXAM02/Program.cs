using EXAM02.Interface;
using EXAM02.Models;
using EXAM02.Services;

namespace EXAM02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IExamService examService = new ExamService();
            IQuestionService questionService = new QuestionService();
            ISubjectService subjectService = new SubjectService();


            // === Example 1: Final Exam ===
            var subject1 = subjectService.CreateSubject(1, "C# Programming");
            var finalExam = new FinalExam(30);

            questionService.AddQuestion(finalExam, new TrueOrFalseQuestion("Q1", "C# is OOP?", 5, true));
            questionService.AddQuestion(finalExam, new MCQQuestion("Q2", "Best IDE?", 5,
                new List<Answer>
                {
                    new Answer(1, "Visual Studio"),
                    new Answer(2, "VS Code"),
                    new Answer(3, "Eclipse")
                }, 1));

            examService.AssignExam(subject1, finalExam);
            examService.StartExam(subject1);

            Console.WriteLine("\n==============================\n");

            // === Example 2: Practical Exam ===
            var subject2 = subjectService.CreateSubject(2, "SQL Basics");
            var practicalExam = new PracticalExam(20);

            questionService.AddQuestion(practicalExam, new MCQQuestion("Q1", "Which SQL command is used to retrieve data?", 5,
                new List<Answer>
                {
                    new Answer(1, "INSERT"),
                    new Answer(2, "SELECT"),
                    new Answer(3, "DELETE")
                }, 2));

            examService.AssignExam(subject2, practicalExam);
            examService.StartExam(subject2);


            Console.WriteLine("\n==============================\n");

            // ===== Summary =====
            int finalGrade = finalExam.Evaluate();  

            Console.WriteLine("=== Summary ===");
            Console.WriteLine($"Final Exam Grade: {finalGrade}/{finalExam.Questions.Sum(q => q.Mark)}");
            Console.WriteLine("Practical Exam Completed (Check Correct Answers Above)");



            Console.ReadKey();

        }
    }
}


