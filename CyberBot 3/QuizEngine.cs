using System;
using System.Collections.Generic;

namespace CyberBot
{
    public class QuizQuestion
    {
        public string QuestionText { get; set; } = string.Empty;
        public List<string>? Options { get; set; }
        public string CorrectAnswer { get; set; } = string.Empty;
        public string Explanation { get; set; } = string.Empty;
        public bool IsTrueFalse { get; set; }
    }
    public class QuizEngine
    {
        private List<QuizQuestion> _questions = new List<QuizQuestion>();
        private int _currentIndex;
        public int Score { get; private set; }
        public QuizEngine()
        {
            ResetQuiz();
        }
        public void ResetQuiz()
        {
            _currentIndex = 0;
            Score = 0;
            LoadQuestions();
        }
        private void LoadQuestions()
        {
            _questions = new List<QuizQuestion>
            {
                new QuizQuestion {
                    QuestionText = "What should you do if you receive an email asking for your password?",
                    Options = new List<string> { "Reply with your password", "Delete the email", "Report the email as phishing", "Ignore it" },
                    CorrectAnswer = "Report the email as phishing",
                    Explanation = "Reporting helps security teams block the attacker campus-wide and flags identical scams targeting others.",
                    IsTrueFalse = false
                },
                new QuizQuestion {
                    QuestionText = "Two-Factor Authentication (2FA) completely guarantees your account can never be hacked.",
                    CorrectAnswer = "False",
                    Explanation = "While 2FA blocks 99% of automated attacks, sophisticated methods like session hijacking or SIM swapping can bypass it.",
                    IsTrueFalse = true
                },
                new QuizQuestion {
                    QuestionText = "Which password is historically the most robust against brute-force security cracks?",
                    Options = new List<string> { "P@ssword123!", "CorrectHorseBatteryStaple", "Admin2026", "MyBirthDay1998" },
                    CorrectAnswer = "CorrectHorseBatteryStaple",
                    Explanation = "Longer passphrases generate exponentially massive search spaces for brute-force dictionaries than short substituted keywords.",
                    IsTrueFalse = false
                },
                new QuizQuestion {
                    QuestionText = "Phishing attacks only occur via corporate email communications.",
                    CorrectAnswer = "False",
                    Explanation = "Phishing occurs across SMS (Smishing), voice calls (Vishing), messaging apps, and direct social media DMs.",
                    IsTrueFalse = true
                },
                new QuizQuestion {
                    QuestionText = "What does the 'S' stand for within a secure website URL prefix (HTTPS)?",
                    Options = new List<string> { "System", "Server", "Secure", "Speed" },
                    CorrectAnswer = "Secure",
                    Explanation = "It indicates that all transit communications are layered over an active, mathematically encrypted SSL/TLS tunnel.",
                    IsTrueFalse = false
                },
                new QuizQuestion {
                    QuestionText = "Public Wi-Fi hot-spots without password configurations are safe for checking online banking balances.",
                    CorrectAnswer = "False",
                    Explanation = "Attackers can intercept your payload using packet sniffers or 'Man-in-the-Middle' rogue router clones.",
                    IsTrueFalse = true
                },
                new QuizQuestion {
                    QuestionText = "What is the primary objective of a standard corporate Social Engineering attack?",
                    Options = new List<string> { "Cracking hardware BIOS keys", "Manipulating humans into breaking security protocols", "Overloading bandwidth networks", "Encrypting database servers" },
                    CorrectAnswer = "Manipulating humans into breaking security protocols",
                    Explanation = "Social engineers target human psychology (trust, panic, greed) rather than executing direct technical exploits.",
                    IsTrueFalse = false
                },
                new QuizQuestion {
                    QuestionText = "Antivirus software renders an operating system immune to zero-day malicious malware executions.",
                    CorrectAnswer = "False",
                    Explanation = "Zero-day threats exploit undocumented flaws before signature patterns or heuristic defense defenses are compiled.",
                    IsTrueFalse = true
                },
                new QuizQuestion {
                    QuestionText = "What should you configure immediately on your devices when a software patch update drops?",
                    Options = new List<string> { "Postpone for 3 months", "Install it immediately", "Uninstall the program", "Ignore the alert system" },
                    CorrectAnswer = "Install it immediately",
                    Explanation = "Updates frequently contain hot-fixes for security exposures currently being actively exploited by attackers.",
                    IsTrueFalse = false
                },
                new QuizQuestion {
                    QuestionText = "Using the same strong root password across multiple cloud accounts is an acceptable structural safety technique.",
                    CorrectAnswer = "False",
                    Explanation = "Credential stuffing allows attackers who breach one weak platform to compromise your identical profiles across others.",
                    IsTrueFalse = true
                },
                new QuizQuestion {
                    QuestionText = "What tool safely manages unique, high-entropy password strings across dozens of online platforms?",
                    Options = new List<string> { "A text file on the Desktop", "A physical note card under the keyboard", "A dedicated Password Manager", "Your browser auto-fill storage history" },
                    CorrectAnswer = "A dedicated Password Manager",
                    Explanation = "Dedicated managers store credentials inside strongly encrypted software vaults protected by robust master cryptographic hash structures.",
                    IsTrueFalse = false
                },
                new QuizQuestion {
                    QuestionText = "An organization's internal workforce often constitutes its largest operational threat landscape exposure.",
                    CorrectAnswer = "True",
                    Explanation = "Accidental data leaks, phishing clicks, and weak personal credential hygiene make insiders a common exploit target.",
                    IsTrueFalse = true
                }
            };
        }
        public bool IsFinished => _currentIndex >= _questions.Count;
        public int TotalQuestions => _questions.Count;
        public QuizQuestion? GetCurrentQuestion() => IsFinished ? null : _questions[_currentIndex];
        public bool CheckAnswer(string input, out string feedback)
        {
            var q = GetCurrentQuestion();
            if (q == null) { feedback = ""; return false; }
            bool isCorrect = q.CorrectAnswer.Equals((input ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
            if (isCorrect) Score++;
            feedback = isCorrect ? $"Correct! {q.Explanation}" : $"Incorrect! The right answer was: {q.CorrectAnswer}. {q.Explanation}";
            _currentIndex++;
            return isCorrect;
        }
        public string GetPerformanceSummary()
        {
            // Safeguard against DivideByZeroException if TotalQuestions is zero
            if (TotalQuestions == 0) return "No questions loaded.";

            double ratio = (double)Score / TotalQuestions;
            if (ratio >= 0.85) return $"Great job! You're a cybersecurity pro! Final Score: {Score}/{TotalQuestions}";
            if (ratio >= 0.50) return $"Good effort! Keep learning to stay safe online! Final Score: {Score}/{TotalQuestions}";
            return $"Security Review Required! Spend more time studying basic security hygiene paradigms. Final Score: {Score}/{TotalQuestions}";
        }
    }
}