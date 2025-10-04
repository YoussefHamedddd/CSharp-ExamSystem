using System;
using System.Linq;
using ExamOOP;
using System;
using System.Linq;
using TestExamOOP;

namespace TestExamOOP
{
    internal static class HelperMethods
    {



        public static string GetExamType()
        {
            while (true)
            {
                Console.WriteLine("Enter exam type (f for Final, p for Practical):");
                string input = Console.ReadLine()?.Trim().ToLower() ?? "";
                if (input == "f" || input == "p")
                    return input;
                Console.WriteLine("Invalid input, please enter 'f' or 'p'.");
            }
        }



        public static string GetSubjectName()
        {
            string subjectName;
            while (true)
            {
                Console.WriteLine("Enter the name of the subject (letters only):");
                subjectName = Console.ReadLine()?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(subjectName))
                {
                    Console.WriteLine("Subject name cannot be empty or whitespace.");
                    continue;
                }

                if (subjectName.All(c => char.IsLetter(c) || c == ' '))
                    return subjectName;

                Console.WriteLine("Invalid input. Please enter letters only (no numbers or symbols).");
            }
        }



        public static int GetExamTime()
        {
            int time;
            while (true)
            {
                Console.WriteLine("Enter the time of exam (positive number):");
                string input = Console.ReadLine()?.Trim() ?? string.Empty;

                if (int.TryParse(input, out time) && time > 0)
                    return time;

                Console.WriteLine("Invalid input, please enter a valid positive number.");
            }
        }





        public static int GetPositiveInt(string message)
        {
            int number;
            while (true)
            {
                Console.WriteLine(message);
                if (int.TryParse(Console.ReadLine(), out number) && number > 0)
                    return number;
                Console.WriteLine("Invalid number, try again.");
            }
        }




        public static string GetNonEmptyInput(string message)
        {
            string input;
            do
            {
                Console.WriteLine(message);
                input = Console.ReadLine()?.Trim() ?? string.Empty;
            } while (string.IsNullOrWhiteSpace(input));
            return input;
        }





        public static string GetValidBody(string message)
        {
            string input;
            do
            {
                Console.WriteLine(message);
                input = Console.ReadLine()?.Trim() ?? string.Empty;
            } while (string.IsNullOrWhiteSpace(input) || input.Any(char.IsDigit));
            return input;
        }




        public static void CreateFinalExam(Subject subject, int timeOfExam)
        {
            int numberOfQuestions;
            while (true)
            {
                Console.WriteLine("Enter the number of questions (1–29):");
                string input = Console.ReadLine()?.Trim() ?? string.Empty;

                if (int.TryParse(input, out numberOfQuestions) && numberOfQuestions > 0 && numberOfQuestions < 30)
                    break;

                Console.WriteLine("Number of questions must be between 1 and 29.");
            }





            FinalExam finalExam = new FinalExam(QuestionType.MCQ, timeOfExam, numberOfQuestions);
            subject.exam = finalExam;

            for (int i = 1; i <= numberOfQuestions; i++)
            {
                Console.WriteLine($"\n--- Question {i} ---");

                string header = GetNonEmptyInput("Enter the header:");
                string body = GetValidBody("Enter the body (no numbers allowed):");
                int mark = GetPositiveInt("Enter the mark:");

                SimpleQuestion question = new SimpleQuestion(header, body, mark);
                finalExam.questions.Add(question);

                for (int j = 1; j <= 4; j++)
                {
                    string answerText = GetNonEmptyInput($"Enter answer {j} text:");
                    question.Answers.Add(new Answer { Answer_Number = j, Answer_Text = answerText });
                }

                int correctAnswer;
                while (true)
                {
                    Console.WriteLine("Enter the correct answer number (1–4):");
                    if (int.TryParse(Console.ReadLine(), out correctAnswer) && correctAnswer >= 1 && correctAnswer <= 4)
                    {
                        finalExam.Correct_Answer.Add(question.Answers[correctAnswer - 1].Answer_Text);
                        break;
                    }
                    Console.WriteLine("Invalid input, enter a number between 1–4.");
                }
            }

            finalExam.ShowExam();
            finalExam.showCorrectAnswersFinalExam();
        }





        public static void CreatePracticalExam(Subject subject, int timeOfExam)
        {
            int numberOfQuestions;
            while (true)
            {
                Console.WriteLine("Enter the number of questions (≤ 5):");
                string input = Console.ReadLine()?.Trim() ?? string.Empty;

                if (int.TryParse(input, out numberOfQuestions) && numberOfQuestions > 0 && numberOfQuestions <= 5)
                    break;

                Console.WriteLine("Number of questions must be between 1 and 5.");
            }

            PracticalExam practicalExam = new PracticalExam(QuestionType.TrueFalse, timeOfExam, numberOfQuestions);
            subject.exam = practicalExam;

            for (int i = 1; i <= numberOfQuestions; i++)
            {
                Console.WriteLine($"\n--- Question {i} ---");

                string header = GetNonEmptyInput("Enter the header:");
                string body = GetValidBody("Enter the body (no numbers allowed):");
                int mark = GetPositiveInt("Enter the mark:");

                SimpleQuestion question = new SimpleQuestion(header, body, mark);

                for (int j = 1; j <= 2; j++)
                {
                    string answerText = GetNonEmptyInput($"Enter answer {j}:");
                    question.Answers.Add(new Answer { Answer_Number = j, Answer_Text = answerText });
                }

                int correctAnswer;
                while (true)
                {
                    Console.WriteLine("Enter the correct answer number (1 [true] or 2 [false]):");
                    if (int.TryParse(Console.ReadLine(), out correctAnswer) && (correctAnswer == 1 || correctAnswer == 2))
                    {
                        question.CorrectAnswer = question.Answers[correctAnswer - 1].Answer_Text;
                        break;
                    }
                    Console.WriteLine("Invalid input, please enter 1 or 2.");
                }

                practicalExam.questions.Add(question);
            }

            practicalExam.ShowExam();
            practicalExam.ShowCorrectAnswersPracticalExam();
        }



    }


}
