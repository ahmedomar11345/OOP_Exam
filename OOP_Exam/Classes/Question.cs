using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Classes
{
    public abstract class Question : ICloneable,IComparable<Question>
    {
        public string? Header { get; set; }
        public string? Body { get; set; }
        public int Mark {  get; set; }
        public Answer[]? AnswerList { get; set; }
        public int RightAnswerId { get; set; }

        public Question(string? header, string? body, int mark) { 
            Header = header;
            Body = body;
            Mark = mark;

        }

        public abstract void DisplayQuestion();

        public object Clone()
        {
            
            Answer[] cloneAnswers = new Answer[AnswerList?.Length??0];
            for (int i = 0; i < AnswerList?.Length; i++)
            {
                cloneAnswers[i] = (Answer)AnswerList[i].Clone();
            }

            
            Question cloneQuestion = (Question)MemberwiseClone();
            cloneQuestion.AnswerList = cloneAnswers;
            return cloneQuestion;
        }

        public int CompareTo(Question? other)
        {
            if (other is not null)
            {
                return Mark.CompareTo(other.Mark);
            } else 
            return 1;
        }
    }
}
