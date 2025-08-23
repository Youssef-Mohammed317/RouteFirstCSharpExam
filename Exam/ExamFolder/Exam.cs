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
    internal abstract class Exam  // this is abstract because we want to specify the type of question at the creation and want Childs to Have Methods Called by Parent Reference (you got it)
    {
        #region Static Members
        private static int counter_id = 0; // as identity For Generates IDs
        #endregion

        #region Main Properites
        public int ExamID { get; private set; } // only Get, private set => Setting by The class it self by counter_id
        public int TimeInMinutes { get; set; }
        public int QuestionNumber { get; set; }
        public int SubjectID { get { return Subject.SubjectID; } }// only Get by Navigation Property (Subject)

        #endregion

        #region Navigation Properites
        public Subject Subject { get; set; }

        #endregion

        #region Helper Properites
        public Stopwatch Stopwatch { get; set; } // to calc the user time
        public ExamTypeEnum ExamType { get; protected set; } // to set the type
        public int ExamGrade { get; set; } // calc the exam grade
        public int UserExamGrade { get; set; } // calc user grad
        public bool ExamRunning { get; set; } // point to exam starting and to stop it when time end

        #endregion


        #region Constractor

        protected Exam(int timeInMinutes, int questionNumber, Subject subject) // protected => to allow Childs to Inherit it and Chaninig with id
                                                                              // Can't be public becouse this is an abstract class can't create obj from it
        {
            ExamID = ++counter_id; // Auto Set ID
            TimeInMinutes = timeInMinutes;
            QuestionNumber = questionNumber;
            Subject = subject;
            Stopwatch = new Stopwatch();
        }
        #endregion

        #region Methods
        public override string ToString() // to return Exam info
        {
            return $"Exam: Time In Minutes:{TimeInMinutes} \t Questions Number:{QuestionNumber} \t Subject:{Subject.SubjectName}";
        }
        public abstract void ShowExam();  // this method is abstract to force Childs to Override it and Exist In This Class to Allow Reference form this class To call it based on child functionality
        public abstract void ShowAnswers(); // this method is abstract to force Childs to Override it and Exist In This Class to Allow Reference form this class To call it based on child functionality
        public abstract void CreateQuestions(); // this method is abstract to force Childs to Override it and Exist In This Class to Allow Reference form this class To call it based on child functionality
        protected void SetQuestionBodyMark(out string Body, out int Mark) // this method is common between The types of Exam so make it Here
        {
            do
            {
                Console.WriteLine("Please Enter The Body of The Question");

                Body = Console.ReadLine()?.Trim() ?? "";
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
        #endregion
    }
}
