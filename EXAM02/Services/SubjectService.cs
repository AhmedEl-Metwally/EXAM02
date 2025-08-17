using EXAM02.Interface;
using EXAM02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02.Services
{
    public class SubjectService : ISubjectService
    {
        public Subject CreateSubject(int id, string name) =>new (id, name);

    }
}
