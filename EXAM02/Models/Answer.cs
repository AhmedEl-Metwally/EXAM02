using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02.Models
{
    public class Answer
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; } = string.Empty;

        public Answer(int answerId, string answerText)
        {
            AnswerId = answerId;
            AnswerText = answerText;

            if (answerId <= 0)
                throw new ArgumentException("AnswerId must be greater than 0");

            if (string.IsNullOrWhiteSpace(answerText))
                throw new ArgumentException("AnswerText cannot be null or empty");

        }

        public override string ToString() => $"AnswerId: {AnswerId}, AnswerText: {AnswerText}";
    }
}



