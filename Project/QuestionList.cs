using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class QuestionList: List<Question>
    {
        private string file;
        public QuestionList(string _file)
        {
            file = _file;
        }
        public new void Add(Question q) {
            base.Add(q);
            using (TextWriter writer = new StreamWriter(file)) {
                writer.WriteLine($"Header: {q.Header}");
                writer.WriteLine($"Body:{q.Body}");
                writer.WriteLine($"Marks: {q.Marks}");
                writer.WriteLine(q.Answers.Count);
                foreach(var i in q.Answers)
                {
                    writer.WriteLine(i.Text);
                    writer.WriteLine(i.IsCorrect);
                }
                writer.WriteLine("---------");
            }
        }


    }
}
