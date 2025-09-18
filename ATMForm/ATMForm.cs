using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;

namespace ATMApp
{
    public partial class MainForm : Form
    {
        // --- Auth / account state ---
        private readonly string username = "1";
        private readonly string password = "2";
        private string pin = "3";

        private decimal balance = 1000m;
        private readonly List<string> miniStatement = new List<string>();

        private int logoutCountdown = 0;

        public MainForm()
        {
            InitializeComponent();

            // window basics
            this.Text = "ATM Demo";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(300, 360);
            LoginPanel.Visible = true;
            MainMenuPanel.Visible = false;
        }

        // ---- Events wired in Designer ----
        private void LoginButton_Click(object sender, EventArgs e)
        {
            if (UsernameTextBox.Text == username && PasswordTextBox.Text == password && PinTextBox.Text == pin)
            {
                LoginPanel.Visible = false;
                MainMenuPanel.BringToFront();
                MainMenuPanel.Visible = true;
                CountdownLabel.Visible = false;
            }
            else
            {
                UsernameTextBox.Text = string.Empty;
                PasswordTextBox.Text = string.Empty;
                PinTextBox.Text = string.Empty;
                MessageBox.Show("Invalid username or password");    // If username/password is incorrect, provides a msg
            }
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            if (sender is Button b && int.TryParse(Convert.ToString(b.Tag), out int choice))
                MenuSelect(choice);
        }

        private void PinTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true; // numeric only
        }

        private void LogoutTimer_Tick(object sender, EventArgs e)
        {
            logoutCountdown--;
            if (logoutCountdown > 0)
            {
                UpdateCountdownLabel();
            }
            else
            {
                LogoutTimer.Stop();
                DoLogout();
            }
        }

        // ---- Menu logic ----
        private void MenuSelect(int choice)
        {
            switch (choice)
            {
                case 1: // Balance
                    MessageBox.Show($"Current Balance: {balance:C}");
                    break;

                case 2: // Withdraw
                    {
                        string input = PromptInput("Withdraw Amount");

                        if (string.IsNullOrWhiteSpace(input)) { MessageBox.Show("Amount is required."); break; }
                        if (input.Contains(" ")) { MessageBox.Show("Amount cannot contain spaces."); break; }
                        if (Regex.IsMatch(input, "[a-zA-Z]")) { MessageBox.Show("Amount cannot contain letters."); break; }
                        if (!decimal.TryParse(input, out decimal amount)) { MessageBox.Show("Invalid number format."); break; }
                        if (amount <= 0) { MessageBox.Show("Enter a positive amount."); break; }
                        if (amount > balance) { MessageBox.Show("Insufficient funds."); break; }

                        balance -= amount;
                        AddMini($"Withdraw: {amount:C}");
                        MessageBox.Show($"Withdrawn {amount:C}. New Balance: {balance:C}"); break;
                    }

                case 3: // Deposit
                    {
                        string input = PromptInput("Deposit Amount");

                        if (string.IsNullOrWhiteSpace(input)) { MessageBox.Show("Amount is required."); break; }
                        if (input.Contains(" ")) { MessageBox.Show("Amount cannot contain spaces."); break; }
                        if (Regex.IsMatch(input, "[a-zA-Z]")) { MessageBox.Show("Amount cannot contain letters."); break; }
                        if (!decimal.TryParse(input, out decimal amount)) { MessageBox.Show("Invalid number format."); break; }
                        if (amount <= 0) { MessageBox.Show("Enter a positive amount."); break; }


                        balance += amount;
                        AddMini($"Deposit: {amount:C}");
                        MessageBox.Show($"Deposited {amount:C}. New Balance: {balance:C}");
                        break;
                    }

                case 4: // Transfer
                    {
                        string recipient = PromptInput("Recipient account");

                        if (string.IsNullOrWhiteSpace(recipient)) { MessageBox.Show("Recipient required."); break; }
                        if (!System.Text.RegularExpressions.Regex.IsMatch(recipient, @"^\d{8}$"))
                        {
                            MessageBox.Show("Account must be 8 digits. Please try again");
                            break;
                        }

                        string input = PromptInput("Transfer Amount");

                        if (!decimal.TryParse(input, out decimal amount)) { MessageBox.Show("Invalid number format."); break; }
                        if (amount <= 0) { MessageBox.Show("Enter a positive amount."); break; }
                        if (amount > balance) { MessageBox.Show("Insufficient funds."); break; }

                        balance -= amount;
                        AddMini($"Transfer to {recipient}: {amount:C}");
                        MessageBox.Show($"Transferred {amount:C} to {recipient}. New Balance: {balance:C}");
                        break;
                    }

                case 5: // Change PIN
                    {
                        string oldPIN = PromptInput("Enter your current PIN");

                        if (string.IsNullOrWhiteSpace(oldPIN)) { MessageBox.Show("PIN is required."); break; }
                        if (oldPIN != pin) { MessageBox.Show("Incorrect current PIN."); break; }

                        string newPIN = PromptInput("Enter new PIN (4–6 digits)");
                        if (string.IsNullOrWhiteSpace(newPIN)) { MessageBox.Show("New PIN is required."); break; }
                        if (newPIN.Length < 4 || newPIN.Length > 6) { MessageBox.Show("PIN must be 4–6 digits."); break; }
                        if (!Regex.IsMatch(newPIN, @"^\d+$")) { MessageBox.Show("PIN must contain only digits."); break; }

                        string confirmPIN = PromptInput("Re-enter new PIN to confirm");
                        if (string.IsNullOrWhiteSpace(confirmPIN)) { MessageBox.Show("Confirmation PIN is required."); break; }
                        if (newPIN != confirmPIN) { MessageBox.Show("PIN entries do not match. Please try again."); break; }

                        pin = newPIN;

                        string strength = newPIN.Length >= 6 ? "Strong" : newPIN.Length == 5 ? "Moderate" : "Weak";
                        MessageBox.Show($"PIN changed successfully. Strength: {strength}");

                        // auto logout with countdown
                        if (!MainMenuPanel.Visible) { MainMenuPanel.Visible = true; MainMenuPanel.BringToFront(); }
                        StartLogoutCountdown(3);
                        break;
                    }

                case 6: // Mini statement (last 3)
                    {
                        var list = miniStatement.Count <= 3
                            ? miniStatement
                            : miniStatement.GetRange(miniStatement.Count - 3, 3);
                        MessageBox.Show(list.Count == 0 ? "No transactions yet." : string.Join(Environment.NewLine, list));
                        break;
                    }

                case 7: // Logout
                    DoLogout();
                    break;

                default:
                    MessageBox.Show("Invalid option.");
                    break;
            }
        }

        // ---- Helpers ----
        private bool AllDigits(string s)
        {
            for (int i = 0; i < s.Length; i++)
                if (!char.IsDigit(s[i])) return false;
            return true;
        }

        private void AddMini(string entry) =>
            miniStatement.Add($"{DateTime.Now:HH:mm} - {entry}");

        private void DoLogout()
        {
            LogoutTimer.Stop();
            CountdownLabel.Visible = false;

            MainMenuPanel.Visible = false;
            LoginPanel.Visible = true;

            UsernameTextBox.Text = "";
            PasswordTextBox.Text = "";
            PinTextBox.Text = "";
            UsernameTextBox.Focus();
        }

        private void StartLogoutCountdown(int seconds)
        {
            logoutCountdown = seconds;
            UpdateCountdownLabel();
            CountdownLabel.Visible = true;
            LogoutTimer.Stop();
            LogoutTimer.Start();
        }

        private void UpdateCountdownLabel()
        {
            CountdownLabel.Text = $"You will be logged out in {logoutCountdown}...";

            // Position just below the Logout button (button7)
            int x = button7.Left + (button7.Width - CountdownLabel.PreferredWidth) / 2;
            int y = button7.Bottom + 10; // 10px below

            CountdownLabel.Location = new Point(x, y);
            CountdownLabel.BringToFront();
        }

        private string PromptInput(string title)
        {
            using (var f = new Form())
            using (var tb = new TextBox())
            using (var ok = new Button())
            using (var cancel = new Button())
            using (var lbl = new Label())
            {
                f.Text = title;
                f.StartPosition = FormStartPosition.CenterParent;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.ClientSize = new Size(320, 130);
                f.MinimizeBox = false;
                f.MaximizeBox = false;
                f.ShowInTaskbar = false;

                lbl.Text = title; lbl.AutoSize = true; lbl.Location = new Point(12, 12);
                tb.Location = new Point(12, 40); tb.Width = 296;
                ok.Text = "OK"; ok.Location = new Point(152, 80); ok.DialogResult = DialogResult.OK;
                cancel.Text = "Cancel"; cancel.Location = new Point(233, 80); cancel.DialogResult = DialogResult.Cancel;

                f.Controls.AddRange(new Control[] { lbl, tb, ok, cancel });
                f.AcceptButton = ok; f.CancelButton = cancel;

                return f.ShowDialog(this) == DialogResult.OK ? tb.Text : string.Empty;
            }
        }
        private Panel LoginPanel;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            LoginPanel = new Panel();
            LoginButton = new Button();
            PIN = new Label();
            PinTextBox = new TextBox();
            PasswordTextBox = new TextBox();
            label1 = new Label();
            UsernameTextBox = new TextBox();
            Usarename = new Label();
            CountdownLabel = new Label();
            MainMenuPanel = new Panel();
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            LogoutTimer = new System.Windows.Forms.Timer(components);
            LoginPanel.SuspendLayout();
            MainMenuPanel.SuspendLayout();
            SuspendLayout();
            // 
            // LoginPanel
            // 
            LoginPanel.Controls.Add(LoginButton);
            LoginPanel.Controls.Add(PIN);
            LoginPanel.Controls.Add(PinTextBox);
            LoginPanel.Controls.Add(PasswordTextBox);
            LoginPanel.Controls.Add(label1);
            LoginPanel.Controls.Add(UsernameTextBox);
            LoginPanel.Controls.Add(Usarename);
            LoginPanel.Dock = DockStyle.Left;
            LoginPanel.Location = new Point(0, 0);
            LoginPanel.Name = "LoginPanel";
            LoginPanel.Size = new Size(318, 540);
            LoginPanel.TabIndex = 0;
            // 
            // LoginButton
            // 
            LoginButton.Location = new Point(122, 269);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(60, 23);
            LoginButton.TabIndex = 6;
            LoginButton.Text = "Login";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // PIN
            // 
            PIN.AutoSize = true;
            PIN.Location = new Point(138, 192);
            PIN.Name = "PIN";
            PIN.Size = new Size(26, 15);
            PIN.TabIndex = 5;
            PIN.Text = "PIN";
            // 
            // PinTextBox
            // 
            PinTextBox.Location = new Point(103, 210);
            PinTextBox.Name = "PinTextBox";
            PinTextBox.Size = new Size(100, 23);
            PinTextBox.TabIndex = 4;
            PinTextBox.UseSystemPasswordChar = true;
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Location = new Point(103, 137);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.Size = new Size(100, 23);
            PasswordTextBox.TabIndex = 3;
            PasswordTextBox.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(122, 119);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 2;
            label1.Text = "Password";
            // 
            // UsernameTextBox
            // 
            UsernameTextBox.Location = new Point(103, 65);
            UsernameTextBox.Name = "UsernameTextBox";
            UsernameTextBox.Size = new Size(100, 23);
            UsernameTextBox.TabIndex = 1;
            // 
            // Usarename
            // 
            Usarename.AutoSize = true;
            Usarename.Location = new Point(122, 47);
            Usarename.Name = "Usarename";
            Usarename.Size = new Size(60, 15);
            Usarename.TabIndex = 0;
            Usarename.Text = "Username";
            // 
            // CountdownLabel
            // 
            CountdownLabel.AutoSize = true;
            CountdownLabel.Location = new Point(22, 346);
            CountdownLabel.Name = "CountdownLabel";
            CountdownLabel.Size = new Size(38, 15);
            CountdownLabel.TabIndex = 7;
            CountdownLabel.Text = "label2";
            CountdownLabel.Visible = false;
            // 
            // MainMenuPanel
            // 
            MainMenuPanel.Controls.Add(CountdownLabel);
            MainMenuPanel.Controls.Add(button7);
            MainMenuPanel.Controls.Add(button6);
            MainMenuPanel.Controls.Add(button5);
            MainMenuPanel.Controls.Add(button4);
            MainMenuPanel.Controls.Add(button3);
            MainMenuPanel.Controls.Add(button2);
            MainMenuPanel.Controls.Add(button1);
            MainMenuPanel.Dock = DockStyle.Left;
            MainMenuPanel.Location = new Point(318, 0);
            MainMenuPanel.Name = "MainMenuPanel";
            MainMenuPanel.Size = new Size(553, 540);
            MainMenuPanel.TabIndex = 1;
            MainMenuPanel.Visible = false;
            // 
            // button7
            // 
            button7.Location = new Point(104, 291);
            button7.Name = "button7";
            button7.Size = new Size(100, 23);
            button7.TabIndex = 6;
            button7.Tag = "7";
            button7.Text = "Logout";
            button7.UseVisualStyleBackColor = true;
            button7.Click += MenuButton_Click;
            // 
            // button6
            // 
            button6.Location = new Point(104, 250);
            button6.Name = "button6";
            button6.Size = new Size(100, 23);
            button6.TabIndex = 5;
            button6.Tag = "6";
            button6.Text = "Mini Statement";
            button6.UseVisualStyleBackColor = true;
            button6.Click += MenuButton_Click;
            // 
            // button5
            // 
            button5.Location = new Point(104, 207);
            button5.Name = "button5";
            button5.Size = new Size(100, 23);
            button5.TabIndex = 4;
            button5.Tag = "5";
            button5.Text = "Change PIN";
            button5.UseVisualStyleBackColor = true;
            button5.Click += MenuButton_Click;
            // 
            // button4
            // 
            button4.Location = new Point(104, 164);
            button4.Name = "button4";
            button4.Size = new Size(100, 23);
            button4.TabIndex = 3;
            button4.Tag = "4";
            button4.Text = "Transfer";
            button4.UseVisualStyleBackColor = true;
            button4.Click += MenuButton_Click;
            // 
            // button3
            // 
            button3.Location = new Point(104, 117);
            button3.Name = "button3";
            button3.Size = new Size(100, 23);
            button3.TabIndex = 2;
            button3.Tag = "3";
            button3.Text = "Deposit";
            button3.UseVisualStyleBackColor = true;
            button3.Click += MenuButton_Click;
            // 
            // button2
            // 
            button2.Location = new Point(104, 72);
            button2.Name = "button2";
            button2.Size = new Size(100, 23);
            button2.TabIndex = 1;
            button2.Tag = "2";
            button2.Text = "Withdraw";
            button2.UseVisualStyleBackColor = true;
            button2.Click += MenuButton_Click;
            // 
            // button1
            // 
            button1.Location = new Point(104, 26);
            button1.Name = "button1";
            button1.Size = new Size(100, 23);
            button1.TabIndex = 0;
            button1.Tag = "1";
            button1.Text = "Balance";
            button1.UseVisualStyleBackColor = true;
            button1.Click += MenuButton_Click;
            // 
            // LogoutTimer
            // 
            LogoutTimer.Interval = 1000;
            LogoutTimer.Tick += LogoutTimer_Tick;
            // 
            // MainForm
            // 
            ClientSize = new Size(871, 540);
            Controls.Add(MainMenuPanel);
            Controls.Add(LoginPanel);
            Name = "MainForm";
            RightToLeftLayout = true;
            LoginPanel.ResumeLayout(false);
            LoginPanel.PerformLayout();
            MainMenuPanel.ResumeLayout(false);
            MainMenuPanel.PerformLayout();
            ResumeLayout(false);

        }
        private Panel MainMenuPanel;
        private TextBox UsernameTextBox;
        private Label Usarename;
        private Button LoginButton;
        private Label PIN;
        private TextBox PinTextBox;
        private TextBox PasswordTextBox;
        private Label label1;
        private Button button7;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Label CountdownLabel;
        private System.Windows.Forms.Timer LogoutTimer;
        private System.ComponentModel.IContainer components;
    }
}