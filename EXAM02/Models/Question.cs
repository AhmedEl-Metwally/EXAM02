using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02.Models
{
    public abstract class Question
    {
        public string Header { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public int Mark { get; set; }
        public List<Answer> Answers { get; set; } = new List<Answer>();
        public int RightAnswerId { get; set; }
        public int? UserAnswerId { get; set; }


        public Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;

            if(string.IsNullOrWhiteSpace(header))
                throw new ArgumentException("Header cannot be null or empty.");

            if(string.IsNullOrWhiteSpace(body))
                throw new ArgumentException("Body cannot be null or empty.");

            if(mark <=0)
                throw new ArgumentException("Mark must be greater than 0.");
        }

        public abstract void Display();

    }
}
