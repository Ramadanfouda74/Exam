using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Reflection.Emit;
using System.Runtime.Intrinsics.X86;
using static System.Net.Mime.MediaTypeNames;

namespace Exam
{
    class Program
    {
        static List<Question> questionBank = new List<Question>();
        static List<Doctors> doctor = new List<Doctors>();
        static List<Student> student = new List<Student>();
        //public Recordanswers recordanswers = new Recordanswers();
        static List<Recordanswers> recordanswers = new List<Recordanswers>();

        static void Main(string[] args)
        {
            #region Initial
            // إضافة بعض الدكاترة الافتراضيين
            //  ونفترض انه تم اختبار ان اسم الدكتور وكلمة المرور غير مكررة
            doctor.Add(new Doctors
            {
                Id = 1,
                Name = "Ahmed",
                PWD = "1234",
                Specialization = "Computer Science"
            });
            doctor.Add(new Doctors
            {
                Id = 2,
                Name = "mohamed",
                PWD = "abcd",
                Specialization = "Mathematics"
            });
            // إضافة بعض الطلبة الافتراضيين
            // ونفترض انه تم اختبار ان اسم الطالب وكلمة المرور غير مكرره
            student.Add(new Student
            {
                Id = 1,
                Name = "Ahmed",
                PWD = "1234",
            });
            student.Add(new Student
            {
                Id = 2,
                Name = "mohamed",
                PWD = "abcd"
            });
            #endregion
            


            while (true)
            {
                Console.WriteLine("=== University Exam System ===");
                Console.WriteLine("1. Doctor mode");
                Console.WriteLine("2. Student mode)");
                Console.WriteLine("3. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        #region Doctor Login validation
                        Console.Write("Enter your name: ");
                        string docName = Console.ReadLine();
                        Console.Write("Enter your password: ");
                        string docPWD = Console.ReadLine();
                        // التحقق من بيانات الدخول
                        Doctors loggedInDoctor = doctor.Find(d => d.Name.ToUpper() == docName.ToUpper() && d.PWD.ToUpper() == docPWD.ToUpper());
                        if (loggedInDoctor == null)
                        {
                            Console.WriteLine("Invalid name or password.");
                            break;
                        }
                        #endregion



                        #region Doctor Welcome message and add questions
                        Console.WriteLine($"Welcome Dr.{loggedInDoctor.Name} to the exam system.");
                        Console.WriteLine("");
                        Console.Write("How many questions you want? ");
                        // قراءة عدد الأسئلة
                        // اذا كان المدخل من الدكتور عدد صحيح اكبر من صفر، نستمر في العملية 
                        // واذا لم يكن كذلك، نعرض رسالة خطأ ونخرج من الدالة
                        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
                        {
                            Console.WriteLine("Error count.");
                            return;
                        }
                        for (int i = 1; i <= count; i++)
                        {
                            Console.WriteLine($"--- question {i} ---");
                            Console.WriteLine("Choose type of question:");
                            Console.WriteLine("1. True or false");
                            Console.WriteLine("2. Choose one");
                            Console.WriteLine("3. Multile choice");
                            Console.Write("your choice: ");
                            string typeChoice = Console.ReadLine();

                            string type = typeChoice switch
                            {
                                "1" => "True or false",
                                "2" => "Choose one",
                                "3" => "Multile choice",
                                _ => "unknown"
                            };
                            if (type == "unknown")
                            {
                                Console.WriteLine("Invalid type.");
                                continue;
                            }
                            Console.Write("Enter the question level (easy/hard): ");
                            string level = Console.ReadLine();
                            if (level != "easy" && level != "hard")
                            {
                                Console.WriteLine("Invalid level.");
                                break ;
                            }
                            Console.Write("Enter the question: ");
                            string text = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(text))
                            {
                                Console.WriteLine("Question text cannot be empty.");
                                continue;
                            }

                            Console.Write("Enter the question mark: ");
                            double mark;
                            while (!double.TryParse(Console.ReadLine(), out mark))
                            {
                                Console.Write("error number: ");
                            }

                            Question question = new Question
                            {
                                QId = i,
                                QType = type,
                                QLevel = level,
                                QText = text,
                                QMark = mark
                            };
                            // إضافة التفاصيل بناءً على نوع السؤال
                            if (type == "True or false")
                            {
                                Console.Write("Enter the correct answer (True / False): ");
                                question.Validanswer.Add(Console.ReadLine());
                            }
                            else if (type == "Choose one")
                            {
                                Console.Write("How many choices? ");
                                int optCnt = int.Parse(Console.ReadLine());
                                for (int j = 1; j <= optCnt; j++)
                                {
                                    Console.Write($"Enter choice number {j}: ");
                                    question.Options.Add(Console.ReadLine());
                                }
                                // تحديد الإجابة الصحيحة
                                Console.Write("Enter the correct answer number: ");
                                int correctIndex = int.Parse(Console.ReadLine());
                                if (correctIndex > 0 && correctIndex <= optCnt)
                                    question.Validanswer.Add(question.Options[correctIndex - 1]);
                            }
                            else if (type == "Multile choice")
                            {
                                Console.Write("How many choices? ");
                                int optCnt = int.Parse(Console.ReadLine());
                                for (int j = 1; j <= optCnt; j++)
                                {
                                    Console.Write($"Enter choice number {j}: ");
                                    question.Options.Add(Console.ReadLine());
                                }
                                Console.Write("Enter the correct answer numbers separated by commas (example: 1,3): ");
                                string[] parts = Console.ReadLine().Split(',');
                                foreach (string part in parts)
                                {
                                    if (int.TryParse(part.Trim(), out int idx) && idx > 0 && idx <= optCnt)
                                        question.Validanswer.Add(question.Options[idx - 1]);
                                }

                            }
                            questionBank.Add(question);
                            Console.WriteLine("The question has been added successfully.");
                        }
                        #endregion
                        break;

                    case "2":
                        #region Student Login validation
                         //list<Recordanswers> recordanswers = new list<Recordanswers>();
                        Console.Write("Enter your name: ");
                        string stuName = Console.ReadLine();
                        Console.Write("Enter your password: ");
                        string stuPWD = Console.ReadLine();
                        int studentId;
                        if (!int.TryParse(stuPWD, out _))
                        {
                            Console.WriteLine("Password must be numeric.");
                            break;
                        }
                        // التحقق من بيانات الدخول
                        Student loggedInStudent = student.Find(s => s.Name.ToUpper() == stuName.ToUpper() && s.PWD.ToUpper() == stuPWD.ToUpper());
                        if (loggedInStudent == null)
                        {
                            Console.WriteLine("Invalid name or password.");
                            break;
                        }
                        else
                        {
                            Console.WriteLine($"Welcome {loggedInStudent.Name} to the exam system.");
                            studentId = loggedInStudent.Id;
                        }
                        loggedInStudent = student.Find(s =>  s.status == false);
                        if (loggedInStudent == null)
                        {
                            Console.WriteLine("I have already finished the exam.");
                            break;
                        }
                        else
                        {
                            Console.WriteLine($"Welcome {loggedInStudent.Name} to the exam system.");
                            studentId = loggedInStudent.Id;
                        }
                        if (questionBank.Count == 0)
                        {
                            Console.WriteLine("There are no questions yet. Add them from the doctor's system first.");
                            break;
                        }
                        #endregion

                        #region Disply questions and options
                        Question question1 = new Question();
                        Console.WriteLine("Starting the exam...");
                        Console.WriteLine($"Total questions: {questionBank.Count}");

                        for (int i = 0; i < questionBank.Count; i++)
                        {
                            Console.WriteLine($"----------------------");
                            Console.WriteLine($"Question:{i + 1} {questionBank[i].QText}  ");
                            if (questionBank[i].QType == "True or false")
                            {
                                Console.WriteLine("Enter your answer (True / False): ");
                            }
                            else
                            {
                                Console.WriteLine("Choices:");
                                for (int c = 0; c < questionBank[i].Options.Count; c++)
                                {
                                    Console.WriteLine($"{c + 1}. {questionBank[i].Options[c]}");
                                }
                            }
                        }
                        #endregion
                        // اختيار رقم السؤال المراد الاجابة عليه
                        #region exam answer


                        while (true)
                        {
                            Console.WriteLine($"Write the number of the question you want to answer. ");
                            Console.WriteLine("Or enter 0 to finish the exam.");
                            int qnum = int.Parse(Console.ReadLine());
                            if (qnum == 0)
                            {
                                Console.WriteLine("You have finished the exam. Thank you!");
                                var ststatus = student.FirstOrDefault(r => r.Id == studentId);
                                if (ststatus != null)
                                {
                                    ststatus.status  = true;
                                }
                                break;
                            }
                            else if (qnum < 1 || qnum > questionBank.Count)
                            {
                                Console.WriteLine("Invalid question number. Please try again.");
                                continue;
                            }

                            Recordanswers AnswersList = new Recordanswers();
                            AnswersList.StudentId = studentId;
                            if (qnum == questionBank[qnum - 1].QId && questionBank[qnum - 1].QType.Equals("True or false"))
                            {
                                Console.WriteLine($"Question:{qnum} {questionBank[qnum - 1].QText}  ");
                                Console.Write("Enter the correct answer (True / False): ");
                                string answer = Console.ReadLine();
                                if (answer.Equals(questionBank[qnum - 1].Validanswer[0], StringComparison.OrdinalIgnoreCase))
                                {
                                    AnswersList.QuestionId = qnum;
                                    AnswersList.Answer = true;
                                    AnswersList.QScore = questionBank[qnum - 1].QMark;
                                }
                                else
                                {
                                    AnswersList.Answer = false;
                                    AnswersList.QScore = 0;
                                }

                                var existingAnswer = recordanswers.FirstOrDefault(r => r.StudentId == studentId && r.QuestionId == qnum);
                                if (existingAnswer != null)
                                {
                                    existingAnswer.Answer = AnswersList.Answer;
                                    existingAnswer.QScore = AnswersList.QScore;
                                }
                                else
                                {
                                    recordanswers.Add(AnswersList);
                                }
                            }
                            else if (qnum == questionBank[qnum - 1].QId && questionBank[qnum - 1].QType.Equals("Choose one"))
                            {
                                Console.WriteLine($"Question:{qnum} {questionBank[qnum - 1].QText}  ");
                                Console.WriteLine("Choices:");
                                for (int c = 0; c < questionBank[qnum - 1].Options.Count; c++)
                                {
                                    Console.WriteLine($"{c + 1}. {questionBank[qnum - 1].Options[c]}");
                                }
                                // اختيار الاجابة
                                Console.Write("Enter the correct answer number: ");
                                int correctIndex = int.Parse(Console.ReadLine());
                                if (correctIndex > 0 && correctIndex <= questionBank[qnum - 1].Options.Count &&
                                    questionBank[qnum - 1].Options[correctIndex - 1] == questionBank[qnum - 1].Validanswer[0])
                                {
                                    AnswersList.QuestionId = qnum;
                                    AnswersList.Answer = true;
                                    AnswersList.QScore = questionBank[qnum - 1].QMark;
                                }
                                else
                                {
                                    AnswersList.QuestionId = qnum;
                                    AnswersList.Answer = false;
                                    AnswersList.QScore = 0;
                                }
                                var existingAnswer = recordanswers.FirstOrDefault(r => r.StudentId == studentId && r.QuestionId == qnum);
                                if (existingAnswer != null)
                                {
                                    existingAnswer.Answer = AnswersList.Answer;
                                    existingAnswer.QScore = AnswersList.QScore;
                                }
                               else
                                {
                                    recordanswers.Add(AnswersList);
                                }
   
                            }
                            else
                            {
                                Console.WriteLine($"Question:{qnum} {questionBank[qnum - 1].QText}  ");
                                Console.WriteLine("Choices:");
                                for (int c = 0; c < questionBank[qnum - 1].Options.Count; c++)
                                {
                                    Console.WriteLine($"{c + 1}. {questionBank[qnum - 1].Options[c]}");
                                }
                                // اختيار الاجابة

                                int optCnt = questionBank[qnum - 1].Validanswer.Count;
                                Console.Write("Enter the correct answer numbers separated by commas (example: 1,3): ");
                                string[] parts = Console.ReadLine().Split(',');
                                if (parts .Length > questionBank[qnum - 1].Validanswer.Count)
                                {
                                    Console.WriteLine(" ");
                                    break;
                                }
                                List<string> stuAnswers = new List<string>();
                                for (int s = 0; s < parts .Length; s++)
                                {
                                   for (int k = 0; k < questionBank[qnum - 1].Options.Count; k++)
                                   {
                                        if (int.TryParse(parts[s].Trim(), out int idx) && idx > 0 && idx <= questionBank[qnum - 1].Options.Count)
                                        {
                                            if (questionBank[qnum - 1].Options[idx - 1] == questionBank[qnum - 1].Validanswer[s])
                                            {
                                                stuAnswers.Add(questionBank[qnum - 1].Options[idx - 1]);
                                            }
                                        }
                                    }
                                }
                                // مقارنة الاجابات

                                bool allExist = questionBank[qnum - 1].Validanswer.All(x => stuAnswers.Contains(x));
                                if (allExist)
                                {
                                    AnswersList.QuestionId = qnum;
                                    AnswersList.Answer = true;
                                    AnswersList.QScore = questionBank[qnum - 1].QMark;
                                }
                                else
                                {
                                    AnswersList.QuestionId = qnum;
                                    AnswersList.Answer = false;
                                    AnswersList.QScore = 0;
                                }
                                var existingAnswer = recordanswers.FirstOrDefault(r => r.StudentId == studentId && r.QuestionId == qnum);
                                if (existingAnswer != null)
                                {
                                    existingAnswer.Answer = AnswersList.Answer;
                                    existingAnswer.QScore = AnswersList.QScore;
                                }
                                else
                                {
                                    recordanswers.Add(AnswersList);
                                }
                            }
                        }
                        //عرض النتيجة النهائية  
                        Console.WriteLine("Exam finished. Your answers have been recorded.");
                        Console.WriteLine("Your Answers Summary:");
                        double totalScore = 0;
                        double totalMarks = 0;

                        foreach (var rec in recordanswers)
                        {
                            if (rec.StudentId == studentId)
                            {
                                Console.WriteLine($"Question ID: {rec.QuestionId}, Correct: {rec.Answer}, Score: {rec.QScore}");
                                totalScore += rec.QScore;
                                totalMarks += questionBank[rec.QuestionId - 1].QMark;
                            }
                        }
                        Console.WriteLine($" Total Score: {totalScore}/{totalMarks}");
                        Console.WriteLine("Thank you!");
                        #endregion
                        break;
                    case "3":
                        Console.WriteLine("The program has been closed..");
                        return;
                    default:
                        Console.WriteLine("❌ error choice.");
                        break;
                }
            }
        }


       
    }
  
}
