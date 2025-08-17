using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02.Models
{
    public class TrueOrFalseQuestion : Question
    {

        public TrueOrFalseQuestion(string header, string body, int mark , bool correctAnswer) : base(header, body, mark)
        {
            Answers.Add(new Answer(1, "True"));
            Answers.Add(new Answer(2, "False"));
            RightAnswerId = correctAnswer ? 1 : 2;
        }

        public override void Display()
        {
            Console.WriteLine($"{Header} ({Mark} Marks)\n{Body}");
            Answers.ForEach(a => Console.WriteLine(a));

            Console.WriteLine("Enter 1 for True or 2 for False: ");

            if (int.TryParse(Console.ReadLine(), out int userChoice) && (userChoice == 1 || userChoice == 2))
                UserAnswerId = userChoice;


        }
    }
}
