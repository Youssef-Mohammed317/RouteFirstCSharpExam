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
        public Answer UserAnswer { get; set; }
        public MCQ(string body, int mark, int numberOfChoices,Exam exam) : base("Choose The Correct Answer", body, mark, exam)
        {
            QuestionType = QuestionTypeEnum.MCQ;
            AnswerList = new List<Answer>();
            NumberOfChoices = numberOfChoices;
        }

        public void CreateAnswers()
        {
            Console.Clear();
            Console.WriteLine(base.ToString());
            for(int i = 0; i< NumberOfChoices; i++)
            {
                do
                {
                    bool flag = false;
                    Console.WriteLine($"Enter Choice Number {i + 1}");
                    string str = Console.ReadLine() ?? "";
                    if (str != null && str != "")
                    {
                        if (AnswerList?.Count > 0)
                        {

                            foreach (Answer ans in AnswerList)
                            {
                                if (ans.AnswerText == str)
                                {
                                    Console.WriteLine("\nError: This Choice Exist Before");
                                    flag = true;
                                }
                            }
                        }
                        if(!flag)
                        {
                            AnswerList?.Add(new Answer(str, this));
                            break;
                        }
                    }
                } while (true);
            }
            do
            {
                Console.WriteLine("Enter The Number of The Right Answer");
                int num;
                if (int.TryParse(Console.ReadLine(),out num) && AnswerList?.Count > num - 1  && num - 1  >= 0)
                {
                    RightAnswer = AnswerList[num - 1];
                    break;
                }else
                {
                    Console.WriteLine("Error: This Number Not Exist In Your Choices\n");
                }
            } while (true);
        }

        public override void ShowQuestion()
        {
            Console.Clear();
            if (AnswerList != null)
            {
                Console.WriteLine(base.ToString());

                for (int i = 0; i < AnswerList.Count; i++)
                {
                    Console.WriteLine($"{i+1} - {AnswerList[i].ToString()}");
                }


                do
                {
                    Console.WriteLine("Enter The Number of your Choice");
                    
                    if (int.TryParse(Console.ReadLine(), out int choice) && choice - 1 >= 0 && choice - 1 < AnswerList.Count)
                    {
                        UserAnswer = AnswerList[choice - 1];
                        if (RightAnswer?.AnswerText == UserAnswer.AnswerText && Exam.ExamRunning)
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
                            if(int.TryParse(Console.ReadLine(), out int rechoice) && rechoice == 0)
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
