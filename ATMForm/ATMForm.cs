// ATMForm.cs
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ATMApp
{
    public partial class ATMForm : Form
    {
        private readonly string username = "1";             // Read-only string for login username; cannot be changed at runtime.
        private readonly string password = "2";             // Read-only string for login password.
        private string pin = "14679";                       // Stored PIN value for the account, modifiable when user changes PIN.
        private decimal balance = 1000m;                    // Starting balance; using decimal for precise currency representation.
        private readonly List<string> miniStatement = new List<string>(); // Store the last few transactions (3)

        public ATMForm()
        {
            InitializeComponent();                          // Windows forms includes it to start designer
            LoginPanel.Visible = true;                      // Login is visible until input is done.
            MainMenuPanel.Visible = false;
        }

        private void LoginButton_Click(object sender, EventArgs e)  // Event handler, what happens after login button is clicked
        {
            if (UsernameTextBox.Text == username && PasswordTextBox.Text == password)   // Checks if both username and password is correct
            {
                LoginPanel.Visible = false;                 // Login panel is off
                MainMenuPanel.BringToFront();               // forces Menu panel to be on top
                MainMenuPanel.Visible = true;               // Brings Menu panel
            }
            else
            {
                MessageBox.Show("Invalid username or password");    // If username/password is incorrect, provides a msg
            }
        }

        private void MenuSelect(int choice)                         // tracks the user menu selection
        {
            switch (choice)
            {
                case 1:
                    MessageBox.Show($"Current Balance: £{balance}");    // Button 1, shows Balance amount
                    break;
                case 2:
                    {
                        decimal withdrawAmount = PromptAmount("Withdraw Amount");   // Prompts amount to Withdraw from Balance
                        if (withdrawAmount > 0 && balance >= withdrawAmount)        // If amount is > 0 AND not equal or more then Balance
                        {
                            balance -= withdrawAmount;                              // Deducts from Balance
                            miniStatement.Add($"Withdraw: £{withdrawAmount}");      // Stores the tx in slot for statement
                            MessageBox.Show($"New Balance: £{balance}");            // Shows new Balance
                        }
                        else
                        {
                            MessageBox.Show("Insufficient balance or invalid input");   // In case of letter/symbol input or insufficient value, prompts error
                        }
                        break;
                    }
                case 3:
                    {
                        decimal depositAmount = PromptAmount("Deposit Amount");      // Deposits the desired amount
                        if (depositAmount > 0)                                       // Check if its > 0
                        {
                            balance += depositAmount;                                // Adds amount to Balance
                            miniStatement.Add($"Deposit: £{depositAmount}");         // Stores the tx in slot for statement
                            MessageBox.Show($"New Balance: £{balance}");             // Shows new Balance
                        }
                        else
                        {
                            MessageBox.Show("Invalid deposit amount");               // Else if invalid input
                        }
                        break;
                    }
                case 4:
                    {
                        string recipient = PromptInput("Recipient Account Number");  // Transfers money to another account
                        decimal transferAmount = PromptAmount("Transfer Amount");    // Enter amount to tx
                        if (!string.IsNullOrWhiteSpace(recipient) && transferAmount > 0 && balance >= transferAmount)   // Checks if its NOT empty/space or other character AND tx amount is > 0 AND Balance is > then tranferable amount
                        {
                            balance -= transferAmount;                               // Deducts from Balance
                            miniStatement.Add($"Transfer to {recipient}: £{transferAmount}");
                            MessageBox.Show($"Transferred £{transferAmount} to {recipient}\nNew Balance: £{balance}");  // Msg that amount has been tx
                        }
                        else
                        {
                            MessageBox.Show("Insufficient balance or invalid input");   // Else if invalid input
                        }
                        break;
                    }
                case 5:
                    {
                        string newPIN = PromptInput("Enter new PIN (at least 4 digits)");   
                        if (!string.IsNullOrEmpty(newPIN) && newPIN.Length >= 4 && int.TryParse(newPIN, out _)) // Checks if pin is NOT empty/space AND minimum length => 4 AND with TryParse checking if string can be converted to INT, then discarding with > out _
                        {
                            pin = newPIN;       // Rewrites existing pin with new one
                            string strength = newPIN.Length >= 6 ? "Strong" : newPIN.Length == 5 ? "Moderate" : "Weak"; // Comments the pin difficulty
                            MessageBox.Show($"PIN changed successfully. Strength: {strength}");                         // Provides msg about pin strenght
                        }
                        else
                        {
                            MessageBox.Show("Invalid PIN. Must be numeric and at least 4 digits.");                     // If not digit, gives error
                        }
                        break;
                    }
                case 6:
                    {
                        int count = miniStatement.Count;                                                        // Provide 3 mini statements
                        List<string> lastTransactions = count <= 3 ? new List<string>(miniStatement) : miniStatement.GetRange(count - 3, 3);    // If tx is <=3 ? copy all tx to the list, else show last 3 tx
                        string statement = string.Join("\n", lastTransactions);     // Makes string and grabs 3 tx and with /n makes 3 lines
                        MessageBox.Show("Last Transactions:\n" + statement);        // Compiles all statement into msg to view
                        break;
                    }
                case 7:
                    MainMenuPanel.Visible = false;
                    LoginPanel.Visible = true;
                    UsernameTextBox.Text = string.Empty;
                    PasswordTextBox.Text = string.Empty;
                    break;
                default:
                    MessageBox.Show("Invalid Option");
                    break;
            }
        }

        private decimal PromptAmount(string message)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(message, "ATM");
            return decimal.TryParse(input, out decimal result) ? result : -1;
        }

        private string PromptInput(string message)
        {
            return Microsoft.VisualBasic.Interaction.InputBox(message, "ATM");
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag?.ToString(), out int choice))
            {
                MenuSelect(choice);
            }
        }
        private Panel LoginPanel;
        private Label Username;
        private Panel MainMenuPanel;

        private void InitializeComponent()
        {
            LoginPanel = new Panel();
            LoginButton = new Button();
            Password = new Label();
            PasswordTextBox = new TextBox();
            UsernameTextBox = new TextBox();
            Username = new Label();
            MainMenuPanel = new Panel();
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            LoginPanel.SuspendLayout();
            MainMenuPanel.SuspendLayout();
            SuspendLayout();
            // 
            // LoginPanel
            // 
            LoginPanel.Controls.Add(LoginButton);
            LoginPanel.Controls.Add(Password);
            LoginPanel.Controls.Add(PasswordTextBox);
            LoginPanel.Controls.Add(UsernameTextBox);
            LoginPanel.Controls.Add(Username);
            LoginPanel.Dock = DockStyle.Left;
            LoginPanel.Location = new Point(0, 0);
            LoginPanel.Name = "LoginPanel";
            LoginPanel.Size = new Size(353, 334);
            LoginPanel.TabIndex = 0;
            // 
            // LoginButton
            // 
            LoginButton.Location = new Point(140, 193);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(75, 23);
            LoginButton.TabIndex = 4;
            LoginButton.Text = "Login";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.Location = new Point(144, 108);
            Password.Name = "Password";
            Password.Size = new Size(56, 21);
            Password.TabIndex = 3;
            Password.Text = "Password";
            Password.UseCompatibleTextRendering = true;
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Location = new Point(126, 143);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.Size = new Size(100, 23);
            PasswordTextBox.TabIndex = 2;
            PasswordTextBox.UseSystemPasswordChar = true;
            // 
            // UsernameTextBox
            // 
            UsernameTextBox.Location = new Point(126, 53);
            UsernameTextBox.Name = "UsernameTextBox";
            UsernameTextBox.Size = new Size(100, 23);
            UsernameTextBox.TabIndex = 1;
            // 
            // Username
            // 
            Username.AutoSize = true;
            Username.Location = new Point(140, 24);
            Username.Name = "Username";
            Username.Size = new Size(60, 15);
            Username.TabIndex = 0;
            Username.Text = "Username";
            // 
            // MainMenuPanel
            // 
            MainMenuPanel.Controls.Add(button7);
            MainMenuPanel.Controls.Add(button6);
            MainMenuPanel.Controls.Add(button5);
            MainMenuPanel.Controls.Add(button4);
            MainMenuPanel.Controls.Add(button3);
            MainMenuPanel.Controls.Add(button2);
            MainMenuPanel.Controls.Add(button1);
            MainMenuPanel.Dock = DockStyle.Left;
            MainMenuPanel.Location = new Point(353, 0);
            MainMenuPanel.Name = "MainMenuPanel";
            MainMenuPanel.Size = new Size(341, 334);
            MainMenuPanel.TabIndex = 1;
            // 
            // button7
            // 
            button7.Location = new Point(126, 190);
            button7.Name = "button7";
            button7.Size = new Size(103, 23);
            button7.TabIndex = 6;
            button7.Tag = "7";
            button7.Text = "Logout";
            button7.UseVisualStyleBackColor = true;
            button7.Click += MenuButton_Click;
            // 
            // button6
            // 
            button6.Location = new Point(126, 161);
            button6.Name = "button6";
            button6.Size = new Size(103, 23);
            button6.TabIndex = 5;
            button6.Tag = "6";
            button6.Text = "Mini Statement";
            button6.UseVisualStyleBackColor = true;
            button6.Click += MenuButton_Click;
            // 
            // button5
            // 
            button5.Location = new Point(126, 132);
            button5.Name = "button5";
            button5.Size = new Size(103, 23);
            button5.TabIndex = 4;
            button5.Tag = "5";
            button5.Text = "Change Pin";
            button5.UseVisualStyleBackColor = true;
            button5.Click += MenuButton_Click;
            // 
            // button4
            // 
            button4.Location = new Point(126, 103);
            button4.Name = "button4";
            button4.Size = new Size(103, 23);
            button4.TabIndex = 3;
            button4.Tag = "4";
            button4.Text = "Transfer";
            button4.UseVisualStyleBackColor = true;
            button4.Click += MenuButton_Click;
            // 
            // button3
            // 
            button3.Location = new Point(126, 74);
            button3.Name = "button3";
            button3.Size = new Size(103, 23);
            button3.TabIndex = 2;
            button3.Tag = "3";
            button3.Text = "Deposit";
            button3.UseVisualStyleBackColor = true;
            button3.Click += MenuButton_Click;
            // 
            // button2
            // 
            button2.Location = new Point(126, 45);
            button2.Name = "button2";
            button2.Size = new Size(103, 23);
            button2.TabIndex = 1;
            button2.Tag = "2";
            button2.Text = "Withdraw";
            button2.UseVisualStyleBackColor = true;
            button2.Click += MenuButton_Click;
            // 
            // button1
            // 
            button1.Location = new Point(126, 16);
            button1.Name = "button1";
            button1.Size = new Size(103, 23);
            button1.TabIndex = 0;
            button1.Tag = "1";
            button1.Text = "Check Balance";
            button1.UseVisualStyleBackColor = true;
            button1.Click += MenuButton_Click;
            // 
            // ATMForm
            // 
            ClientSize = new Size(349, 334);
            Controls.Add(MainMenuPanel);
            Controls.Add(LoginPanel);
            Name = "ATMForm";
            LoginPanel.ResumeLayout(false);
            LoginPanel.PerformLayout();
            MainMenuPanel.ResumeLayout(false);
            ResumeLayout(false);

        }
        private TextBox UsernameTextBox;
        private Button LoginButton;
        private Label Password;
        private TextBox PasswordTextBox;
        private Button button7;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
    }
}
