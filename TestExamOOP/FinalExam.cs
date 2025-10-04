using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestExamOOP;

namespace ExamOOP
{
    internal class FinalExam : Exam 
    {
        private QuestionType type;

        public FinalExam(QuestionType type, int time, int numberOfQuestions) : base(type, time, numberOfQuestions)
        {
            this.type = type;
            this.Time = time;
            this.NumberOfQuestions = numberOfQuestions;
            questions = new List<Question>();
        }

        public override void ShowExam()
        {
            Console.WriteLine("Final Exam Details:");
            Console.WriteLine($"Type: {type}");
            Console.WriteLine($"Time: {Time} minutes");
            Console.WriteLine($"Number of Questions: {NumberOfQuestions}");
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine(" ---- Questions  ----");
          
            foreach (var question in questions)
            {
                Console.WriteLine("");
                Console.WriteLine("");
                Console.WriteLine($"- {question.Header}: {question.Body} (Mark: {question.Mark})");
                Console.WriteLine("");

                foreach (var answer in question.Answers)
                {
                    
                    Console.WriteLine($"  Answer {answer.Answer_Number}: {answer.Answer_Text}");
                  
                }


               
            }


        }

        public void showCorrectAnswersFinalExam()
        {
            Console.WriteLine("");
            Console.WriteLine("correct answer");
            foreach (var correct in Correct_Answer)
            {
                int qIndex = Correct_Answer.IndexOf(correct) + 1;
                Console.WriteLine("Q" + qIndex);
                Console.WriteLine($"  {correct}");
            }
        }
    }
}
