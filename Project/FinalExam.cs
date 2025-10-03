using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class FinalExam:Exam<Question>
    {
        public FinalExam(int time, Subject subject):base(time, subject) { }

        public override void ShowExam()
        {
            Console.WriteLine($"[Final Exam - {Subject.Name}]");
            foreach (var i in QuestionAnswer)
            {
                i.Key.Display();
                foreach(var a in i.Value)
                {
                    Console.WriteLine($"{a.Text}"); ;
                }

            }
        }
    }
}
