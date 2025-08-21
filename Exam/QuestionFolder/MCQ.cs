using Exam02.ExamFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.QuestionFolder
{
    internal class MCQ : Question
    {
        public int NumberOfChoices { get; set; }
        public MCQ(string body, int mark, int numberOfChoices,Exam exam) : base("Choose The Correct Answer", body, mark, exam)
        {
            QuestionType = QuestionTypeEnum.MCQ;
            AnswerList = new List<Answer>();
            NumberOfChoices = numberOfChoices;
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

        public void CreateAnswers()
        {
            Console.WriteLine(base.ToString());
            for(int i = 0; i< NumberOfChoices; i++)
            {
                do
                {
                    Console.WriteLine($"Enter Choice Number {i + 1}");
                    Console.Write("\t");
                    string str = Console.ReadLine() ?? "";
                    if (str != null && str != "")
                    {
                        AnswerList?.Add(new Answer(str, this));
                        break;
                    }
                } while (true);
            }
            do
            {
                Console.WriteLine("Enter The Number of The Right Answer");
                Console.Write("\t");
                int num;
                if (int.TryParse(Console.ReadLine(),out num) && AnswerList?.Count >= num - 1  && num - 1  > 0)
                {
                    RightAnswer = AnswerList[num - 1];
                    break;
                }
            } while (true);
        }
    }
}
