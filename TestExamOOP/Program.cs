using ExamOOP;
using TestExamOOP;

namespace oo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string examType = HelperMethods.GetExamType();
            string subjectName = HelperMethods.GetSubjectName();
            int timeOfExam = HelperMethods.GetExamTime();

            Subject subject = new Subject(1, subjectName);

            if (examType == "f")
                HelperMethods.CreateFinalExam(subject, timeOfExam);
            else
                HelperMethods.CreatePracticalExam(subject, timeOfExam);
        }
    }
}
