using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public Exam Exam { get; set; }

        public Subject(int subjectId, string subjectName)
        {
            SubjectId = subjectId;
            SubjectName = subjectName;

            if(subjectId <=0) 
                throw new ArgumentException("SubjectId must be greater than 0.");

            if(string.IsNullOrWhiteSpace(subjectName))
                throw new ArgumentException("SubjectName cannot be null or empty.");
        }

        public override string ToString() => $"[{SubjectId}] {SubjectName}";

    }
}
