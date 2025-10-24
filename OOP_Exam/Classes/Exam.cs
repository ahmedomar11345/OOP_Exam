using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Classes
{
    public abstract class Exam : ICloneable
    {
        public int Time {  get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }
        public Subject Subject { get; set; }


        protected Exam(int timeOfExam, int numberOfQuestions, Subject subject)
        {
            Time = timeOfExam;
            NumberOfQuestions = numberOfQuestions;
            Questions = new Question[numberOfQuestions];
            Subject = subject;
        }


        public abstract void DisblayExam();

        public object Clone()
        {
            Question[] cloneQuestions = new Question[Questions.Length];
            for(int i=0; i< Questions.Length; i++)
            {
                cloneQuestions[i] = (Question)Questions[i].Clone();
            }
            Exam cloneExam = (Exam)MemberwiseClone();

            cloneExam.Questions = cloneQuestions;
            return cloneExam;
        }
    }
}
