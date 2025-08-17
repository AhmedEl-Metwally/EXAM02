using EXAM02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02.Interface
{
    public interface IExamService
    {
        void AssignExam(Subject subject , Exam exam);
        void StartExam(Subject subject );
    }
}
