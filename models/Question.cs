using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5.models
{
    public enum Types
    {
        TF,
        MCQ,
        OneAnswer
    }
    public enum Level
    {
        Easy,
        Medium,
        Hard
    }
    internal class Question
    {
        public Types Type { get; set; }
        public int Grade { get; set; }
        public string Context { get; set; }
        public Level Level { get; set; }
        public List<string> Choices { get; set; } = new List<string>(4);
        public string Answer { get; set; }

        public Question(Types type,int Grade, string Context,Level Level, string Answer)
        {
            this.Type = type;
            this.Grade = Grade;
            this.Context = Context;
            this.Level = Level;
            this.Answer = Answer;
        }

        public void addChoices(string s)
        {
            Choices.Add(s);
        }

        public void displayQuestion()
        {
            Console.WriteLine($"type of Question: {Type}, Qlevel: {Level}, QMark: {Grade}\n");
            Console.WriteLine(Context+"\n");
            if(Type != Types.TF)
            {
                foreach(string choice in Choices)
                {
                    Console.WriteLine($"{choice}\n");
                }
            }
        }
    }
}
