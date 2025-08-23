using Exam02.ExamFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.QuestionFolder
{
    internal class TrueFalseQuestion : Question // inherit and implement abstarct Class Quesiton
    {
        #region Constractor

        public TrueFalseQuestion(string body, int mark, bool Answer,Exam exam) : base("Mark As True Or False", body, mark, exam)
        {
            QuestionType = QuestionTypeEnum.TrueFalse;

            AnswerList = new List<Answer>() // here is the creation of answers
            {
                new Answer("True",this),
                new Answer("False", this)
            };

            RightAnswer = (Answer ? AnswerList[0] : AnswerList[1])?.Clone(); // deep copy
        }
        #endregion

        #region Methods


        public override void ShowQuestion()
        {
            if (AnswerList != null)
            {
                Console.WriteLine(base.ToString());

                // print answers true or false
                foreach (Answer answer in AnswerList)
                {
                    Console.WriteLine($"{answer.ToString()}");
                }

                do
                {
                    Console.WriteLine("Enter Your Answer");
                    if (bool.TryParse(Console.ReadLine(), out bool choice)) // take boolean input
                    {
                        //if (UserAnswer?.AnswerText == RightAnswer?.AnswerText) // before overload ==
                        //if (UserAnswer == RightAnswer) // after overload == // need to check nulls to hide warnings   
                        UserAnswer = (choice ? AnswerList[0] : AnswerList[1])?.Clone(); // deep copy
                        if (UserAnswer?.Equals(RightAnswer) ?? false && Exam.ExamRunning) // if time end the answer is false even the user answer is true
                            Exam.UserExamGrade += Mark;
                        break;
                    }
                    else
                    {
                        if (Exam.ExamRunning) // to prevetn printin warning message
                        {
                            Console.WriteLine("Warning: You Choice None This is A False Answer, Enter 0 to Rechoose");
                            if (int.TryParse(Console.ReadLine(), out int reChoice) && reChoice == 0)
                            {
                                continue;
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                } while (Exam.ExamRunning); // display question while time not end
            }
        }
            #endregion
    }
}
