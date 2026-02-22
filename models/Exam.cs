using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5.models
{
    internal class Exam
    {
        public List<Question> Questions { get; } = new List<Question>();
        public int TotalGrade { get; set; }
        public int Total { get; set; }

        public Exam() { 
            TotalGrade = 0;
            
        }

        public void addQuestion(Question question) { Questions.Add(question);}

        public void answeredCorrectly(int grade)
        {
            TotalGrade += grade;
        }

        public void calcTotalGrade()
        {
            foreach(Question question in Questions)
            {
                Total += question.Grade;
            }
        }
    }


}
