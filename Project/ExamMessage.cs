using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class ExamMessage : EventArgs
    {
        public string Message { get;}
        public ExamMessage(string message)
        {
            Message = message;
        }
    }
    
    
}
