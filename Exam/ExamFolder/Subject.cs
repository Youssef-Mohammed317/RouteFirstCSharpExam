using Exam02.QuestionFolder;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Exam02.ExamFolder
{

    internal class Subject
    {
        #region Static Members
        private static int counter_id = 0; // as identity For Generates IDs
        #endregion

        #region Main Properties
        public int SubjectID {  get; private set; } // only Get, private set => Setting by The class it self by counter_id
        public string SubjectName { get; set; }

        #endregion

        #region Navigation Properites
        public Exam Exam { get; set; }
        #endregion

        #region Helper Properites
        public Thread? ExamThread { get; set; }
        public int TimerCounter { get; set; }
        #endregion

        #region Constractor
        public Subject(string subjectName)
        {
            SubjectID = ++counter_id;// Auto Set ID
            SubjectName = subjectName;
        }
        #endregion

        #region Methods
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
                    Exam.ExamRunning = true; // set the state of exam to running
                    TimerCounter = 0; //start counting

                    ExamThread = new Thread(() => { while (Exam.ExamRunning) { RunExam(); } }); // create a thread for run the exam
                                                                                                // this allow us to stop it from main thread
                                                                                                // if time end
                                                                                                // this is must take a delegate point to a void function so
                                                                                                // i use lambda expression to create an anonymous function
                                                                                                // and an infinite loop stops when the state of exam change  
                                                                                                // i Check for the exam state at many places at ShowExam()
                                                                                                // so if change state from main showExam ends So Quickly
                                                                                                // and the exam end 

                    Exam.Stopwatch.Start(); // start counting user time
                    ExamThread.Start(); // start the exam

                    while (Exam.ExamRunning)
                    {
                        Thread.Sleep(1000); // make main thread to sleep for 1 sec so we can make it wait the time of exam then force stopping
                        if (++TimerCounter == Exam.TimeInMinutes * 60) // using of prefix to increment then check
                                                                       // if you want to check stopping change (Exam.TimeInMinutes * 60) to a 10 seconds
                        {
                            Exam.ExamRunning = false;
                            Console.WriteLine("\n--------------------Time off--------------------");
                        }
                    }

                    Exam.Stopwatch.Stop();
                    Console.WriteLine("Wait 3 Seconds To Show The Answers.............");
                    Thread.Sleep(3000);
                    break;
                }
            } while (true);
        }

        private void RunExam()
        {
            Exam.ShowExam();
            if (Exam.ExamRunning)
                Console.WriteLine("\n--------------------End of Exam--------------------");
            Exam.ExamRunning = false;
        }

        public void ShowAnswers()
        {
            Console.Clear();
            Exam.ShowAnswers();
        }
        #endregion



    }
}
