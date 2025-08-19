using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02
{
    internal class Exam
    {
        public int TimeOfExam { get; set; }
        public int NumberOfQuestions { get; set; }

        public Question[] questions { get; set; } 

        public int typeOfExam { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public Exam()
        {
            int examtype;
            while (true)
            {
                Console.WriteLine("Please Enter the type of Exam( 1 for practical | 2 For final )");
                
                 if (int.TryParse(Console.ReadLine(),out examtype) && (examtype == 1 || examtype == 2))
                    {
                        typeOfExam = examtype;
                        break;
                    }
                Console.WriteLine("Invalid input ! Try again.");
            }


            int time;
            while (true)
            {
                Console.WriteLine("Please Enter the time for Exam(30 min to 180 min)");

                if (int.TryParse(Console.ReadLine(), out time) && (time >= 30 && time <= 180))
                {
                    TimeOfExam = time;
                    break;
                }
                Console.WriteLine("Invalid time! Please enter a value between 30 and 180.");

            }

            int numQuestions;
            while (true)
            {
                Console.WriteLine("Please Enter the Number of questions ");

                if (int.TryParse(Console.ReadLine(), out numQuestions) && (numQuestions > 0 ))
                {
                    NumberOfQuestions = numQuestions;
                    break;
                }
                Console.WriteLine("Invalid number of questions! Must be greater than 0.");

            }



            this.questions = new Question[NumberOfQuestions];

            for ( int i = 0; i < NumberOfQuestions; i++ )
            {
                if (typeOfExam == 2)
                {

                    Console.Clear();

                    int questiontype;
                    do
                    {
                        Console.WriteLine("Please Enter the type of Question( 1 for MCQ | 2 For True|False )");

                    } while ( !int.TryParse(Console.ReadLine(), out questiontype) || (questiontype != 1 && questiontype != 2));


                    int x = questiontype;
                    if (x == 1)
                    {
                        questions[i] = new MCQ();
                    }
                    else if (x == 2)
                    {
                        questions[i] = new TrueOrFalse();
                    }
                    else
                    {
                        Console.WriteLine("Invalid Input !");
                    }
                }

                else if(typeOfExam == 1)
                {
                    Console.Clear();
                    MCQ mCQ = new MCQ() { };
                    questions[i] = mCQ;
                    questions[i].Body = mCQ.Body;
                    questions[i].RightAnswer = mCQ.RightAnswer;
                    questions[i].Mark = mCQ.Mark;
                }

                else
                {
                    Console.WriteLine("Invalid Input !");
                }


            }
         

        }

    }
}
