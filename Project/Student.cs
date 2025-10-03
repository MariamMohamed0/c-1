using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class Student
    {
        public string Name { get; set; }
        public Student(string name)
        {
            Name = name;
        }
        public void OnStart(object? sender, ExamMessage e)
        {
            Console.WriteLine(e.Message);
        }
    }
}
