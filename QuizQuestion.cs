using System;
using System.Collections.Generic;

namespace POE_PART_2
{
    public class QuizQuestion
    {
        public string Question { get; set; }
        public List<string> Options { get; set; }
        public int CorrectAnswerIndex { get; set; }
        public string Explanation { get; set; }
    }

    public class QuizData
    {
        public static List<QuizQuestion> GetQuizQuestions()
        {
            return new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Question = "What should you do if you receive an email asking for your password?",
                    Options = new List<string> { "A) Reply with your password", "B) Delete the email", "C) Report the email as phishing", "D) Ignore it" },
                    CorrectAnswerIndex = 2,
                    Explanation = "Correct! Reporting phishing emails helps prevent scams. Never share your password via email."
                },
                new QuizQuestion
                {
                    Question = "True or False: Using the same password for multiple accounts is safe.",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswerIndex = 1,
                    Explanation = "False! Using the same password for multiple accounts is risky. If one account gets hacked, all your accounts become vulnerable."
                },
                new QuizQuestion
                {
                    Question = "What is the best way to create a strong password?",
                    Options = new List<string> { "A) Use your birthdate", "B) Use a common word like 'password'", "C) Mix uppercase, lowercase, numbers, and symbols", "D) Use your pet's name" },
                    CorrectAnswerIndex = 2,
                    Explanation = "Correct! A strong password should mix uppercase letters, lowercase letters, numbers, and special symbols."
                },
                new QuizQuestion
                {
                    Question = "True or False: Two-factor authentication adds an extra layer of security to your accounts.",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswerIndex = 0,
                    Explanation = "True! Two-factor authentication requires a second verification step, making it harder for hackers to access your accounts."
                },
                new QuizQuestion
                {
                    Question = "What should you do if you suspect a phishing email?",
                    Options = new List<string> { "A) Click the link to check", "B) Reply to ask if it's real", "C) Report it and delete", "D) Forward it to friends" },
                    CorrectAnswerIndex = 2,
                    Explanation = "Correct! Always report suspicious emails and delete them without clicking on any links."
                },
                new QuizQuestion
                {
                    Question = "True or False: Public Wi-Fi is always safe to use for online banking.",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswerIndex = 1,
                    Explanation = "False! Public Wi-Fi is often unsecured. Avoid online banking or sensitive transactions on public networks."
                },
                new QuizQuestion
                {
                    Question = "True or False: You should share your passwords with trusted friends.",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswerIndex = 1,
                    Explanation = "False! Never share your passwords with anyone, even trusted friends. Use password sharing features if necessary."
                },
                new QuizQuestion
                {
                    Question = "What is social engineering in cybersecurity?",
                    Options = new List<string> { "A) Building social networks", "B) Manipulating people to reveal sensitive information", "C) Creating new social media accounts", "D) Engineering social platforms" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Correct! Social engineering is a manipulation technique that exploits human psychology to gain confidential information."
                },
                new QuizQuestion
                {
                    Question = "True or False: Antivirus software can protect you from all cyber threats.",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswerIndex = 1,
                    Explanation = "False! While antivirus is important, no single solution protects against all threats. Use multiple layers of security."
                },
                new QuizQuestion
                {
                    Question = "What should you do to protect your privacy online?",
                    Options = new List<string> { "A) Share everything on social media", "B) Use privacy settings on your accounts", "C) Never use the internet", "D) Use the same password everywhere" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Correct! Use privacy settings to control what information you share and who can see it."
                },
                new QuizQuestion
                {
                    Question = "True or False: Updating your software regularly helps protect against security vulnerabilities.",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswerIndex = 0,
                    Explanation = "True! Software updates often include security patches that fix known vulnerabilities."
                }
            };
        }
    }
}