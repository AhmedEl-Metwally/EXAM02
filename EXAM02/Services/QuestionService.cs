using EXAM02.Interface;
using EXAM02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02.Services
{
    public class QuestionService : IQuestionService
    {
        public void AddQuestion(Exam exam, Question question)
        {
            if(exam == null || question == null) 
                throw new ArgumentNullException("Exam or question cannot be null");

            exam.Questions.Add(question);
        }
    }
}
