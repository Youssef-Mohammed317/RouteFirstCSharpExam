using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.QuestionFolder
{
    internal class Answer
    {
        private static int counter_id = 0; // as identity
        public int AnswerID { get; private set; }
        public string AnswerText { get; set; }
        public Question Question { get; set; }
        public int QuestionID { get { return Question.QuestionID; } }
        public Answer(string answerText,Question question)
        {
            AnswerID = ++counter_id;
            AnswerText = answerText;
            Question = question;
        }
        public override string ToString()
        {
            return AnswerText;
        }
    }
}
