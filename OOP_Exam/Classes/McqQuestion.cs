using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Classes
{
    public class McqQuestion : Question
    {
        public McqQuestion(string header, string body, int mark, Answer[] answers, int rightAnswerId): base(header, body, mark)
        {
            AnswerList = answers;
            RightAnswerId = rightAnswerId;
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"\n{Header} (MCQ) - (Mark: {Mark}) ");
            Console.WriteLine($"-{Body}");
            foreach(var answer in AnswerList?? Array.Empty<Answer>())
            {
                Console.WriteLine(answer);
            }
        }
    }
}
