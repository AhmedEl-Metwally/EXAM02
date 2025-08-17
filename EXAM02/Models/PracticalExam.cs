using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02.Models
{
    public class PracticalExam : Exam
    {
        public PracticalExam(int time) : base(time)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine("=== Practical Exam ===");

            foreach (var question in Questions)
            {
                question.Display();
                Console.WriteLine("Your Answer: ");

                int answer = int.TryParse(Console.ReadLine(), out answer) ? answer : -1;

                Console.WriteLine($"Correct Answer: {question.RightAnswerId}\n");
            }

        }
    }
}
