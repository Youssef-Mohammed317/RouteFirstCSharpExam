using Exam02.ExamFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.QuestionFolder
{
    internal abstract class Question // this is abstract because we want to specify the type of question at the creation and want Childs to Have Methods Called by Parent Reference (you got it)
    {
        #region Static Members
        private static int counter_id = 0; // as identity For Generates IDs
        #endregion

        #region Attributes
        private int mark; // make it private to set it by own prop with validation
        #endregion

        #region Main Properites
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark // some validation for Mark Prop
        {
            get
            {
                return mark;
            }
            set
            {
                if (value > 0 && value <= 10) mark = value;
            }
        }
        public int QuestionID { get; private set; } // only Get, private set => Setting by The class it self by counter_id
        public int ExamID { get { return Exam.ExamID; } }// only Get by Navigation Property (Exam)

        #endregion

        #region Navigation Properites

        public Exam Exam { get; set; }
        public List<Answer>? AnswerList { get; set; }
        public Answer? RightAnswer {  get; set; }

        #endregion

        #region Helper Properites
        public Answer? UserAnswer {  get; set; }
        public QuestionTypeEnum QuestionType { get; protected set; } // protected to allow Childs of this class to set the type and specifiy the type by user
        public bool IsSolvingTrue { get; set; } // helping prop to calc Grade of the Exam and User Grade

        #endregion

        #region Constractor
        protected Question(string header, string body, int mark,Exam exam) // protected => to allow Childs to Inherit it and Chaninig with id
                                                                           // Can't be public becouse this is an abstract class can't create obj from it
        {
            QuestionID = ++counter_id; // Auto Set ID
            Header = header;
            Body = body;
            Mark = mark;
            Exam = exam;
            IsSolvingTrue = false; // default value of the User Answer
        }
        #endregion

        #region Methods
        public override string ToString() // Method to Print Header and body of the Question
        {
            return $"{Header} ({Mark} Marks):\n{Body}";
        }
        public abstract void ShowQuestion(); // this method is abstract to force Childs to Override it and Exist In This Class to Allow Reference form this class To call it based on child functionality
        #endregion
    }
}
