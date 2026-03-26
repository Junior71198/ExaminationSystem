namespace ExaminationSystem
{
   enum QLevel
    {
        Easy,
        Medium,
        Hard
    }

    abstract class Question 
    {
        public string Header { get; set; }
        public int Marks { get; set; }
        public QLevel Level { get; set; }

        public Question(string header, int marks, QLevel level)
        {
            Header = header;
            Marks = marks;
            Level = level;
        }

        public abstract void Display();
        public abstract bool CheckAnswer(string answer);

    }

    class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }
        public TrueFalseQuestion(string header, int marks, QLevel level, bool correctAnswer)
            : base(header, marks, level)
        {
            CorrectAnswer = correctAnswer;
        }
        public override void Display()
        {
            Console.WriteLine($"Q: {Header} (True/False) - Marks: {Marks} - Level: {Level}");
        }
        public override bool CheckAnswer(string answer)
        {
            if (answer == "1" && CorrectAnswer == true)
                return true;
            if (answer == "2" && CorrectAnswer == false)
                return true;

            return false;
        }
    }
    class ChooseOneQuestion : Question
    {
        public List<string> Choices { get; set; }
        public int CorrectChoice { get; set; }
        public ChooseOneQuestion(string header, int marks, QLevel level, List<string> choices, int correctChoice)
            : base(header, marks, level)
        {
            Choices = choices;
            CorrectChoice = correctChoice;
        }
        public override void Display()
        {
            Console.WriteLine(Header);
            for (int i = 0; i < Choices.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + Choices[i]);
            }
        }
        public override bool CheckAnswer(string answer)
        {
            int userAnswer = Convert.ToInt32(answer);

            if (userAnswer == CorrectChoice)
                return true;
            else
            return false;
        }

    }

    


    internal class Program
    {
             static List <Question> questions = new List<Question>(); 
        static void Main(string[] args)
        {
            for (int i=0; i>=0; i++)
            {
                Console.WriteLine("1-Doctor Mode");
                Console.WriteLine("2-Student Mode");
                Console.WriteLine("3-Exit");
                Console.WriteLine("///////////");
                Console.Write("Enter your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice) 
                {
                    case 1:
                        Console.WriteLine("Doctor Mode:");
                        DoctorMode();
                        break;
                    case 2:
                        Console.WriteLine("Student Mode:");
                        StudentMode();
                        break;
                    case 3:
                        Console.WriteLine("Bye-Bye");
                        return;
                        
                }
            }
            static void DoctorMode()
            {
                Console.Write("Number of questions: ");
                int count = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine("Type of questions: 1-True/False  2-Choose One  3-MCQ");
                    Console.Write("Enter your choice: ");
                    int type = Convert.ToInt32(Console.ReadLine());

                    QLevel level;
                    string LInput;
                    while (true)
                    {
                        Console.WriteLine("Levels of questions: 0-Easy 1-Medium 2-Hard");
                    Console.Write("Enter your choice: ");

                        LInput = Console.ReadLine();
                        if (LInput == "Easy")
                        {
                            level = QLevel.Easy;
                            break;

                        }
                        else if (LInput == "Medium")
                        {
                            level = QLevel.Medium;
                            break;
                        }
                        else if (LInput == "Hard")
                        {
                            level = QLevel.Hard;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input, please try again.");
                        }
                    }
                    Console.Write("Question: ");
                    string header = Console.ReadLine();

                    Console.Write("Marks: ");
                    int marks = Convert.ToInt32(Console.ReadLine());

                    if (type == 1)
                    {
                        Console.Write("Correct (1=True, 2=False): ");
                        bool correct = Console.ReadLine() == "1";

                        questions.Add(new TrueFalseQuestion(header, marks,  level, correct));
                    }
                    else
                    {
                        List<string> choices = new List<string>();

                        for (int j = 0; j < 4; j++)
                        {
                            Console.Write("Choice " + (j + 1) + ": ");
                            choices.Add(Console.ReadLine());
                        }

                        if (type == 2)
                        {
                            Console.Write("Correct choice: ");
                            int correct = Convert.ToInt32(Console.ReadLine());

                            questions.Add(new ChooseOneQuestion(header, marks, level, choices, correct));
                        }
                        
                    }
                }
            }
            static void StudentMode()
            {
                if (questions.Count == 0)
                {
                    Console.WriteLine("No questions available!");
                    return;
                }

                Console.WriteLine("Your Exam: 1-Practical  2-Final");
                int examType = Convert.ToInt32(Console.ReadLine());


                QLevel level;
                string LInput;
                while (true)
                {
                    Console.WriteLine("Levels of questions: 0-Easy 1-Medium 2-Hard");
                    LInput = Console.ReadLine();
                    if (LInput == "Easy")
                    {
                        level = QLevel.Easy;
                        break;

                    }
                    else if (LInput == "Medium")
                    {
                        level = QLevel.Medium;
                        break;
                    }
                    else if (LInput == "Hard")
                    {
                        level = QLevel.Hard;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input, please try again.");
                    }
                }

                List<Question> filtered = new List<Question>();

                for (int i = 0; i < questions.Count; i++)
                {
                    if (questions[i].Level == level)
                    {
                        filtered.Add(questions[i]);
                    }
                }

                if (examType == 1)
                {
                    int half = filtered.Count / 2;
                  
                }

                int score = 0;
                int total = 0;

                for (int i = 0; i < filtered.Count; i++)
                {
                    Question q = filtered[i];

                    q.Display();
                    Console.Write("Your Answer is : ");
                    string answer = Console.ReadLine();

                    total += q.Marks;

                    if (q.CheckAnswer(answer))
                        score += q.Marks;
                }

                Console.WriteLine("Your Result: " + score + " / " + total);
            }
        }
    }
}
