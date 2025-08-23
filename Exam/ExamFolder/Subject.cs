using Exam02.QuestionFolder;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Exam02.ExamFolder
{

    internal class Subject
    {
        private static int counter_id = 0;
        public int SubjectID {  get; set; }

        public string SubjectName { get; set; }

        public Exam Exam { get; set; }
        Stopwatch stopwatch {  get; set; }

        public Subject(string subjectName)
        {
            SubjectID = ++counter_id;
            SubjectName = subjectName;
        }

        public override string ToString()
        {
            return $"Subject:{SubjectName}";
        }

        public void CreateExam()
        {
            
            ExamTypeEnum ExamType;
            int TimeInMinutes;
            int NumberOfQuestions;
            
            do
            {
                Console.WriteLine("Please Enter The Type of The Exam (1 for Practical | 2 for Final)");

                if (ExamTypeEnum.TryParse(Console.ReadLine(), out ExamType) && (ExamType == ExamTypeEnum.Practical || ExamType == ExamTypeEnum.Final))
                    break;
                else 
                    Console.WriteLine("Error: Enter An Integer Number 1 or 2\n");
            } while (true);
            
            do
            {
                Console.WriteLine("Please Enter The Time For Exam (30 min to 180 min)");

                if (int.TryParse(Console.ReadLine(), out TimeInMinutes) && TimeInMinutes >= 30 && TimeInMinutes <= 180)
                    break;
                else
                    Console.WriteLine("Error: Enter An Integer Number Between 30 and 180\n");

            } while (true);
            
            do
            {
                Console.WriteLine("Please Enter The Number of Questions");

                if (int.TryParse(Console.ReadLine(), out NumberOfQuestions) && NumberOfQuestions > 0)
                    break;
                else
                    Console.WriteLine("Error: Enter An Integer Number > 0\n");
            } while (true);

            if (ExamType == ExamTypeEnum.Practical)
                Exam = new PracticalExam(TimeInMinutes, NumberOfQuestions, this);
            else
                Exam = new FinalExam(TimeInMinutes, NumberOfQuestions, this);

            Exam.CreateQuestions();  
        }
    
        public void StartExam()
        {
            
            do
            {
                Console.Clear();
                Console.WriteLine("Do You Want To Start The Exam (y/n)");
                string start = Console.ReadLine() ?? "n";
                if (start.Contains("y"))
                {
                    Exam.Stopwatch.Start();

                    bool running = true;
                    Thread ExamThread = new Thread(() => { while (running) { RunExam(out running); } });
                    ExamThread.Start();
                    Thread.Sleep(Exam.TimeInMinutes * 60 * 1000);
                    running = false;


                    Exam.Stopwatch.Stop();

                    Console.WriteLine("--------------------End of Exam--------------------");
                    Console.WriteLine("Press Any key to continue..................");
                    Console.ReadLine();
                    break;
                }                                    
            } while(true);
        }

        private void RunExam(out bool ExamNotEnded)
        {
            Exam.ShowExam();
            ExamNotEnded = false;
        }
        
        public void ShowAnswers()
        {
            Console.WriteLine(Exam.Stopwatch.Elapsed);
            Exam.ShowAnswers();
        }
    }
}
