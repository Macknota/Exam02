using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02
{
    internal class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam ExamOfTheSubject { get ; set; }

        public  List<Answer> YourAnswers { get; set; } = new List<Answer>();
        public void CreateExam()
        {

            Console.Clear();
            string input;
            do
            {
                Console.WriteLine("Do you want to start Exam (Y|N)");
                input = Console.ReadLine().Trim().ToUpper();

            } while (input != "Y" && input != "N" && input != "y" && input !="n");


            Console.Clear();


            ExamOfTheSubject.StartTime = DateTime.Now;
            if (input == "Y" || input == "y")
            {
                for (int i = 0; ExamOfTheSubject.questions.Length > i; i++)
                {
                    int count = 0;
                    Console.WriteLine(ExamOfTheSubject.questions[i].Body);
                    foreach (var ans in ExamOfTheSubject.questions[i].Answers)
                    {
                        Console.WriteLine($"{count + 1}-{ans.AnswerText}");
                        count++;
                    }

                    int ChosenId;
                    while(true)
                    {
                        Console.WriteLine("Please Enter Answer Id :");
                        if (int.TryParse(Console.ReadLine(), out ChosenId) && (ChosenId >= 1 && ChosenId <= ExamOfTheSubject.questions[i].Answers.Length))
                        {
                            YourAnswers.Add(ExamOfTheSubject.questions[i].Answers[ChosenId - 1]);
                            break;
                        }
                        Console.WriteLine("Invalid Answer Id! Try again.");


                    }

                    Console.WriteLine();
                }
             ExamOfTheSubject.EndTime = DateTime.Now;


            }
            else if (input == "N" || input == "n")
            {
                Console.WriteLine("Exam Cancelled.");
            }
            else
            {
                Console.WriteLine("Invalid Input !");
            }

        }
        public void ShowExam()
        {
            int TotalGrade = 0;
            int FullMark = 0;
            Console.Clear();

            if (ExamOfTheSubject.typeOfExam == 1)
            {
                for (int i = 0; i < ExamOfTheSubject.NumberOfQuestions; i++)
                {
                    Console.WriteLine($"Question {i + 1}: {ExamOfTheSubject.questions[i].Body}");
                    Console.WriteLine($"Your Answer => {YourAnswers[i].AnswerText}");
                    Console.WriteLine($"Right Answer => {ExamOfTheSubject.questions[i].RightAnswer.AnswerText}");

                }
            }
            else if(ExamOfTheSubject.typeOfExam == 2)
            {
                for (int i = 0; i < ExamOfTheSubject.NumberOfQuestions; i++)
                {

                    var question = ExamOfTheSubject.questions[i];
                    var yourAnswer = YourAnswers[i];




                    Console.WriteLine($"Question {i + 1}: {ExamOfTheSubject.questions[i].Body}");
                    Console.WriteLine($"Your Answer => {YourAnswers[i].AnswerText}");
                    Console.WriteLine($"Right Answer => {ExamOfTheSubject.questions[i].RightAnswer.AnswerText}");

                    FullMark += question.Mark;
                    if(yourAnswer.AnswerId == question.RightAnswer.AnswerId)
                    {
                        TotalGrade += question.Mark;
                    }
                }

                TimeSpan examduration = ExamOfTheSubject.EndTime - ExamOfTheSubject.StartTime;
                Console.WriteLine($"Your grade is {TotalGrade} from {FullMark}");
                Console.WriteLine($"Time : {examduration}");

            }
            else
            {
                Console.WriteLine("Invalid Input!");
            }

                Console.WriteLine("Thank you");
        }

    }

}

