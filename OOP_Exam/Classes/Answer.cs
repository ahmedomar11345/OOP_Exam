using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Classes
{
    public class Answer : ICloneable , IComparable<Answer>
    {
        public int AnswerId { get; set; }
        public string? AnswerText { get; set; }

        public Answer (int answerId, string? answerText)
        {
            AnswerId = answerId;
            AnswerText = answerText;
        }

        public override string ToString()
        {
            return $"{AnswerId}.{AnswerText}";
        }

        public object Clone()
        {
            return new Answer(AnswerId , AnswerText );
        }

        public int CompareTo(Answer? other)
        {
            if (other is not null)
            {
                return AnswerId.CompareTo(other.AnswerId);
            }else
                return 1;
        }
    }
}
