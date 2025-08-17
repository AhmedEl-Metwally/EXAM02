using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02.Models
{
    public class FinalExam : Exam
    {
        public FinalExam(int time) : base(time)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine("=== Final Exam ===");

            int total = 0;
            int grade = 0;

            foreach (var question in Questions)
            {
                question.Display();
                Console.WriteLine("Your Answer: ");

                int answer = int.TryParse(Console.ReadLine() , out answer) ? answer: -1;

                if(answer == question.RightAnswerId) grade += question.Mark;
                total += question.Mark;
            }
            Console.WriteLine($"Your Grade: {grade}/{total}");
        }
    }
}
