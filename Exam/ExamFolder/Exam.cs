using Exam02.QuestionFolder;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Timer = System.Timers.Timer;

namespace Exam02.ExamFolder
{
    internal abstract class Exam 
    {
        private static int counter_id = 0;

        public int ExamID { get; private set; }
        public int TimeInMinutes { get; set; }
        public Stopwatch Stopwatch { get; set; }
        public int QuestionNumber { get; set; }
        public ExamTypeEnum ExamType { get; protected set; }
        public int SubjectID { get { return Subject.SubjectID; } }
        public Subject Subject { get; set; }

        public int ExamGrade { get; set; }
        public int UserExamGrade { get; set; }

        public bool ExamRunning { get; set; }

        protected Exam(int timeInMinutes, int questionNumber, Subject subject)
        {
            ExamID = ++counter_id;
            TimeInMinutes = timeInMinutes;
            QuestionNumber = questionNumber;
            Subject = subject;
            Stopwatch = new Stopwatch();
        }

        public override string ToString()
        {
            return $"Exam: Time In Minutes:{TimeInMinutes} \t Questions Number:{QuestionNumber} \t Subject:{Subject.SubjectName}";
        }
        public abstract void ShowExam();
        public abstract void ShowAnswers();
        public abstract void CreateQuestions();
        protected void SetQuestionBodyMark(out string Body, out int Mark)
        {
            do
            {
                Console.WriteLine("Please Enter The Body of The Question");

                Body = Console.ReadLine() ?? "";
                if (Body != null && Body != "")
                    break;
                else
                    Console.WriteLine("Error: You Enter An Empty String\n");
            } while (true);
            do
            {
                Console.WriteLine("Please Enter The Mark of The Question (1 -> 10)");

                if (int.TryParse(Console.ReadLine(), out Mark) && Mark > 0 && Mark <= 10)
                    break;
                else
                    Console.WriteLine("Error: Enter An Integer Number Between 1 and 10\n");

            } while (true);
        }
    }
}
