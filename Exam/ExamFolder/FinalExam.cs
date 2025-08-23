using Exam02.QuestionFolder;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.ExamFolder
{
    internal class FinalExam : Exam
    {
        #region Main Properites
        public List<MCQ> MCQs { get; set; }
        public List<TrueFalseQuestion> TrueFalseQuestions { get; set; }

        #endregion

        #region Constractor

        public FinalExam(int timeInMinutes, int questionNumber, Subject subject) : base(timeInMinutes, questionNumber, subject) // chain with base
        {
            MCQs = new List<MCQ>();
            TrueFalseQuestions = new List<TrueFalseQuestion>();
            // if not done by list you have two options
            // 1- ask user the number of mcq questions and true false questions and init it by two array for each type
            /*
             * MCQs = new MCQ[];
             * TrueFalseQuestions = new TrueFalseQuestion[];
             * and take sizes with constractor and also didn't ask user the type of each question want to build it
            */
            // 2- make one array of Question and check the type every time you want a special prop of func of this type
            /*
             * for example
             * if(question is MCQ mcq) mcq.ShowAnswers()
             * if(question is TrueFalseQuestions TFQ) TFQ.ShowAnswers()
             */
            ExamType = ExamTypeEnum.Final;
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"Final {base.ToString()}"; // header of the exam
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
                Console.WriteLine($"Final Exam (MCQ | TrueFalse) Set Question Number {{{i + 1}}}");

                do
                {
                    Console.WriteLine("Please Enter The Type of The Question (1 for MCQ | 2 for True False)");

                    if (QuestionTypeEnum.TryParse(Console.ReadLine(), out QuestionType) && (QuestionType == QuestionTypeEnum.MCQ || QuestionType == QuestionTypeEnum.TrueFalse))
                        break;
                    else
                        Console.WriteLine("Error: Enter An Integer Number 1 or 2\n");
                } while (true);

                Console.Clear();

                if (QuestionType == QuestionTypeEnum.MCQ)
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

                    ExamGrade += Mark;

                    MCQ.CreateAnswers();

                    MCQs.Add(MCQ);
                }
                else
                {
                    Console.WriteLine($"Set Question Number {{{i + 1}}} (True | False)");

                    TrueFalseQuestion question;

                    SetQuestionBodyMark(out Body, out Mark);

                    do
                    {
                        Console.WriteLine("Please Enter The Answer of The Question (True or False)");

                        if (bool.TryParse(Console.ReadLine(), out Answer))
                            break;
                        else
                            Console.WriteLine("Error: Enter A Boolean value True or False\n");

                    } while (true);

                    question = new TrueFalseQuestion(Body, Mark, Answer, this);

                    ExamGrade += Mark;

                    TrueFalseQuestions.Add(question);
                }
            }
        }

        public override void ShowExam()
        {

            int i = 0;
            for (int j = 0; j < MCQs.Count && ExamRunning; j++)
            {
                Console.Clear();
                Console.WriteLine(ToString()); // header of the exam
                Console.WriteLine("--------------------------------------------------");

                Console.WriteLine($"Question Number {{{i++ + 1}}} (MCQ):"); // using of postfix uniry operator to print then increment

                MCQs[j].ShowQuestion();
            }

            for (int j = 0; j < TrueFalseQuestions.Count && ExamRunning; j++)
            {
                Console.Clear();
                Console.WriteLine(ToString()); // header of the exam
                Console.WriteLine("--------------------------------------------------");

                Console.WriteLine($"Question Number {{{i++ + 1}}} (True | False):");// using of postfix uniry operator to print then increment

                TrueFalseQuestions[j].ShowQuestion();

            }

        }
        public override void ShowAnswers()
        {
            Console.Clear();
            for(int i = 0;i < QuestionNumber; i++)
            {
                for (int j = 0; j < MCQs.Count; j++)
                {
                    Console.WriteLine($"Question {i++ + 1} : {MCQs[j]?.Body ?? ""}");
                    Console.WriteLine($"You Entered : {MCQs[j]?.UserAnswer?.AnswerText ?? ""}");
                    Console.WriteLine($"Right Answer : {MCQs[j]?.RightAnswer?.AnswerText ?? ""}");
                    Console.WriteLine("------------------------------------");
                }
                for (int j = 0; j < TrueFalseQuestions.Count; j++)
                {
                    Console.WriteLine($"Question {i++ + 1} : {TrueFalseQuestions[j]?.Body}");
                    Console.WriteLine($"You Entered : {TrueFalseQuestions[j]?.UserAnswer?.AnswerText ?? ""}");
                    Console.WriteLine($"Right Answer : {TrueFalseQuestions[j]?.RightAnswer?.AnswerText ?? ""}");
                    Console.WriteLine("---------------------------------------");
                }
            }
            Console.WriteLine($"Your Grade Is {{{UserExamGrade}}} of {{{ExamGrade}}}");
            Console.WriteLine($"Your Time Is {{{Stopwatch.Elapsed}}}");
            Console.WriteLine("Thank You Press Any Key To End...........");
            Console.ReadLine();
        }

        #endregion


    }
}
