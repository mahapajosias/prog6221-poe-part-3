using System;
using System.Collections.Generic;

public class Chatbot
{
    private string userName;
    private bool isRunning = true;

    // PART 2 VARIABLES
    private string favouriteTopic = "";
    private string currentTopic = "";

    // Added 'readonly' to resolve compiler warnings
    private readonly Random random = new Random();
    private readonly Dictionary<string, List<string>> keywordResponses = new Dictionary<string, List<string>>();

    // Default Constructor (0 arguments)
    public Chatbot()
    {
        userName = "User";
        InitializeBot();
    }

    // FIX: Added the missing 1-argument constructor for GUI initialization
    public Chatbot(string name)
    {
        userName = string.IsNullOrWhiteSpace(name) ? "User" : name;
        InitializeBot();
    }

    private void InitializeBot()
    {
        keywordResponses.Add("phishing", new List<string>
        {
            "Never click suspicious email links.",
            "Check the sender's email carefully.",
            "Phishing emails often create urgency."
        });

        keywordResponses.Add("password", new List<string>
        {
            "Use strong passwords with symbols.",
            "Avoid personal information in passwords.",
            "Use different passwords for every account."
        });

        // FIX: Added "safe browsing" key to prevent KeyNotFoundException when calling "another tip"
        keywordResponses.Add("safe browsing", new List<string>
        {
            "Always check URLs before clicking.",
            "Look for 'https://' and the padlock icon.",
            "Avoid downloading from untrusted sites.",
            "Keep your browser updated!"
        });

        keywordResponses.Add("privacy", new List<string>
        {
            "Review privacy settings regularly.",
            "Avoid sharing personal information online.",
            "Enable two-factor authentication."
        });

        keywordResponses.Add("scam", new List<string>
        {
            "Scammers often pretend to be trusted companies.",
            "Never send money to strangers online.",
            "Be careful of suspicious advertisements."
        });
    }

    // FIX: Added the public ProcessMessage method for your GUI backend link
    public string ProcessMessage(string question)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return "Please type a question.";
        }

        question = question.ToLower();

        // Check if user is asking for more information on the current topic
        if (question.Contains("more") || question.Contains("another tip"))
        {
            return GetContinueConversationMessage();
        }

        // Scan for keywords matching dictionary keys
        foreach (var keyword in keywordResponses.Keys)
        {
            if (question.Contains(keyword))
            {
                currentTopic = keyword;
                List<string> responses = keywordResponses[keyword];
                int index = random.Next(responses.Count);
                return responses[index];
            }
        }

        // Fallback to general conversational questions
        return GetGeneralQuestionResponse(question);
    }

    private string GetContinueConversationMessage()
    {
        if (!string.IsNullOrEmpty(currentTopic))
        {
            List<string> responses = keywordResponses[currentTopic];
            int index = random.Next(responses.Count);
            return $"Here is another tip about {currentTopic}: {responses[index]}";
        }

        return "Please ask about a cybersecurity topic first (like passwords or phishing).";
    }

    private string GetGeneralQuestionResponse(string question)
    {
        if (question.Contains("how are you"))
        {
            return $"I'm just a program, {userName}, but I'm here to help you stay safe online!";
        }
        if (question.Contains("purpose"))
        {
            return "My purpose is to help you understand cybersecurity and stay safe online.";
        }
        if (question.Contains("hello") || question.Contains("hi"))
        {
            return $"Hello {userName}! 👋";
        }
        if (question.Contains("help"))
        {
            return "Ask me about phishing, passwords, safe browsing, scams, or privacy.";
        }
        if (question.Contains("interested"))
        {
            // FIX: Guard against blank currentTopic edge case
            if (!string.IsNullOrEmpty(currentTopic))
            {
                favouriteTopic = currentTopic;
                return $"Great! I'll remember that you're interested in {favouriteTopic}.";
            }
            return "What topic are you interested in? Ask me about a specific topic first!";
        }
        if (question.Contains("remember"))
        {
            if (!string.IsNullOrEmpty(favouriteTopic))
            {
                return $"You told me you are interested in {favouriteTopic}.";
            }
            return "I do not remember a favourite topic yet.";
        }
        if (question.Contains("worried"))
        {
            return "It is understandable to feel worried about cyber threats. Stay cautious online and avoid suspicious links.";
        }
        if (question.Contains("frustrated"))
        {
            return "Cybersecurity can feel overwhelming sometimes. Take things step by step and practice safe habits.";
        }
        if (question.Contains("curious"))
        {
            return "Curiosity helps you learn more about cybersecurity.";
        }

        return "I didn't quite understand that. Could you rephrase or ask about passwords, phishing, or privacy?";
    }

    // --- CONSOLE LEGACY METHODS ---
    // Kept in case your application still runs a legacy Console fallback pipeline
    public void Start()
    {
        Console.Write("Hello! I'm your Cybersecurity Awareness Assistant.\nPlease enter your name: ");
        userName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(userName))
        {
            userName = "User";
        }

        Console.WriteLine($"Nice to meet you, {userName}!");
        ShowMainMenu();
    }

    private void ShowMainMenu()
    {
        while (isRunning)
        {
            Console.WriteLine($"\nWelcome back, {userName}!");
            Console.WriteLine("1. Ask about Phishing\n2. Ask about Password Safety\n3. Ask about Safe Browsing\n4. General Questions\n5. Exit");
            Console.Write("\nYour choice: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1": currentTopic = "phishing"; Console.WriteLine(ProcessMessage("phishing")); break;
                case "2": currentTopic = "password"; Console.WriteLine(ProcessMessage("password")); break;
                case "3": currentTopic = "safe browsing"; Console.WriteLine(ProcessMessage("safe browsing")); break;
                case "4": GeneralQuestions(); break;
                case "5": isRunning = false; break;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private void GeneralQuestions()
    {
        Console.WriteLine("\n--- GENERAL QUESTIONS (Type 'back' to exit) ---");
        while (true)
        {
            Console.Write($"\n{userName}, what would you like to ask? ");
            string question = Console.ReadLine();
            if (question?.ToLower() == "back") break;
            Console.WriteLine(ProcessMessage(question));
        }
    }
}