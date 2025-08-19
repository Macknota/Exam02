using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02
{
    internal class TrueOrFalse : Question
    {
        public TrueOrFalse()
        {
            Console.Clear();
            Console.WriteLine("True|False Question ");
            Console.WriteLine("Please Enter Question Body : ");
            Body = Console.ReadLine();
            Console.WriteLine("Please Enter Question Mark : ");
            Mark = int.Parse(Console.ReadLine());
            Answers = new Answer[2];
            Answers[0]=new Answer()
            { AnswerId = 1 , AnswerText = "True" };
            Answers[1]=new Answer()
            { AnswerId = 2 , AnswerText = "False" };

            int rid;
            while (true)
            {
                Console.WriteLine("Please Enter Right Answer id (1 for true | 2 for false) : ");

                if (int.TryParse(Console.ReadLine(), out rid) && (rid == 1 || rid == 2))
                {
                    RightAnswer = (rid == 1) ? Answers[0] : Answers[1];
                    break;
                }
                Console.WriteLine("Invalid input ! Try again.");
            }

        }
    }
}
