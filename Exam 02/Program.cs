namespace Exam_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Exam exam = new Exam();
            Subject subject = new Subject();
            subject.ExamOfTheSubject = new Exam();
            subject.CreateExam();
            subject.ShowExam();

        }
    }
}
