using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class PracticeExam:Exam<Question>
    {
        public PracticeExam(int time,Subject subject) : base(time ,subject){}
        public override void ShowExam()
        {
            Console.WriteLine($"Practice Exam - {Subject.Name}");
            foreach(var q in QuestionAnswer)
            {
                q.Key.Display();
                foreach (var i in q.Value)
                {
                    Console.WriteLine($"{i.Text}" + (i.IsCorrect ? "(Correct)" : ""));
                }
            }
        }
    }
}
