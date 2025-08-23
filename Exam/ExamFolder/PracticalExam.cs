using Exam02.QuestionFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.ExamFolder
{
    internal class PracticalExam : Exam
    {
        #region Main Properites
        public List<MCQ> MCQs { get; set; }
        #endregion

        #region Constractor

        public PracticalExam(int timeInMinutes, int questionNumber, Subject subject) : base(timeInMinutes, questionNumber, subject)
        {
            MCQs = new List<MCQ>(); // init the list of mcq questions if using array (new MCQ[questionNumber])
            ExamType = ExamTypeEnum.Practical; // set the type
        }
        #endregion

        #region Methods
        public override string ToString() // return the type of exam and his common props
        {
            return $"Practical {base.ToString()}";
        }
        public override void CreateQuestions()
        {
            string Body;
            int Mark;
            int NumberOfChoices;
            for (int i = 0; i < QuestionNumber; i++)
            {
                Console.Clear();
                Console.WriteLine("Set Practical Exam (Only MCQ)");
                MCQ MCQ;
                Console.WriteLine($"Set Question Number {{{i + 1}}}");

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

                MCQ.CreateAnswers(); // add answers to this question

                MCQs.Add(MCQ); // add to list
            } 
        }
        public override void ShowExam()
        {
            for (int i = 0; i < MCQs.Count; i++)
            {
                Console.Clear();
                Console.WriteLine(ToString());
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"Question Number {{{i + 1}}} (MCQ):");

                MCQs[i].ShowQuestion();

            }
        }

        public override void ShowAnswers()
        {
            Console.Clear();
            for (int i = 0; i < MCQs.Count; i++)
            {
                Console.WriteLine($"Question {i+1} : {MCQs[i]?.Body} ({MCQs[i]?.Mark} Marks)");
                Console.WriteLine($"You Entered : {MCQs[i]?.UserAnswer?.AnswerText ?? ""}");
                Console.WriteLine($"Right Answer : {MCQs[i]?.RightAnswer?.AnswerText ?? ""}");
                Console.WriteLine("-----------------------------------");
            }
            Console.WriteLine($"Your Time Is {{{Stopwatch.Elapsed}}}");
        }
        #endregion
    }
}
