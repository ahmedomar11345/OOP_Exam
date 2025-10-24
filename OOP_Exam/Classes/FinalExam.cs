using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Classes
{
    public class FinalExam : Exam
    {
        public FinalExam(int time , int numberOfQuestion, Subject subject) : base(time, numberOfQuestion, subject) 
        {
        }
        public override void DisblayExam()
        {
            int totalGrade = 0;
            foreach (var question in Questions)
            {
                if (question is not null )
                {
                    totalGrade += question.Mark;
                }
            }
            Console.WriteLine($"Final Exam For {Subject.SubjectName} - Time : ({Time})Minute  - Num Of Question : { NumberOfQuestions} \n Total Grade : {totalGrade} Marks");


            for (int i = 0; i < Questions.Length; i++)
            {
                var question = Questions[i];
                if (question is null) continue;

                Console.WriteLine($"\nQuestion #{i + 1}: ({question.Mark} Marks)");
                Console.WriteLine(question.Body);
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Answers:");

                
                foreach (var answer in question.AnswerList ?? Array.Empty<Answer>())
                {
                    Console.WriteLine($"  {answer}");
                }
                if (question.AnswerList is not null && question.RightAnswerId > 0 && question.RightAnswerId <= question.AnswerList.Length)
                {
                    Answer correctAnswer = question.AnswerList[question.RightAnswerId - 1];
                    Console.WriteLine($"Correct answer: {correctAnswer.AnswerText}");
                }
            }
            Console.WriteLine("=================End Of Exam=================");
        }

        
    }
}
