using Task5.models;

namespace Task5
{
    internal class Program
    {
        static Exam exam = new Exam();
        public static void choices()
        {
            List<string> choices = new List<string>();

            Types type = typeSwitch(Convert.ToInt32(Console.ReadLine()));

            Console.WriteLine("Enter Question Level?(easy/medium/hard)");
            Level level =levelSwitch(Console.ReadLine().ToLower());

            Console.WriteLine("Enter the Question.");
            string context = Console.ReadLine();

            Console.WriteLine("Question Mark?");
            int degree = Convert.ToInt32(Console.ReadLine());

            string answer = "";
            if(type == Types.TF)
            {
                Console.WriteLine("Answer?(true/false)");
                string t = Console.ReadLine().ToLower();

                answer = tfSwitch(t);

                Question q = new Question(type, degree,context,level,answer);
                exam.addQuestion(q);
            }
            else
            {
                Console.WriteLine("Enter the Choices:");
                for (int i = 0; i < 4; i++)
                {
                    string choice = Console.ReadLine();
                    choices.Add(choice);
                }
                Console.WriteLine("Question Answer?(1/2/3/4)");
                answer = Console.ReadLine();

                Question q = new Question(type, degree, context, level, answer);
                q.Choices = choices;
                exam.addQuestion(q);
            }
        }

        public static Types typeSwitch(int value)
        {
            switch (value)
            {
                case 1: return Types.TF;
                case 2: return Types.OneAnswer;
                case 3: return Types.MCQ;
                default: return Types.TF;
                        
            }
           
        }

        public static Level levelSwitch(string value)
        {
            switch (value)
            {
                case "easy": return Level.Easy;
                case "medium": return Level.Medium;
                default: return Level.Hard;    
            }
        }

        public static string tfSwitch(string value)
        {
            if (value == "true")
                return "1";
            
            return "2";
        }

        public static bool checkAnswer(string ans,string actual)
        {
            string answer = tfSwitch(ans);
            return answer.Equals(actual);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("How Many Questions do you want?");
            int x = Convert.ToInt32(Console.ReadLine());

            

            for(int i = 0; i < x; i++)
            {
                Console.WriteLine("Type of Question you want?\n1. true or false\n2. Choose one Answer\n3. MCQ");
                choices();
            }
            exam.calcTotalGrade();

            Console.WriteLine("######################### Student Mode #########################\n");

            for(int j = 0; j < x; j++)
            {
                exam.Questions[j].displayQuestion();
                string answer = Console.ReadLine();
                bool didAnsweredCorrect = exam.Questions[j].Type == Types.TF ? checkAnswer(answer, exam.Questions[j].Answer) : (answer.Equals(exam.Questions[j].Answer));
                if (didAnsweredCorrect)
                    exam.answeredCorrectly(exam.Questions[j].Grade);
            }

            Console.WriteLine($"your got {exam.TotalGrade} / {exam.Total}");
        }
    }
}