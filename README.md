# prog6221-poe-part-3
# Cybersecurity Awareness Bot

## Student Information

**Student Name: Mahapa josias khwinana

**Student Number: st 10497258
**Module:** Programming

**Project:** Cybersecurity Awareness Chatbot – Part 2

---

## Project Overview

The Cybersecurity Awareness Bot is a C# Windows Forms application designed to educate users about cybersecurity topics such as phishing, password safety, safe browsing, scams, and privacy.

The chatbot interacts with users through a graphical user interface (GUI) and provides useful cybersecurity tips while demonstrating conversational AI concepts.

---

## Features Implemented

### Part 1 Features

* User-friendly chatbot interaction
* Cybersecurity awareness education
* Phishing information
* Password safety guidance
* Safe browsing advice
* General question responses
* Audio greeting support
* GUI interface using Windows Forms

### Part 2 Features

#### Keyword Recognition

The chatbot detects cybersecurity-related keywords including:

* Phishing
* Password
* Privacy
* Scam
* Safe Browsing

#### Random Responses

The chatbot selects random responses from predefined collections to make conversations more dynamic.

#### Memory and Recall

The chatbot remembers topics the user is interested in and can recall them later when asked.

Example:

User:

> I am interested in phishing.

Bot:

> Great! I'll remember that you're interested in phishing.

User:

> Remember?

Bot:

> You told me you are interested in phishing.

#### Sentiment Detection

The chatbot responds appropriately when users express emotions such as:

* Worried
* Frustrated
* Curious

#### Conversation Flow

Users can continue a topic by asking:

* More
* Another tip

The chatbot provides additional information related to the current cybersecurity topic.



## Technologies Used

* C#
* .NET Framework
* Windows Forms
* Visual Studio 2022



## Project Structure

### MainForm.cs

Handles:

* User interface
* Displaying messages
* User input
* Communication with the chatbot

### Chatbot.cs

Handles:

* Cybersecurity responses
* Keyword recognition
* Memory features
* Sentiment analysis
* Conversation management

### AudioPlayer.cs

Responsible for playing the welcome audio file.

### Program.cs

Application entry point.



## How to Run the Application

1. Open the solution in Visual Studio.
2. Build the project.
3. Run the application.
4. Type messages into the input box.
5. Click the Send button.
6. Interact with the chatbot.



## Example Questions

Try asking:

* What is phishing?
* Tell me about passwords.
* Give me privacy tips.
* I am worried about cyber attacks.
* I am curious about scams.
* More
* Another tip
* Remember



## Cybersecurity Topics Covered

### Phishing

* Suspicious links
* Fake emails
* Identity theft prevention

### Password Safety

* Strong password creation
* Password managers
* Unique passwords

### Safe Browsing

* HTTPS verification
* Safe downloads
* Browser updates

### Privacy

* Personal information protection
* Two-factor authentication
* Privacy settings

### Scams

* Online fraud awareness
* Fake advertisements
* Social engineering attacks



## Future Improvements

* Database integration
* Voice recognition
* More cybersecurity topics
* AI-powered responses
* User accounts and profiles
* Chat history storage


## Conclusion

The Cybersecurity Awareness Bot provides users with practical cybersecurity knowledge through an interactive chatbot interface. The project demonstrates the implementation of GUI development, dictionaries, collections, random responses, memory management, sentiment analysis, and conversational flow in C#.

