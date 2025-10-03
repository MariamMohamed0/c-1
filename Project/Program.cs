using System.Security.Cryptography;

namespace Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject su1 = new Subject("c#", "c100");

            QuestionList ql1 = new QuestionList("question.txt");

            ChooseOneQuestion q1 = new ChooseOneQuestion("Q1", "Which keyword is used to create an object in C#?", 3);
            q1.Answers.Add(new Answer("new", true));
            q1.Answers.Add(new Answer("create", false));
            q1.Answers.Add(new Answer("make", false));

            TrueFalseQuestion q2 = new TrueFalseQuestion("Q2", "2 + 2 = 4?", 2);
            q2.Answers.Add(new Answer("True", true));
            q2.Answers.Add(new Answer("False", false));

            ChooseAllQuestion q3 = new ChooseAllQuestion("Q3", "Which are programming languages?", 4);
            q3.Answers.Add(new Answer("C#", true));
            q3.Answers.Add(new Answer("HTML", false));
            q3.Answers.Add(new Answer("Python", true));
            q3.Answers.Add(new Answer("CSS", false));


            ql1.Add(q1);
            ql1.Add(q2);
            ql1.Add(q3);



            PracticeExam pe1= new PracticeExam( 60,su1);
            FinalExam fe1 = new FinalExam(120, su1);

            pe1.QuestionAnswer.Add(q1, q1.Answers);
            pe1.QuestionAnswer.Add(q2, q2.Answers);
            pe1.QuestionAnswer.Add(q3, q3.Answers);

            fe1.QuestionAnswer.Add(q1, q1.Answers);
            fe1.QuestionAnswer.Add(q2, q2.Answers);
            fe1.QuestionAnswer.Add(q3, q3.Answers);

            Student s1 = new Student("mariam");
            Student s2 = new Student("mohamed");

            pe1.ExamStarted += s1.OnStart;
            pe1.ExamStarted += s2.OnStart;

            fe1.ExamStarted += s1.OnStart;
            fe1.ExamStarted += s2.OnStart;

            Console.WriteLine("Choose exam type to display: (1) Practice  (2) Final");
            var key = Console.ReadKey(true).KeyChar;

            if (key == '1')
            {
                pe1.ChangeMode(ExamMode.Starting); 
                pe1.ShowExam();                     
                pe1.ChangeMode(ExamMode.Finished); 
            }
            else
            {
                fe1.ChangeMode(ExamMode.Starting);
                fe1.ShowExam();
                fe1.ChangeMode(ExamMode.Finished);
            }

            var e = (Exam<Question>)pe1.Clone();
            Console.WriteLine( e.ToString());
            Console.WriteLine(pe1.CompareTo(fe1));
            Console.WriteLine(pe1.Equals(fe1));

        }
    }
}
