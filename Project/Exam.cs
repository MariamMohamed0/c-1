using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
  
    internal abstract class Exam<t> : IComparable<Exam<t>>, ICloneable where t : Question
    {
        public int Time { get; set; }
        public Subject Subject { get; set; }

        public ExamMode Mode { get; set; }

        public Dictionary<t,AnswerList> QuestionAnswer {  get; set; }

        public event EventHandler<ExamMessage> ExamStarted;
        protected   Exam(int time ,Subject subject)
        {
            Time = time;
            Subject = subject;
            Mode = ExamMode.Queued;
            QuestionAnswer = new Dictionary<t,AnswerList>();
        }
        public void ChangeMode(ExamMode mode)
        {
            Mode= mode;
            if(Mode == ExamMode.Starting)
            {
                OnStart(new ExamMessage ($"Exam for {Subject.Name}"));
            }
        }
        protected virtual void OnStart(ExamMessage e)
        {
            ExamStarted.Invoke(this, e);
        }
        public abstract void ShowExam();
        public object Clone()
        {
           return this.MemberwiseClone();
        }
        public int CompareTo(Exam<t> other)
        {
           return QuestionAnswer.Count.CompareTo(other.QuestionAnswer.Count);
        }

        public override string ToString()
        {
           return  $"Exam: {Subject}, Questions: {QuestionAnswer.Count}, Time: {Time}";
        }
        public override bool Equals(object obj)
        {
            if (obj is Exam<t> ex)
                return this.Subject?.Code == ex.Subject?.Code;
            return false;
        }
        public override int GetHashCode()
        {
            return Subject.Code.GetHashCode();
        }
    }
}
