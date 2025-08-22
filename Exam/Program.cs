using Exam02.ExamFolder;
using Exam02.QuestionFolder;

namespace Exam02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var sub1 = new Subject("OOP");
            sub1.CreateExam();
            sub1.StartExam();
            sub1.ShowAnswers();
        }
    }
}
