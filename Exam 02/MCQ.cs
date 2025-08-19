using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02
{
    internal class MCQ : Question
    {
        public MCQ()
        {
            Console.Clear();
            Console.WriteLine("MCQ Question ");
            Console.WriteLine("Please Enter Question Body : ");
            Body = Console.ReadLine();
            Console.WriteLine("Please Enter Question Mark : ");
            Mark = int.Parse(Console.ReadLine());
            Console.WriteLine(value: "Choices The Question ");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(value: $"Please Enter Choice number {i + 1} : ");
                Answers[i] = new Answer { AnswerId = i + 1, AnswerText = Console.ReadLine() };
            }



            int rightAnswer;
            while(true)
            {
                Console.WriteLine("Please Enter Right Answer Id : ");
                if (int.TryParse(Console.ReadLine(), out rightAnswer) && (rightAnswer >= 1 && rightAnswer <= 3))
                {
                    RightAnswer = Answers[rightAnswer - 1];
                    break;
                }
                Console.WriteLine("Invalid Input! Choose between 1 and 3");
            }



            for(int i= 0; i < Answers.Length; i++)
            {
                if (Answers[i].AnswerId == rightAnswer)
                {
                    RightAnswer = Answers[i];
                    break;
                }
            }

        }
    }
}
