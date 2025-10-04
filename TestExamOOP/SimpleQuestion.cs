using ExamOOP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace TestExamOOP
{

    internal class SimpleQuestion : Question
    {
        public SimpleQuestion(string header, string body, double mark) : base(header, body, mark)
        {

        }
        public override void SHowQuestion()
        {
            Console.WriteLine($"Header: {Header}");
            Console.WriteLine($"Body: {Body}");
            Console.WriteLine($"Mark: {Mark}");
            Console.WriteLine("Answers:");
            foreach (var answer in Answers)
            {
                Console.WriteLine($"- {answer.Answer_Number}: {answer.Answer_Text}");
            }
        }

    }
}
    
