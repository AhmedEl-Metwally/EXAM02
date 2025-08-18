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

            Console.WriteLine("Enter Subject Id: ");
            int subjectId = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Subject Name: ");
            string subjectName = Console.ReadLine();

            var subject = subjectService.CreateSubject(subjectId,subjectName);

            Console.WriteLine("Enter Exam Duration (minutes): ");
            int time = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Exam Type (1 = Final, 2 = Practical): ");
            int examType = int.Parse(Console.ReadLine());

            Exam exam = examType ==1  ?  new FinalExam(time) : new PracticalExam(time);

            Console.WriteLine("How many questions? ");
            int questionCount = int.Parse(Console.ReadLine());

            for (int i = 1; i <= questionCount; i++)
            {
                Console.WriteLine($"\n--- Create Question {i} ---");
                Console.WriteLine("Enter Question Header: ");
                string header = Console.ReadLine();

                Console.WriteLine("Enter Question Body: ");
                string body = Console.ReadLine();

                Console.WriteLine("Enter Question Mark: ");
                int mark = int.Parse(Console.ReadLine());

                Console.WriteLine("Choose Question Type (1 = True/False, 2 = MCQ): ");
                int questionType = int.Parse(Console.ReadLine());

                if (questionType == 1)
                {
                    Console.WriteLine("Enter correct answer (1 = True, 2 = False): ");
                    int right = int.Parse(Console.ReadLine());

                    var question = new TrueOrFalseQuestion(header, body, mark, right == 1);
                    questionService.AddQuestion(exam, question);
                }
                else if (questionType == 2)
                {
                    List<Answer> answers = new List<Answer>();
                    Console.WriteLine("How many options? ");
                    int options = int.Parse(Console.ReadLine());

                    for (int j = 1; j <= options; j++)
                    {
                        Console.WriteLine($"Enter option {j}: ");
                        string optionText = Console.ReadLine();
                        answers.Add(new Answer(j,optionText));
                    }

                    Console.WriteLine("Enter correct Answer Id: ");
                    int rightAnswerId = int.Parse(Console.ReadLine());

                    var question = new MCQQuestion(header, body, mark, answers, rightAnswerId);
                    questionService.AddQuestion(exam, question);

                }
            }

            examService.AssignExam(subject, exam);

            Console.WriteLine("\n==============================\n");
            examService.StartExam(subject);

            Console.ReadKey();

        }
    }
}


