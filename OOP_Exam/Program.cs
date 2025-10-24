using OOP_Exam.Classes;
using System.Transactions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP_Exam
{
    internal class Program
    {
        public static int ReadInt(string message)
        {
            int number;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out number))
                {
                    return number; 
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }
        }

        public static int ReadInt(string message , int minNum , int maxNum) 
        {
            while (true)
            {
                int number = ReadInt(message);
                if(number >= minNum && number <= maxNum)
                {
                    return number;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }
        }

        public static string ReadString (string message)
        {
            while(true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();
                if(input?.Trim() is not null)
                {
                    return input;
                }
                else
                {
                    Console.WriteLine("Input cannot be Empty. Please Enter a valid Text.");
                }
            }
        }

        public static TrueFalseQuestion CreateTrueFalseQuestion()
        {
            string header = ReadString("Enter Question Header : ");
            string body = ReadString("Enter Question Body : ");
            int mark = ReadInt("Enter Question Mark : ", 1 ,100);
            int rightAnswer = ReadInt("Enter The ID of The Right Answer (1 for True, 2 for False): ",1,2);
            return new TrueFalseQuestion(header , body , mark,rightAnswer);
        }

        public static McqQuestion CreateMcqQuestion()
        {
            string header = ReadString("Enter Question Header : ");
            string body = ReadString("Enter Question Body : ");
            int mark = ReadInt("Enter Question Mark : ", 1, 100);

            int numberOfChoies = ReadInt("Enter The Number of Answer Choices : ",2,5);
            Answer[] answers = new Answer[numberOfChoies];
            for(int i=0; i< numberOfChoies; i++)
            {
                string answerText = ReadString($"Enter Text For Answer Choice : ");
                answers[i] = new Answer(i+1, answerText);
            }
            int rightAnswer = ReadInt($"Enter The ID of The Right Answer (1 to {numberOfChoies}) : ", 1, numberOfChoies);
            return new McqQuestion(header , body , mark,answers, rightAnswer);
        }

        public static Subject CreateSubject()
        {
            Console.WriteLine($"\n# Step 1: Create a Subject.");
            int subId = ReadInt("Enter Subject ID : ");
            string subName = ReadString("Enter Subject Name : ");
            return new Subject(subId, subName);
        }

        public static Exam CreateExam(Subject subject)
        {
            Console.WriteLine($"\n# Step 2: Choose The Exam Type.");
            Console.WriteLine("1. Final Exam.");
            Console.WriteLine("2. Practical Exam.");
            int examType = ReadInt("Enter Your Choice (1 or 2) : ",1,2);

            Console.WriteLine($"\n# Step 3: Configure The Exam.");
            int time = ReadInt("Enter the Time of the Exam (of minutes) : ", 5 , 180);
            int numOfQuestion = ReadInt("Enter the Number Of Question for your Exam : ",1,100);
            if(examType == 1)
            {
                return subject.CreateFinalExam(time, numOfQuestion);
            }
            else
            {
                Console.WriteLine("*(Practical exams only support MCQ questions)*");
                return subject.CreatePracticalExam(time, numOfQuestion);
            }
        }

        public static void ExamQuestion (Exam exam)
        {
            Console.WriteLine($"\n# Step 4: Add Questions.");
            for(int i=0; i < exam.NumberOfQuestions; i++)
            {
                Console.WriteLine($"\n* Adding Question #{i + 1}");
                Question questionAdd;

                if(exam is FinalExam)
                {
                    Console.WriteLine("Choose Question Type: ");
                    Console.WriteLine("1. True/False");
                    Console.WriteLine("2. MCQ");
                    int questionType = ReadInt("Enter Your Choice (1 or 2) : ",1,2);
                    if(questionType == 1)
                    {
                        questionAdd = CreateTrueFalseQuestion();
                    }
                    else
                    {
                        questionAdd = CreateMcqQuestion();
                    }
                }
                else
                {
                    
                    questionAdd = CreateMcqQuestion();
                }
                exam.Questions[i] = questionAdd;
                Console.WriteLine("Question Added Successfully!");
            }
        }

        public static void DisplayExam(Exam exam)
        {
            Console.WriteLine("****************************************");
            Console.WriteLine("======== Exam Creation Complete. ========");
            Console.WriteLine("****************************************");
            exam.DisblayExam();
        }

        static void Main(string[] args)
        {
            Console.WriteLine("****************************************");
            Console.WriteLine("===== Welcom to Examination system =====");
            Console.WriteLine("****************************************");

            // Create Subject
            Subject subject = CreateSubject();
            Console.WriteLine($"\n{subject.SubjectName} Created Successfully.");

            // Create Exam
            Exam exam = CreateExam(subject);
            Console.WriteLine($"\n{(exam is FinalExam ? "Final":"Practical")} Exam Create Successfully.");

            // Fill The Question
            ExamQuestion(exam);

            DisplayExam(exam);

           
        }
    }
}
