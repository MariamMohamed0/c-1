using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    public abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; }

        public AnswerList Answers { get; set; } = new AnswerList();

        protected Question(string header, string body, int marks)
        {
            Header = header;
            Body = body;
            Marks = marks;
        }
        public abstract void Display();
        public override string ToString()
        {
            return $"{Header} - {Marks} - {Body}";
        }
    }
}
