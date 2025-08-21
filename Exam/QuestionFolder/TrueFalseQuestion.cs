using Exam02.ExamFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.QuestionFolder
{
    internal class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string body, int mark, bool Answer,Exam exam) : base("Mark As True Or False", body,mark, exam)
        {
            QuestionType = QuestionTypeEnum.TrueFalse;

            AnswerList = new List<Answer>()
            {
                new Answer("True",this),
                new Answer("False", this)
            };

            RightAnswer = Answer ? AnswerList[0] : AnswerList[1];
        }

        public override void ShowQuestion()
        {
            Console.WriteLine(base.ToString());

            if(AnswerList != null)
            foreach (Answer answer in AnswerList)
            {
                    Console.WriteLine($"\t{answer.ToString()}");
                }
        }
    }
}
