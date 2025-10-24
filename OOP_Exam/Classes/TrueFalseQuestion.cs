using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Classes
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header,string body, int mark ,int rightAnswerId): base(header, body, mark)
        {
            AnswerList = new Answer[]
            {
                new Answer(1,"True"),
                new Answer(2,"False")
            };
            RightAnswerId = rightAnswerId;
        }


        public override void DisplayQuestion()
        {
            Console.WriteLine($"\n{Header} (True/False) - (Mark: {Mark})");
            Console.WriteLine($"-{Body}");

            foreach(var answer in AnswerList ?? Array.Empty<Answer>())
            {
                Console.WriteLine(answer);
            }
        }
    }
}
