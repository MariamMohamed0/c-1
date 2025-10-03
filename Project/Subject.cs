using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class Subject
    {
        public string Name {  get; set; }
        public string Code {  get; set; }

        public Subject(string name , string code) { 
            Name = name;
            Code = code;
        }
        public override string ToString() {
            return $"{Name} {Code}";
        }
    }
}
