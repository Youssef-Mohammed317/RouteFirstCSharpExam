using Exam02.QuestionFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.ExamFolder
{
    internal class FinalExam : Exam
    {
        public List<MCQ> MCQs { get; set; }

        public List<TrueFalseQuestion> TrueFalseQuestions { get; set; }

        public FinalExam(int timeInMinutes, int questionNumber, Subject subject) : base(timeInMinutes, questionNumber, subject)
        {
            MCQs = new List<MCQ>();
            TrueFalseQuestions = new List<TrueFalseQuestion>();
            ExamType = ExamTypeEnum.Final;
        }


        public override string ToString()
        {
            return $"Final {base.ToString()}";
        }
        public override void CreateQuestions()
        {
            QuestionTypeEnum QuestionType;
            string Body;
            int Mark;
            int NumberOfChoices;
            bool Answer;
            for (int i = 0; i < QuestionNumber; i++)
            {
                Console.Clear();
                Console.WriteLine("Final Exam (MCQ | TrueFalse)");

                do
                {
                    Console.WriteLine("Please Enter The Type of The Question (1 for MCQ | 2 for True False)");

                    if (QuestionTypeEnum.TryParse(Console.ReadLine(), out QuestionType) && (QuestionType == QuestionTypeEnum.MCQ || QuestionType == QuestionTypeEnum.TrueFalse))
                        break;
                    else
                        Console.WriteLine("Error: Enter An Integer Number 1 or 2\n");
                } while (true);

                Console.Clear();

                if(QuestionType == QuestionTypeEnum.MCQ)
                {
                    Console.WriteLine($"Set Question Number {{{i + 1}}} (MCQ)");

                    MCQ MCQ;

                    SetQuestionBodyMark(out Body, out Mark);

                    do
                    {
                        Console.WriteLine("Please Enter The Number of Choices of The Question (3 -> 5)");

                        if (int.TryParse(Console.ReadLine(), out NumberOfChoices) && NumberOfChoices >= 3 && NumberOfChoices <= 5)
                            break;
                        else
                            Console.WriteLine("Error: Enter An Integer Number Between 3 and 5\n");
                    } while (true);

                    MCQ = new MCQ(Body, Mark, NumberOfChoices, this);

                    MCQ.CreateAnswers();

                    MCQs.Add(MCQ);
                }
                else
                {
                    Console.WriteLine($"Set Question Number {{{i + 1}}} (True | False)");

                    TrueFalseQuestion question;

                    SetQuestionBodyMark( out Body,out Mark);
                    do
                    {
                        Console.WriteLine("Please Enter The Answer of The Question (True or False)");

                        if (bool.TryParse(Console.ReadLine(), out Answer))
                            break;
                        else
                            Console.WriteLine("Error: Enter A Boolean value True or False \n");

                    } while (true);

                    question = new TrueFalseQuestion(Body, Mark, Answer, this);

                    TrueFalseQuestions.Add(question);
                }
            }
        }
        
        public override void ShowExam()
        {
            Console.WriteLine($"Final {base.ToString()}");

            Console.WriteLine("\nMCQ Questions:");
            foreach (MCQ mcq in MCQs)
            {
                mcq.ShowQuestion();
                Console.WriteLine();
            }

            Console.WriteLine("True False Questions:");
            foreach (TrueFalseQuestion question in TrueFalseQuestions)
            {
                question.ShowQuestion();
                Console.WriteLine();
            }

            Console.WriteLine("-----------------------End of Exam--------------");
        }
    }
}
