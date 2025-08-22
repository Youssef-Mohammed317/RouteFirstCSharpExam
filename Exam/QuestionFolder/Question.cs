using Exam02.ExamFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.QuestionFolder
{
    internal abstract class Question
    {

        private static int counter_id = 0;
        #region Attributes
        private int mark;
        #endregion

        #region Properites
        public int QuestionID { get; private set; }
        public int ExamID { get { return Exam.ExamID; } }
        public QuestionTypeEnum QuestionType { get; protected set; }

        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark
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
        public Exam Exam { get; set; }

        public List<Answer>? AnswerList { get; set; }

        public Answer? RightAnswer {  get; set; }
        public Answer UserAnswer {  get; set; }
        public bool IsSolvingTrue { get; set; }

        #endregion
        protected Question(string header, string body, int mark,Exam exam)
        {
            QuestionID = ++counter_id;
            Header = header;
            Body = body;
            Mark = mark;
            Exam = exam;
            IsSolvingTrue = false;
        }

        public override string ToString()
        {
            return $"{Header} ({Mark} Marks):\n{Body}";
        }

        public abstract void ShowQuestion();
    }
}
