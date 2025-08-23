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
            if (AnswerList != null)
            {
                Console.WriteLine(base.ToString());

                foreach (Answer answer in AnswerList)
                {
                    Console.WriteLine($"{answer.ToString()}");
                }

                do
                {
                    Console.WriteLine("Enter Your Answer");
                    if (bool.TryParse(Console.ReadLine(), out bool choice))
                    {
                        
                        UserAnswer = (choice ? AnswerList[0] : AnswerList[1]);
                        if (UserAnswer?.AnswerText == RightAnswer?.AnswerText && Exam.ExamRunning)
                        {
                            IsSolvingTrue = true;
                        }
                        break;
                    }
                    else
                    {
                        if (Exam.ExamRunning)
                        {
                            Console.WriteLine("Warning: You Choice None This is A False Answer, Enter 0 to Rechoose");
                            if (int.TryParse(Console.ReadLine(), out int rechoice) && rechoice == 0)
                            {
                                continue;
                            }
                            else
                            {
                                IsSolvingTrue = false;
                                break;
                            }
                        }
                    }
                } while (Exam.ExamRunning);
            }
        }
    }
}
