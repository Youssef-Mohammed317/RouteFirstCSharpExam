using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.QuestionFolder
{
    internal class Answer : ICloneable<Answer>
    {
        #region Static Members
        private static int counter_id = 0; // as identity For Generates IDs
        #endregion

        #region Main Properites
        public int AnswerID { get; private set; } // only Get, private set => Setting by The class it self by counter_id
        public string AnswerText { get; set; }
        public int QuestionID { get { return Question.QuestionID; } } // only Get by Navigation Property (Question)
        #endregion

        #region Navigation Properites
        public Question Question { get; set; } // To Relate The Answer to A Specific Question
        #endregion

        #region Constructor
        public Answer(string answerText, Question question) // only One User Defined Constructor to Initlize it by Answer Text and Question 
        {
            AnswerID = ++counter_id; // Auto ID
            AnswerText = answerText;
            Question = question;
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return AnswerText;
        }

        public Answer Clone()
        {
            return new Answer(this.AnswerText,this.Question);
        }
        public override bool Equals(object? obj)
        {
            if (obj is Answer other)
            {
                return this?.AnswerText == other?.AnswerText;
            }

            return false;
        }
        public override int GetHashCode() // not needed to override only for warning
        {
            return base.GetHashCode();
        }

        #endregion

        #region operators overloading
        public static bool operator==(Answer left, Answer right) 
        {
            return left?.AnswerText?.ToLower() == right?.AnswerText?.ToLower();
        }
        public static bool operator!=(Answer left, Answer right)
        {
            return left?.AnswerText?.ToLower() != right?.AnswerText?.ToLower();
        }
        #endregion

    }
}
