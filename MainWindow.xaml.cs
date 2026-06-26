using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Media;

namespace POE_PART_2
{//Start of namespace 
   
    public partial class MainWindow : Window
    {//Start of class 

        //declaring the variables 
        string userName = "";
        Random random = new Random();
        string memoryFile = "memory.txt";
        string currentTopic = "";

        private bool waitingForReminder = false;
        private string lastTaskTitle = ""; 

        string activityFile = "activitylog.txt";

        private bool quizActive = false;
        private int currentQuestion = 0;
        private int score = 0;

        //Creating an instance class 
        TasksResponse repo = new TasksResponse();

        // ADD: Activity Log Manager
        ActivityLogManager activityLogManager = new ActivityLogManager();

        // ADD: Quiz variables
       private List<QuizQuestion> quizQuestions = new List<QuizQuestion>();
        private int currentQuestionIndex = 0;
        private int quizScore = 0;
        private bool isQuizActive = false;
        private int totalQuestions = 0;

        //Dictionary containing cybersecurity topics and responses
        Dictionary<string, string[]> cyberResponses =

           new Dictionary<string, string[]>()
           {

               {  
                   // Definition adapted from Cisco (2025): What is Phishing?
                    "phishing",
                    new string[]
                    {
                         "Fraudulent Communication for Data Theft\r\nPhishing involves sending deceptive messages, often via email or text, that appear to come from legitimate sources. The attacker’s goal is to steal sensitive information such as login credentials, financial data, or to install malware on the victim’s device.",
                         "Social Engineering Exploiting Human Trust\r\nPhishing is a form of social engineering that manipulates human psychology. Attackers exploit trust, curiosity, or urgency to trick victims into revealing confidential information, rather than exploiting technical vulnerabilities.",
                         "Impersonation of Legitimate Entities\r\nPhishers disguise themselves as banks, government agencies, online platforms, or even colleagues. By mimicking trusted entities, they convince victims to provide personal information or click on malicious links.",
                         "Multiple Attack Channels\r\nPhishing is not limited to email. It can occur through phone calls (vishing), text messages (smishing), social media, or fake websites. Each channel uses deception to achieve the same goal: obtaining sensitive data. "
                    }
               },

                { 
                   // Definition adapted from Kaspersky (2025): What is Malware?
                    "malware",
                    new string[]
                    {
                        "This type of malware encrypts the victim's files and demands a ransom payment to restore access.\r\n A notable example is the WannaCry ransomware attack, which affected thousands of computers worldwide.",
                        "Spyware secretly monitors user activity and collects personal information without consent.\r\n It can track browsing habits, capture keystrokes, and gather sensitive data like passwords.",
                        "This malware disguises itself as legitimate software to trick users into installing it. \r\n Once activated, it can create backdoors for other malicious software. An example is the Zeus Trojan, which targets banking information",
                        "While not always harmful, adware displays unwanted advertisements and can slow down system performance.\r\n Some adware can also track user behavior and collect data for targeted advertising."
                    }

                },

               { //Definition adapted from Microsoft. (2025): Password security best practices.
                   "password",
                   new string[]
                   {
                     "Strong passwords are one of the most important parts of cybersecurity.\r\n A strong password should contain uppercase letters, lowercase letters, numbers, and special symbols. Avoid using personal information like your name or birthdate because hackers can guess them easily.",
                     "Using the same password for multiple accounts is risky because if one account gets hacked, all your other accounts may also become vulnerable.\r\n It is safer to create unique passwords for every account and store them securely using a password manager.",
                     "Two-factor authentication adds an extra layer of security to your account.\r\n Even if someone steals your password, they still need a second verification step such as a phone code or authentication app to gain access.",
                     "Passwords should be updated regularly, especially if you suspect suspicious activity on your account.\r\n Never share your passwords with anyone and avoid writing them where other people can easily see them.",

                   }
               }
           };

        //Dictonary used to match keywords to the topics 
        Dictionary<string, string[]> topicKeyWord = new Dictionary<string, string[]>()
        {
            { "phishing", new string[]{ "fake emails", "suspicious email", "phishing" } },
            { "malware", new string[]{ "virus", "spyware", "adware", "trojan", "malware"} },
            { "password", new string[] {"safety", "privacy", "login", "password"} }
        };


        public MainWindow()
        {//start of constructor
            InitializeComponent(); 

            //Instance class for the voice 
            new voice_greeting();

            quizQuestions = QuizData.GetQuizQuestions();
            totalQuestions = quizQuestions.Count;


        }//end of constructor  

        // ADD: Quiz methods
        private void StartQuiz()
        {//Start
            isQuizActive = true;
            currentQuestionIndex = 0;
            quizScore = 0;

            ChatListBox.AppendText("=== QUIZ STARTED ===\n");
            ChatListBox.AppendText("I will ask you 11 cybersecurity questions.\n");
            ChatListBox.AppendText("Type the letter of your answer (A, B, C, or D).\n\n");

            activityLogManager.LogActivity("Quiz Started", "User started the cybersecurity quiz");
            DisplayNextQuestion();
        }//End


        private void DisplayNextQuestion()
        {//Start 
            if (currentQuestionIndex >= quizQuestions.Count)
            {
                EndQuiz();
                return;
            }

            var question = quizQuestions[currentQuestionIndex];
            ChatListBox.AppendText($"Question {currentQuestionIndex + 1}/{quizQuestions.Count}:\n");
            ChatListBox.AppendText($"{question.Question}\n");

            foreach (var option in question.Options)
            {
                ChatListBox.AppendText($"{option}\n");
            }

            ChatListBox.AppendText("\nType your answer (A/B/C/D or True/False): ");
        }//End 

        public void ProcessQuizAnswer(string userAnswer)
        {
            if (!isQuizActive) return;

            var question = quizQuestions[currentQuestionIndex];
            int userChoice = -1;
            string normalizedAnswer = userAnswer.ToLower().Trim();

            if (normalizedAnswer == "a") userChoice = 0;
            else if (normalizedAnswer == "b") userChoice = 1;
            else if (normalizedAnswer == "c") userChoice = 2;
            else if (normalizedAnswer == "d") userChoice = 3;
            else if (normalizedAnswer == "true") userChoice = 0;
            else if (normalizedAnswer == "false") userChoice = 1;

            if (userChoice == -1)
            {
                ChatListBox.AppendText("Please type A, B, C, or D (or True/False for true/false questions).\n");
                ChatListBox.AppendText("Try again: ");
                return;
            }

            bool isCorrect = (userChoice == question.CorrectAnswerIndex);

            if (isCorrect)
            {
                quizScore++;
                ChatListBox.AppendText("CORRECT! ");
            }
            else
            {
                ChatListBox.AppendText("INCORRECT. ");
            }

            ChatListBox.AppendText($"{question.Explanation}\n\n");

            activityLogManager.LogActivity("Quiz Answer", $"Question {currentQuestionIndex + 1}: {(isCorrect ? "Correct" : "Incorrect")}");

            currentQuestionIndex++;
            DisplayNextQuestion();
        }
         

        //Endquiz method 
        private void EndQuiz()
        {
            isQuizActive = false;

            double percentage = (double)quizScore / totalQuestions * 100;

            ChatListBox.AppendText("=== QUIZ COMPLETED ===\n");
            ChatListBox.AppendText($"Your Score: {quizScore} out of {totalQuestions} ({percentage:F1}%)\n");

            if (percentage >= 80)
            {
                ChatListBox.AppendText("Excellent! You are a cybersecurity pro!\n");
            }
            else if (percentage >= 60)
            {
                ChatListBox.AppendText("Good job! Keep learning to improve your cybersecurity knowledge!\n");
            }
            else
            {
                ChatListBox.AppendText("Keep learning! Review the cybersecurity topics to stay safe online!\n");
            }

            ChatListBox.AppendText("\nType 'start quiz' to try again!\n\n");

            activityLogManager.LogActivity("Quiz Completed", $"Score: {quizScore}/{totalQuestions} ({percentage:F1}%)");
        }

        //NLP method
        public string ProcessNaturalLanguage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return null;

            string lower = message.ToLower().Trim();

            //ACTIVITY LOG 
            if (lower.Contains("activity log") ||
                lower.Contains("what have you done") ||
                lower.Contains("recent actions"))
            {
                string log = activityLogManager.GetActivityLogDisplay();

                if (string.IsNullOrWhiteSpace(log))
                    return "No activities have been logged yet.";

                return log;
            }

            //TASK CHECK
            bool isTaskRequest =
                lower.Contains("add task") ||
                lower.Contains("add a task") ||
                lower.Contains("remind me");

            if (!isTaskRequest)
                return null;

            string taskText = "";
            DateTime? reminderDate = null;

            //CLEAN TASK TEXT
            taskText = lower
                .Replace("add a task to", "")
                .Replace("add task to", "")
                .Replace("add task", "")
                .Replace("remind me to", "")
                .Replace("remind me", "")
                .Trim();

            //DATE HANDLING 
            if (lower.Contains("tomorrow"))
            {
                reminderDate = DateTime.Today.AddDays(1);
                taskText = taskText.Replace("tomorrow", "").Trim();
            }
            else if (lower.Contains("today"))
            {
                reminderDate = DateTime.Today;
                taskText = taskText.Replace("today", "").Trim();
            }
            else
            {
                Match days = Regex.Match(lower, @"in (\d+) days?");
                if (days.Success)
                    reminderDate = DateTime.Today.AddDays(int.Parse(days.Groups[1].Value));

                Match weeks = Regex.Match(lower, @"in (\d+) weeks?");
                if (weeks.Success)
                    reminderDate = DateTime.Today.AddDays(int.Parse(weeks.Groups[1].Value) * 7);

                Match dateMatch = Regex.Match(lower, @"\b(\d{4}[-/]\d{1,2}[-/]\d{1,2})\b");
                if (dateMatch.Success && DateTime.TryParse(dateMatch.Value, out DateTime parsed))
                    reminderDate = parsed;
            }

            // SAVE TASK
            if (!string.IsNullOrWhiteSpace(taskText))
            {
                repo.AddTask(userName, taskText, $"Task: {taskText}", reminderDate);

                lastTaskTitle = taskText;
                waitingForReminder = reminderDate == null;

                activityLogManager.LogActivity(
                    "Task Added",
                    reminderDate.HasValue
                        ? $"Task: {taskText} | Reminder: {reminderDate.Value:dd MMM yyyy}"
                        : $"Task: {taskText} | No reminder set"
                );

                if (reminderDate.HasValue)
                {
                    return $"Reminder set for '{taskText}' on {reminderDate.Value:dd MMM yyyy}.";
                }

                return $"Task added: '{taskText}'. Would you like to set a reminder?";
            }

            return null;
        }

        //Method to start the chatbot and move to the name input screen 
        public void Start_Click(object sender, RoutedEventArgs e)
        {
            WelcomeGrid.Visibility = Visibility.Collapsed;
            NameGrid.Visibility = Visibility.Visible;

        } 

         //Method to handle the user name submission
        public void Submit_Click(object sender, RoutedEventArgs e)
        {

            //To remove any unnecessary spaces from the name
            string name = NameTextBox.Text.Trim();

            //if statement to validate the empty name input 
            if (string.IsNullOrWhiteSpace(name))
            { 

                ErrorText.Text = "Name cannot be empty";
                return;
            }
              //Vaildate that the name onlt contains letters 
            if (!Regex.IsMatch(name, @"^[a-zA-Z]+$"))
            {
                ErrorText.Text = "Enter a valid name";
                return;

            }
             
            //Store vaild username 
            userName = name; 
            //Clear error message 
            ErrorText.Text = "";


            //File used to store usernames
            string usersFile = "users.txt";

            bool existingUser = false;

            //Check if the file exists
            if (File.Exists(usersFile))
            {
                //Read all saved usernames
                string[] savedUsers = File.ReadAllLines(usersFile);

                //Check if username already exists
                existingUser = savedUsers.Any(u => u.Equals(userName, StringComparison.OrdinalIgnoreCase));
            }



            NameGrid.Visibility = Visibility.Collapsed;
            ChatGrid.Visibility = Visibility.Visible;

            
            if (!existingUser)
            {
                File.AppendAllText(usersFile, userName + Environment.NewLine);

                MessageBox.Show($"Welcome {userName}");
            }
            else
            {
                MessageBox.Show($"Welcome back {userName}");

                // Show reminders only for returning users
                var tasks = repo.GetTasks(userName);

                foreach (var task in tasks)
                {
                    if (task.ReminderDate.HasValue &&
                        task.ReminderDate.Value.Date <= DateTime.Today)
                    {
                        ChatListBox.AppendText(
                            $"Reminder: {task.Title} is due today.\n");
                    }
                }
            }


            //Display welcome message 
            ChatListBox.AppendText($"Chatbot: Welcome to Cybersecurity assistance ChatBot. \nHow may I assist you today Mr\\Mrs: {userName}\n\n");

        }



        //Method to handle the user's meassages to the chatbot 
        public void Send_Click(object sender, RoutedEventArgs e)
        {
            string message = MessageTextBox.Text?.Trim();

            if (string.IsNullOrWhiteSpace(message))
            {
                ChatListBox.AppendText("Chatbot: Please enter a message.\n\n");
                return;
            }

            string lower = message.ToLower().Trim();

            ChatListBox.AppendText($"{userName}: {message}\n");
            MessageTextBox.Clear();

            //REMINDER FLOW
            if (waitingForReminder)
            {
                if (lower == "no")
                {
                    ChatListBox.AppendText(
                        $"Chatbot: Okay, no reminder set for '{lastTaskTitle}'.\n\n"
                    );

                    waitingForReminder = false;
                    return;
                }

                string response = ProcessNaturalLanguage(message);

                if (!string.IsNullOrEmpty(response))
                {
                    ChatListBox.AppendText($"Chatbot: {response}\n\n");
                    waitingForReminder = false;
                    return;
                }
            }

            //QUIZ
            if (isQuizActive)
            {
                ProcessQuizAnswer(lower);
                return;
            }

            if (lower.Contains("start quiz"))
            {
                StartQuiz();
                return;
            }

            //FAV TOPIC
            if (lower.Contains("favourite topic"))
            {
                if (File.Exists(memoryFile))
                {
                    string topic = File.ReadAllText(memoryFile).Trim().ToLower();

                    if (cyberResponses.ContainsKey(topic))
                    {
                        ChatListBox.AppendText($"Chatbot: Your favourite topic is {topic}.\n");
                        ChatListBox.AppendText(cyberResponses[topic][random.Next(cyberResponses[topic].Length)] + "\n\n");
                    }
                    else
                    {
                        ChatListBox.AppendText("Chatbot: No valid favourite topic saved.\n\n");
                    }
                }
                else
                {
                    ChatListBox.AppendText("Chatbot: I don't know your favourite topic yet.\n\n");
                }

                return;
            }

            // NLP
            string nlp = ProcessNaturalLanguage(message);

            if (!string.IsNullOrEmpty(nlp))
            {
                ChatListBox.AppendText($"Chatbot: {nlp}\n\n");
                return;
            }

            //INTEREST 
            if (lower.Contains("i am interested in"))
            {
                SaveToFile(message);
                return;
            }

            // CYBER RESPONSE
            string responseFinal = chatBotResponse(message);

            ChatListBox.AppendText($"Chatbot: {responseFinal}\n\n");
        }

        //Method for the chatbot responses 
        public string chatBotResponse(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return null;

            string sentiment = DetectSentiment(message);
            bool moreInfo = isFollowUp(message);
            string topic = DetectTopic(message);

            //follow-up MUST continue topic
            if (string.IsNullOrEmpty(topic) && moreInfo && !string.IsNullOrEmpty(currentTopic))
            {
                topic = currentTopic;
            }

            if (!string.IsNullOrEmpty(topic))
            {
                currentTopic = topic;
                return BuildResponses(topic, sentiment, moreInfo);
            }

            // sentiment response (NO FALLBACK BREAKING)
            if (!string.IsNullOrEmpty(sentiment))
            {
                return $"{GetSentimentSupport(sentiment)}\nAsk me about phishing, malware, or password security.";
            }

            return null;
        }
        //Detects the cybersecurity topic from the user's message 
        public string DetectTopic(string message)
        {
            //check keyword dictionary first
            foreach (var topic in topicKeyWord)
            {
                if (topic.Value.Any(word => message.Contains(word)))
                {
                    return topic.Key;
                }
            } 
            //check direct topic names 
            foreach (var topic in cyberResponses)
            {
                if (message.Contains(topic.Key))
                {
                    return topic.Key;
                }
            } 
            //Return empty if no topic found 
            return "";
        }
        //ChatBot responses based on topic and sentiment
        public string BuildResponses(string topic, string sentiment, bool moreInfor)
        { 
            //Get all responses for the selected topics 
            string[] foundResponce = cyberResponses[topic]; 
            //Select a random response 
            int index = random.Next(foundResponce.Length);
            string responce = foundResponce[index];
            //Get emotional support response 
            string support = GetSentimentSupport(sentiment);

            //Returns response 
            return support + "\n" + responce;
        }

        //Method for supportive messages based on detected sentiment
        public string GetSentimentSupport(string sentiment)
        {
            if (sentiment == "worried")
            {
                return $"Hey {userName}, it's completely understandable to feel that way. Cybersecurity threats can seem overwhelming, but few careful habit can protect you.";
            }

            if (sentiment == "frustrated")
            {
                return $"Hey {userName}, I know this can feel frustrating. let's slow down and focus on one practical step at a time";
            }
            return "";
        }

        //Method to detect emtional sentiment in the user's message
        public string DetectSentiment(string message)
        {  

            if (message.Contains("worried") ||
                message.Contains("anxious") ||
                message.Contains("nervous") ||
                message.Contains("unsure") ||
                message.Contains("afraid"))
            {
                return "worried";
            }

            if (message.Contains("frustrated") ||
                message.Contains("annoyed") ||
                message.Contains("angry") ||
                message.Contains("confused") ||
                message.Contains("stuck"))
            {
                return "frustrated";
            }
            return "";
        }

        //Checks if the user is asking a follow-up question
        public bool isFollowUp(string message)
        {
            string lower = message.ToLower();

            return lower.Contains("explain more") ||
                   lower.Contains("tell me more") ||
                   lower.Contains("more details") ||
                   lower.Contains("give me another tip") ||
                   lower.Contains("i did not understand");
        }

        //Method to save user's interests to a text file 
        public void SaveToFile(string message)
        {
            if (message.ToLower().Contains("interested in"))
            {
                string topic = message.ToLower()
                    .Replace("i am interested in", "")
                    .Trim();

                // Clean extra words just in case
                topic = topic.Trim();

                // Validate against known topics
                if (cyberResponses.ContainsKey(topic))
                {
                    File.WriteAllText(memoryFile, topic);

                    ChatListBox.AppendText(
                        $"Chatbot: I will remember that your favourite topic is {topic}.\n"
                    );
                }
                else
                {
                    ChatListBox.AppendText(
                        "Chatbot: I can only remember topics like phishing, malware, or password security.\n"
                    );
                }
            }
        }
        // Activity Log button
        private void ActivityLog_Click(object sender, RoutedEventArgs e)
        {
            string logDisplay = activityLogManager.GetActivityLogDisplay();
            ChatListBox.AppendText($"Chatbot: {logDisplay}\n\n");
        }


        // Quiz button
        private void Quiz_Click(object sender, RoutedEventArgs e)
        {
            if (!isQuizActive)
            {
                StartQuiz();
            }
            else
            {
                ChatListBox.AppendText("Chatbot: You're already in a quiz! Answer the current question.\n");
            }
        }

        }//end of class
    }//end of namespace
