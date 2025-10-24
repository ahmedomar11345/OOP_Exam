using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Classes
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(int timeOfExam, int numberOfQuestions, Subject subject) : base(timeOfExam, numberOfQuestions, subject)
        {
        }

        public override void DisblayExam()
        {
            Console.WriteLine($"Final Exam For {Subject.SubjectName} - Time : {Time} - Num Of Question : {NumberOfQuestions} ");

            foreach (Question question in Questions)
            {
                question.DisplayQuestion();
                Console.WriteLine();
            }
            Console.WriteLine("****************************************");
            Console.WriteLine("=============== Answers ================");
            Console.WriteLine("****************************************");
            foreach (Question question in Questions)
            {
                Console.WriteLine($"Question : {question.Body}");
                if(question.AnswerList is not null && question.RightAnswerId > 0 && question.RightAnswerId <= question.AnswerList.Length)
                {
                    Console.WriteLine($"Correct Answer : {question.AnswerList[question.RightAnswerId - 1].AnswerText}");
                }
                else
                {
                    Console.WriteLine("No Correct Answer.");
                }
            }
        }
    }
}
