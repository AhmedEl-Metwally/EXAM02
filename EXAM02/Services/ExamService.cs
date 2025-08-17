using EXAM02.Interface;
using EXAM02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02.Services
{
    public class ExamService : IExamService
    {
        public void AssignExam(Subject subject, Exam exam) => subject.Exam = exam;
     
        public void StartExam(Subject subject)
        {
            if(subject.Exam == null)
                throw new InvalidOperationException("Subject has no exam assigned");

            subject.Exam.ShowExam();

        }
    }
}
