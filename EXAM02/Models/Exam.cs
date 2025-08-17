using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02.Models
{
    public abstract class Exam
    {
        public int Time { get; set; }
        public int NumberOfQuestions => Questions.Count;
        public List<Question> Questions { get; set; } = new List<Question>();

        protected Exam(int time)
        {
            Time = time;

            if(time <= 0) throw new ArgumentException("Time must be greater than 0.");
        }

        public abstract void ShowExam();


        public int Evaluate()
        {
            int score = 0;

            foreach (var question in Questions)
            {
                if (question is MCQQuestion mCQQuestion)
                {
                    if(mCQQuestion.UserAnswerId == mCQQuestion.RightAnswerId)
                        score += mCQQuestion.Mark;
                }
                else if (question is TrueOrFalseQuestion trueOrFalseQuestion)
                {
                    if(trueOrFalseQuestion.UserAnswerId ==trueOrFalseQuestion.RightAnswerId)
                        score += trueOrFalseQuestion.Mark;
                }
            }
            return score;
        }
    }
}
