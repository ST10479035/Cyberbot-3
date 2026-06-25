using System;
using System.Data;
using System.Windows;
using System.Windows.Input;
using MySql.Data.MySqlClient;

namespace CyberBot
{
    public partial class MainWindow : Window
    {
        private ChatbotEngine _bot = null!;
        private QuizEngine _quiz = null!;
        private string? _nlpExtractedTaskTitle;
        private string? _nlpExtractedReminder;
        public MainWindow()
        {
            InitializeComponent();
            InitializeSystemAssets();
        }
        private void InitializeSystemAssets()
        {
            _bot = new ChatbotEngine("Simphiwe");
            _quiz = new QuizEngine();
            // Hook up Activity Log Event Triggers
            ActivityLogger.Instance.OnLogAdded += RefreshLogsUI;
            ActivityLogger.Instance.Log("Application launched and initializing core dependencies.");
            // Verify MySQL Server Availability Status
            if (DatabaseHelper.TestConnection())
            {
                ActivityLogger.Instance.Log("Connection verification to local MySQL instance successful.");
                RefreshTaskGrid();
            }
            else
            {
                ActivityLogger.Instance.Log("CRITICAL: Failed to reach MySQL backend engine target.");
                MessageBox.Show("Warning: Unable to open connection with local MySQL schema database instances.\n\nPlease check server execution state and credentials configured inside 'DatabaseHelper.cs'.", "Database Offline Mode", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            RenderAsciiLogoWelcome();
            RunAudioGreetingCall();
        }
        private void RenderAsciiLogoWelcome()
        {
            var logo = new ascii_logo();
            txtChatDisplay.AppendText(logo.GeneratedAsciiText + "\n");
            txtChatDisplay.AppendText("========================================================\n");
            txtChatDisplay.AppendText($"SYSTEM: Welcome back, {_bot.UserName}! Security protocols active.\n");
            txtChatDisplay.AppendText("Ask me about 'passwords', 'phishing', or tell me to 'remind me to fix my security'!\n");
            txtChatDisplay.AppendText("========================================================\n\n");
        }
        private void RunAudioGreetingCall()
        {
            try
            {
                // Instantiates Voice class to play greeting.wav safely on startup
                new Voice();
                ActivityLogger.Instance.Log("Audio welcome greeting successfully triggered.");
            }
            catch (Exception ex)
            {
                ActivityLogger.Instance.Log($"Audio Device Routing Issue: {ex.Message}");
            }
        }
        // TASK 1 & 3: CHAT LOGIC / INTENT SIMULATION
        private void ExecuteChatCycle()
        {
            string userInput = txtUserInput.Text.Trim();
            if (string.IsNullOrEmpty(userInput)) return;
            txtChatDisplay.AppendText($"{_bot.UserName}: {userInput}\n");
            txtUserInput.Clear();
            string botOutput = _bot.ProcessInput(userInput, out string? task, out string? timeframe);
            txtChatDisplay.AppendText($"CyberBot: {botOutput}\n\n");
            txtChatDisplay.ScrollToEnd();
            if (!string.IsNullOrEmpty(task))
            {
                _nlpExtractedTaskTitle = task;
                _nlpExtractedReminder = timeframe;
                lblExtractedTask.Text = $"Extracted Objective: {task}";
                lblExtractedTimeframe.Text = $"Extracted Reminders: {timeframe}";
                pnlNlpExtracted.Visibility = Visibility.Visible;
            }
            else
            {
                pnlNlpExtracted.Visibility = Visibility.Collapsed;
            }
        }
        private void BtnSendChat_Click(object sender, RoutedEventArgs e) => ExecuteChatCycle();
        private void TxtUserInput_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) ExecuteChatCycle(); }
        private void BtnSaveNlpTask_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_nlpExtractedTaskTitle)) return;
            try
            {
                string query = "INSERT INTO cybersecurity_tasks (title, description, reminder_time, is_completed) VALUES (@title, @desc, @reminder, FALSE);";
                MySqlParameter[] parameters = {
                    new MySqlParameter("@title", _nlpExtractedTaskTitle),
                    new MySqlParameter("@desc", $"Generated dynamically via NLP phrase interaction pattern: \"{_nlpExtractedTaskTitle}\""),
                    new MySqlParameter("@reminder", _nlpExtractedReminder ?? "As soon as possible")
                };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                ActivityLogger.Instance.Log($"MySQL persistence write successful: Intelligently captured NLP task committed.");
                pnlNlpExtracted.Visibility = Visibility.Collapsed;
                RefreshTaskGrid();
                MessageBox.Show("Task structured by NLP parsing engine committed successfully to MySQL instance storage!", "Database Operational Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"DB Operational write exception: {ex.Message}", "Write Action Aborted", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        // DATABASE TASK ASSISTANT OPERATIONS
        private void RefreshTaskGrid()
        {
            string query = "SELECT id, title, description, reminder_time, is_completed FROM cybersecurity_tasks ORDER BY id DESC;";
            DataTable dt = DatabaseHelper.ExecuteRead(query);
            dgTasks.ItemsSource = dt.DefaultView;
        }
        private void BtnAddTask_Click(object sender, RoutedEventArgs e)
        {
            string title = txtTaskTitle.Text.Trim();
            string desc = txtTaskDesc.Text.Trim();
            string reminder = txtTaskReminder.Text.Trim();
            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(desc))
            {
                MessageBox.Show("Validation Error: Title and Description fields are mandatory requirement elements.", "Execution Halted", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                string query = "INSERT INTO cybersecurity_tasks (title, description, reminder_time, is_completed) VALUES (@title, @desc, @reminder, FALSE);";
                MySqlParameter[] parameters = {
                    new MySqlParameter("@title", title),
                    new MySqlParameter("@desc", desc),
                    new MySqlParameter("@reminder", string.IsNullOrEmpty(reminder) ? "None Specified" : reminder)
                };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                ActivityLogger.Instance.Log($"Task manual entry creation committed: '{title}' saved.");
                txtTaskTitle.Clear();
                txtTaskDesc.Clear();
                txtTaskReminder.Clear();
                RefreshTaskGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database operation write fault: {ex.Message}", "CRUD Write Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void BtnCompleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (dgTasks.SelectedItem is DataRowView selectedRow)
            {
                int taskId = Convert.ToInt32(selectedRow["id"]);
                try
                {
                    string query = "UPDATE cybersecurity_tasks SET is_completed = TRUE WHERE id = @id;";
                    MySqlParameter[] parameters = { new MySqlParameter("@id", taskId) };

                    DatabaseHelper.ExecuteNonQuery(query, parameters);
                    ActivityLogger.Instance.Log($"MySQL Record Update: Complete flag toggled true for ID {taskId}.");
                    RefreshTaskGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database execution modifier fault: {ex.Message}", "CRUD Mutation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Selection Error: Please pick an active task record row inside the grid view grid to modify.", "Action Required", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void BtnDeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (dgTasks.SelectedItem is DataRowView selectedRow)
            {
                int taskId = Convert.ToInt32(selectedRow["id"]);
                try
                {
                    string query = "DELETE FROM cybersecurity_tasks WHERE id = @id;";
                    MySqlParameter[] parameters = { new MySqlParameter("@id", taskId) };

                    DatabaseHelper.ExecuteNonQuery(query, parameters);
                    ActivityLogger.Instance.Log($"MySQL Record Destructuring: Dropped task entry record row map sequence target ID: {taskId}.");
                    RefreshTaskGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database data destruction query execution fault: {ex.Message}", "CRUD Destructuring Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Selection Error: Please isolate an target structural row within grid layout to resolve query drop maps.", "Action Required", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        // TASK 2: CYBERSECURITY MINI-GAME MODULES
        private void BtnStartQuiz_Click(object sender, RoutedEventArgs e)
        {
            _quiz.ResetQuiz();
            pnlQuizStart.Visibility = Visibility.Collapsed;
            pnlQuizPlay.Visibility = Visibility.Visible;
            ActivityLogger.Instance.Log("Mini-Game: Cybersecurity Quiz simulator event channel opened.");
            RenderNextQuizQuestion();
        }
        private void RenderNextQuizQuestion()
        {
            if (_quiz.IsFinished)
            {
                string performanceSummary = _quiz.GetPerformanceSummary();
                MessageBox.Show(performanceSummary, "Quiz Complete!", MessageBoxButton.OK, MessageBoxImage.Information);
                ActivityLogger.Instance.Log($"Mini-Game Complete. User evaluated assessment conclusion: \"{performanceSummary}\"");
                pnlQuizPlay.Visibility = Visibility.Collapsed;
                pnlQuizStart.Visibility = Visibility.Visible;
                lblQuizScoreboard.Text = $"Previous Performance Score: {_quiz.Score} Match Runs";
                return;
            }
            var q = _quiz.GetCurrentQuestion();
            if (q == null) return;
            txtQuizQuestion.Text = q.QuestionText;
            lblQuizScoreboard.Text = $"Running Game Score: {_quiz.Score} Correct Answers";
            if (q.IsTrueFalse)
            {
                pnlQuizOptionsMC.Visibility = Visibility.Collapsed;
                pnlQuizOptionsTF.Visibility = Visibility.Visible;
                rbTrue.IsChecked = false; rbFalse.IsChecked = false;
            }
            else if (q.Options != null && q.Options.Count >= 4)
            {
                pnlQuizOptionsTF.Visibility = Visibility.Collapsed;
                pnlQuizOptionsMC.Visibility = Visibility.Visible;
                rbOptA.Content = q.Options[0]; rbOptA.IsChecked = false;
                rbOptB.Content = q.Options[1]; rbOptB.IsChecked = false;
                rbOptC.Content = q.Options[2]; rbOptC.IsChecked = false;
                rbOptD.Content = q.Options[3]; rbOptD.IsChecked = false;
            }
        }
        private void BtnSubmitAnswer_Click(object sender, RoutedEventArgs e)
        {
            var q = _quiz.GetCurrentQuestion();
            if (q == null) return;
            string selectedAnswer = "";
            if (q.IsTrueFalse)
            {
                if (rbTrue.IsChecked == true) selectedAnswer = "True";
                else if (rbFalse.IsChecked == true) selectedAnswer = "False";
            }
            else
            {
                if (rbOptA.IsChecked == true) selectedAnswer = rbOptA.Content?.ToString() ?? "";
                else if (rbOptB.IsChecked == true) selectedAnswer = rbOptB.Content?.ToString() ?? "";
                else if (rbOptC.IsChecked == true) selectedAnswer = rbOptC.Content?.ToString() ?? "";
                else if (rbOptD.IsChecked == true) selectedAnswer = rbOptD.Content?.ToString() ?? "";
            }
            if (string.IsNullOrEmpty(selectedAnswer))
            {
                MessageBox.Show("Selection Constraint Error: Please select an answer before submitting.", "Input Omission", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _quiz.CheckAnswer(selectedAnswer, out string feedbackOutput);
            MessageBox.Show(feedbackOutput, "Evaluation Feedback Response Window", MessageBoxButton.OK, MessageBoxImage.Information);
            RenderNextQuizQuestion();
        }
        // TASK 4: TIMELINE ACTIVITY LOGGER UI HANDLERS
        private void RefreshLogsUI()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                bool showAll = chkShowAllLogs.IsChecked == true;
                var currentLogDataset = showAll ? ActivityLogger.Instance.GetAllLogs() : ActivityLogger.Instance.GetRecentLogs(7);

                lstLogsDisplay.ItemsSource = null;
                lstLogsDisplay.ItemsSource = currentLogDataset;
            });
        }
        private void ChkShowAllLogs_Click(object sender, RoutedEventArgs e)
        {
            string visibilityStateString = (chkShowAllLogs.IsChecked == true) ? "Full Chronological History View" : "Trimming view to last 7 actions";
            ActivityLogger.Instance.Log($"Timeline display layout toggled: {visibilityStateString}");
            RefreshLogsUI();
        }
    }
}