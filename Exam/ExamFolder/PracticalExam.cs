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
        public List<MCQ> MCQs { get; set; }
        public PracticalExam(int timeInMinutes, int questionNumber, Subject subject) : base(timeInMinutes, questionNumber, subject)
        {
            MCQs = new List<MCQ>();
            ExamType = ExamTypeEnum.Practical;
        }
        public override string ToString()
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
                Console.WriteLine("Practical Exam (Only MCQ)");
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

                MCQ.CreateAnswers();

                MCQs.Add(MCQ);
            } 
        }

        public override void ShowExam()
        {
            Console.WriteLine($"Practical {base.ToString()}");
            
            Console.WriteLine("MCQ Questions:");
            foreach (MCQ mcq in MCQs)
            {
                Console.WriteLine(mcq.ToString());
            }

            Console.WriteLine("----------------------- End of Exam --------------");
        }
    }
}
