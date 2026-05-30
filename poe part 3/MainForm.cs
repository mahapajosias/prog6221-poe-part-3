using System;
using System.Drawing;
using System.Windows.Forms;

namespace CyberSecurityBotGUI
{
    public partial class MainForm : Form
    {
        private Chatbot chatbot;

        public MainForm()
        {
            InitializeComponent();

            chatbot = new Chatbot();

            AudioPlayer.PlayGreeting();

            DisplayBotMessage("Hello! Welcome to the Cybersecurity Awareness Bot.");
            DisplayBotMessage("Ask me about phishing, password safety, safe browsing, scams, or privacy.");
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string input = txtUserInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                DisplayBotMessage("Please type something.");
                return;
            }

            DisplayUserMessage(input);

            string response = chatbot.ProcessMessage(input);

            DisplayBotMessage(response);

            txtUserInput.Clear();
            txtUserInput.Focus();
        }

        public void DisplayBotMessage(string message)
        {
            rtbChat.SelectionColor = Color.Green;

            rtbChat.AppendText(
                "BOT: " + message + Environment.NewLine);

            rtbChat.ScrollToCaret();
        }

        public void DisplayUserMessage(string message)
        {
            rtbChat.SelectionColor = Color.Blue;

            rtbChat.AppendText(
                "YOU: " + message + Environment.NewLine);

            rtbChat.ScrollToCaret();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.Black;

            rtbChat.BackColor = Color.Black;
            rtbChat.ForeColor = Color.White;

            lblTitle.ForeColor = Color.Cyan;

            btnSend.BackColor = Color.DarkSlateGray;
            btnSend.ForeColor = Color.White;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void txtUserInput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}