using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class ChooseAllQuestion:Question
    {
        public ChooseAllQuestion(string header,string body , int marks):base(header, body, marks) { }
        public override void Display()
        {
            Console.WriteLine($"{Header} ({Marks} Marks)");
            Console.WriteLine(Body);
            for (int i = 0; i < Answers.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Answers[i].Text}");
            }
        }
    }
}
