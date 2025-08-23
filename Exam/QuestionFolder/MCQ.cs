using Exam02.ExamFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.QuestionFolder
{
    internal class MCQ : Question // inherit and implement abstarct Class Quesiton
    {
        #region Main Properites
        public int NumberOfChoices { get; set; }
        #endregion

        #region Helper Properites
        public Answer? UserAnswer { get; set; }
        #endregion

        #region Constractor
        public MCQ(string body, int mark, int numberOfChoices,Exam exam) : base("Choose The Correct Answer", body, mark, exam) // made Header Fixed String Because The video did it
                                                                                                                               // base for chaining
        {
            QuestionType = QuestionTypeEnum.MCQ; // specify the type
            AnswerList = new List<Answer>(); // create a list // if using array the code is (new Answer[numberOfChoices])
            NumberOfChoices = numberOfChoices;
        }
        #endregion

        #region Methods    
        public void CreateAnswers() // method to create answers of mcq question // not exist in Question because true false not need user answers
        {
            Console.Clear();
            Console.WriteLine(base.ToString());
            for(int i = 0; i< NumberOfChoices; i++)
            {
                do
                {
                    bool flag = false;
                    Console.WriteLine($"Enter Choice Number {i + 1}");
                    string str = Console.ReadLine()?.Trim() ?? "";
                    if (str != null && str != "")
                    {
                        if (AnswerList?.Count > 0)
                        {
                            // check if input answer exist before
                            foreach (Answer ans in AnswerList)
                            {
                                if (ans?.AnswerText?.ToLower() == str?.ToLower())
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
                if (int.TryParse(Console.ReadLine(),out num) && num - 1 < AnswerList?.Count && num - 1  >= 0)
                {
                    RightAnswer = AnswerList?[num - 1]?.Clone(); // here is deep copy new obj with the same data except the id
                    break;
                }else
                {
                    Console.WriteLine("Error: This Number Not Exist In Your Choices\n");
                }
            } while (true);
        }

        public override void ShowQuestion()
        {
            if (AnswerList != null)
            {
                // display the header and body
                Console.WriteLine(base.ToString());

                // display the answers
                for (int i = 0; i < AnswerList?.Count; i++)
                {
                    Console.WriteLine($"{i+1} - {AnswerList?[i].ToString()}");
                }

                do
                {
                    Console.WriteLine("Enter The Number of your Choice");
                    
                    if (int.TryParse(Console.ReadLine(), out int choice) && choice - 1 >= 0 && choice - 1 < AnswerList?.Count)
                    {
                        UserAnswer = AnswerList?[choice - 1]?.Clone(); // deep copy for user answer

                        //if (UserAnswer?.AnswerText == RightAnswer?.AnswerText) // before overload ==
                        //if (UserAnswer == RightAnswer) // after overload == // need to check nulls to hide warnings      
                        if (UserAnswer?.Equals(RightAnswer) ?? false && Exam.ExamRunning) // so choose equals has default of false and check nulls                                                            // if time end the answer is false even the user answer is true
                                Exam.UserExamGrade += Mark;
                        break;
                    }
                    else
                    {
                        if (Exam.ExamRunning)
                        {
                            Console.WriteLine("Warning: You Choice None This is A False Answer, Enter 0 to Rechoose");
                            if(int.TryParse(Console.ReadLine(), out int reChoice) && reChoice == 0)
                            {
                                continue;
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                } while (Exam.ExamRunning); // take data from user while the time is not end
            }
            
        }

        #endregion
    }
}
