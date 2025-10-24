using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Classes
{
    public class Subject : ICloneable
    {
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public Exam? SubjectExam { get; set; }
        public Subject(int id , string name) {
            SubjectId = id;
            SubjectName = name;
        }
        public Exam CreateFinalExam(int time , int numberOfQuestions)
        {
            SubjectExam = new FinalExam(time, numberOfQuestions, this);
            return SubjectExam;
        }
        public Exam CreatePracticalExam(int time , int numberOfQuestions)
        {
            SubjectExam = new PracticalExam (time, numberOfQuestions, this);
            return SubjectExam;
        }
        public object Clone()
        {

            Subject cloneSub = (Subject)MemberwiseClone();
            if(SubjectExam is not null)
            {
                cloneSub.SubjectExam = (Exam)SubjectExam.Clone();
            }
            return cloneSub;
        }
        public override string ToString()
        {
            return $"Subject Id: ({SubjectId}) Subject Name: {SubjectName}";
        }
    }
}
