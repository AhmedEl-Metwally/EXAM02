using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02.Models
{
    public class MCQQuestion : Question
    {

        public MCQQuestion(string header, string body, int mark, List<Answer> answers, int rightAnswerId) : base(header, body, mark)
        {
            if (answers == null || answers.Count < 2)
                throw new ArgumentException("Answers cannot be null and must contain at least two options.");

            if (!answers.Any(a => a.AnswerId == rightAnswerId))
                throw new ArgumentException("RightAnswerId must match one of the provided answers.");

            Answers = answers;
            RightAnswerId = rightAnswerId;
        }

        public override void Display()
        {
            Console.WriteLine($"{Header} ({Mark} Marks)\n{Body}");
            Answers.ForEach(a => Console.WriteLine(a));

            Console.WriteLine("Enter your choice (by AnswerId): ");
            if (int.TryParse(Console.ReadLine(), out int userChoice) && Answers.Any(a => a.AnswerId == userChoice))
                UserAnswerId = userChoice;
            
     
    }   }
}
