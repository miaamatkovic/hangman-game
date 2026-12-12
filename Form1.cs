
namespace HangmanGame1
{
    public partial class Form1 : Form
    {
        private readonly HangmanGame game = new();
        private readonly Highscore1.Highscore highscore = new();
        private readonly Label wordLabel = new();

        private readonly FlowLayoutPanel usedLettersPanel = new();

        private readonly Label statusLabel = new();

        private readonly Label totalScoreLabel = new();

        private readonly Button nextRoundButton = new();
        private readonly Button endSessionButton = new();
        private readonly Button leaderboardButton = new();

        private readonly GameSession session = new();

        public Form1()
        {
            InitializeComponent();

            Text = "Hangman Game";

            wordLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            wordLabel.TextAlign = ContentAlignment.MiddleCenter;
            wordLabel.Location = new Point(10, 80);
            wordLabel.Size = new Size(groupBoxLabels.Width - 20, 180);

            groupBoxLabels.Controls.Add(wordLabel);

            panel_za_crtez.Paint += DrawHangman;
            ApplyModernTheme();
            FormClosing += Form1_FormClosing;

        }

        private void Form1_FormClosing(
            object? sender,
            FormClosingEventArgs e)
        {
            if (!session.IsActive || session.CompletedRounds == 0)
                return;

            DialogResult answer = MessageBox.Show(
                "Do you want to save your session before exiting?",
                "Exit game",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
            else if (answer == DialogResult.Yes)
            {
                e.Cancel = !EndSession(false);
            }
        }

        private void ApplyModernTheme()
        {
            Color background = Color.FromArgb(15, 23, 42);
            Color card = Color.FromArgb(30, 41, 59);
            Color accent = Color.FromArgb(45, 212, 191);
            Color text = Color.FromArgb(248, 250, 252);
            Color muted = Color.FromArgb(148, 163, 184);

            Text = "Hangman";
            ClientSize = new Size(960, 670);
            BackColor = background;
            ForeColor = text;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label MakeLabel(string value, int size, Color color)
            {
                return new Label
                {
                    Text = value,
                    Font = new Font("Segoe UI", size),
                    ForeColor = color,
                    AutoSize = false
                };
            }

            Panel MakeCard(int x, int y, int width, int height)
            {
                Panel panel = new()
                {
                    BackColor = card,
                    Location = new Point(x, y),
                    Size = new Size(width, height)
                };

                RoundCorners(panel, 18);
                Controls.Add(panel);

                return panel;
            }

            // Header
            Label title = MakeLabel("HANGMAN", 24, text);
            title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            title.SetBounds(20, 15, 300, 45);
            Controls.Add(title);

            // Game status
            statusLabel.AutoSize = false;
            statusLabel.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            statusLabel.ForeColor = muted;
            statusLabel.BackColor = card;

            statusLabel.TextAlign =
                ContentAlignment.MiddleCenter;

            statusLabel.SetBounds(405, 20, 535, 40);
            statusLabel.Text = "Guess a letter to begin.";

            RoundCorners(statusLabel, 12);

            Controls.Add(statusLabel);

            // Illustration card
            panel_za_crtez.Parent = this;
            panel_za_crtez.Dock = DockStyle.None;
            panel_za_crtez.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            panel_za_crtez.SetBounds(20, 80, 370, 520);
            panel_za_crtez.BackColor = card;
            panel_za_crtez.BorderStyle = BorderStyle.None;
            RoundCorners(panel_za_crtez, 20);

            // Category card
            Panel categoryCard = MakeCard(405, 80, 310, 85);

            Label categoryTitle = MakeLabel("Category", 11, muted);
            categoryTitle.SetBounds(15, 10, 280, 25);
            categoryCard.Controls.Add(categoryTitle);

            categoryLabel.Parent = categoryCard;
            categoryLabel.AutoSize = false;
            categoryLabel.ForeColor = text;
            categoryLabel.Font = new Font(
                "Segoe UI", 13, FontStyle.Bold);
            categoryLabel.SetBounds(15, 35, 280, 40);
            categoryLabel.TextAlign = ContentAlignment.MiddleLeft;

            // Score card
            Panel scoreCard = MakeCard(725, 80, 215, 85);

            Label scoreTitle = MakeLabel("Round score", 10, muted);
            scoreTitle.SetBounds(12, 10, 95, 25);
            scoreCard.Controls.Add(scoreTitle);

            scoreLabel.Parent = scoreCard;
            scoreLabel.AutoSize = false;
            scoreLabel.ForeColor = text;
            scoreLabel.Font = new Font(
                "Segoe UI", 18, FontStyle.Bold);
            scoreLabel.SetBounds(12, 35, 95, 40);
            scoreLabel.TextAlign = ContentAlignment.MiddleLeft;

            // Total score
            Label totalTitle = MakeLabel("Total score", 10, muted);
            totalTitle.SetBounds(115, 10, 95, 25);
            scoreCard.Controls.Add(totalTitle);

            totalScoreLabel.AutoSize = false;
            totalScoreLabel.ForeColor = accent;
            totalScoreLabel.Font = new Font(
                "Segoe UI", 18, FontStyle.Bold);
            totalScoreLabel.SetBounds(115, 35, 95, 40);
            totalScoreLabel.TextAlign = ContentAlignment.MiddleLeft;

            scoreCard.Controls.Add(totalScoreLabel);

            // Word card
            Panel wordCard = MakeCard(405, 180, 535, 150);

            Label wordTitle = MakeLabel(
                "Guess the word", 12, muted);

            wordTitle.SetBounds(15, 10, 505, 30);
            wordTitle.TextAlign = ContentAlignment.MiddleCenter;

            wordCard.Controls.Add(wordTitle);

            wordLabel.Parent = wordCard;
            wordLabel.AutoSize = false;
            wordLabel.ForeColor = text;
            wordLabel.Font = new Font(
                "Consolas", 24, FontStyle.Bold);

            wordLabel.TextAlign = ContentAlignment.MiddleCenter;
            wordLabel.SetBounds(12, 40, 511, 75);

            BrSlovaLabel.Parent = wordCard;
            BrSlovaLabel.AutoSize = false;
            BrSlovaLabel.ForeColor = muted;
            BrSlovaLabel.Font = new Font("Segoe UI", 11);

            BrSlovaLabel.SetBounds(15, 115, 505, 25);
            BrSlovaLabel.TextAlign = ContentAlignment.MiddleCenter;

            // Used letters title
            slovaLabel.Parent = this;
            slovaLabel.AutoSize = false;
            slovaLabel.Text = "Used letters";
            slovaLabel.ForeColor = muted;
            slovaLabel.Font = new Font("Segoe UI", 12);
            slovaLabel.SetBounds(405, 345, 535, 25);

            // Used letters container
            usedLettersPanel.BackColor = background;
            usedLettersPanel.SetBounds(405, 373, 535, 68);
            usedLettersPanel.FlowDirection = FlowDirection.LeftToRight;
            usedLettersPanel.WrapContents = true;
            usedLettersPanel.AutoScroll = true;
            usedLettersPanel.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            Controls.Add(usedLettersPanel);

            // Input row helper
            void MakeGuessRow(
                TextBox input,
                Button button,
                string caption,
                string placeholder,
                string buttonText,
                int y,
                bool primary)
            {
                Label inputTitle = MakeLabel(caption, 10, muted);
                inputTitle.SetBounds(405, y - 24, 335, 22);
                Controls.Add(inputTitle);

                Panel inputCard = MakeCard(405, y, 335, 52);

                input.Parent = inputCard;
                input.Dock = DockStyle.None;
                input.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                input.BackColor = card;
                input.ForeColor = text;
                input.BorderStyle = BorderStyle.None;
                input.Font = new Font("Segoe UI", 13);
                input.PlaceholderText = placeholder;

                int inputHeight = input.PreferredHeight;

                input.SetBounds(
                    15,
                    (52 - inputHeight) / 2,
                    305,
                    inputHeight
                );

                inputCard.Click += (_, _) => input.Focus();

                button.Parent = this;
                button.AutoSize = false;
                button.Dock = DockStyle.None;
                button.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.UseVisualStyleBackColor = false;
                button.Cursor = Cursors.Hand;
                button.ForeColor = text;

                button.Font = new Font(
                    "Segoe UI", 12, FontStyle.Bold);

                button.Text = buttonText;
                button.TextAlign = ContentAlignment.MiddleCenter;
                button.SetBounds(750, y, 190, 52);

                button.BackColor = primary
                    ? Color.FromArgb(15, 118, 110)
                    : Color.FromArgb(51, 65, 85);

                button.FlatAppearance.MouseOverBackColor = primary
                    ? Color.FromArgb(20, 148, 136)
                    : Color.FromArgb(71, 85, 105);

                button.FlatAppearance.MouseDownBackColor = primary
                    ? Color.FromArgb(17, 94, 89)
                    : Color.FromArgb(30, 41, 59);

                RoundCorners(button, 18);
            }

            MakeGuessRow(
                textBoxSlova,
                unesi_slovo_button,
                "Enter a letter",
                "Type a letter...",
                "Guess letter",
                465,
                true
            );

            MakeGuessRow(
                textBoxRijec,
                unesi_rijec_button,
                "Enter a word",
                "Type your guess...",
                "Guess word",
                548,
                false
            );

            // Session buttons
            void MakeSessionButton(
                Button button,
                string buttonText,
                int x,
                int width,
                Color buttonColor)
            {
                button.Text = buttonText;
                button.SetBounds(x, 615, width, 40);

                button.BackColor = buttonColor;
                button.ForeColor = text;

                button.Font = new Font(
                    "Segoe UI", 11, FontStyle.Bold);

                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;

                button.FlatAppearance.MouseOverBackColor =
                    Color.FromArgb(71, 85, 105);

                button.UseVisualStyleBackColor = false;
                button.Cursor = Cursors.Hand;

                RoundCorners(button, 12);

                Controls.Add(button);
            }

            MakeSessionButton(
                nextRoundButton,
                "Next round",
                405,
                170,
                Color.FromArgb(15, 118, 110)
            );

            MakeSessionButton(
                endSessionButton,
                "End session",
                585,
                170,
                Color.FromArgb(127, 29, 29)
            );

            MakeSessionButton(
                leaderboardButton,
                "Leaderboard",
                765,
                175,
                card
            );

            nextRoundButton.Enabled = false;
            endSessionButton.Enabled = false;

            nextRoundButton.Click += (_, _) => StartRound();
            endSessionButton.Click += (_, _) => EndSession();
            leaderboardButton.Click += (_, _) => DisplayHighscores();

            // Hide old containers
            groupBoxCrtez.Visible = false;
            groupBoxLabels.Visible = false;
            groupBoxButtons.Visible = false;

            panel_za_crtez.Visible = true;
        }

        private void RoundCorners(Control control, int diameter)
        {
            using var path =
                new System.Drawing.Drawing2D.GraphicsPath();

            int w = control.Width;
            int h = control.Height;
            int d = diameter;

            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(w - d, 0, d, d, 270, 90);
            path.AddArc(w - d, h - d, d, d, 0, 90);
            path.AddArc(0, h - d, d, d, 90, 90);
            path.CloseFigure();

            control.Region = new Region(path);
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            StartRound();
        }

        private void StartRound()
        {
            try
            {
                string filePath = Path.Combine(
                    Application.StartupPath, "Words.txt");

                string[] words = File.ReadAllLines(filePath)
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                    .ToArray();

                if (words.Length == 0)
                    throw new InvalidDataException(
                        "The word file is empty.");

                string entry = words[Random.Shared.Next(words.Length)];

                string[] parts = entry.Split(':', 2);

                string category = parts.Length == 2
                    ? parts[0].Trim()
                    : "N/A";

                string word = parts[^1].Trim();

                if (!word.Any(char.IsLetter))
                    throw new InvalidDataException(
                        "Invalid word.");

                game.StartGame(word);

                session.StartRound();

                SetGuessControls(true);

                nextRoundButton.Text = "Next round";
                nextRoundButton.Enabled = false;
                endSessionButton.Enabled = true;

                categoryLabel.Text = category;

                textBoxSlova.Clear();
                textBoxRijec.Clear();

                UpdateGameUI();
                ShowStatus("Guess a letter to begin.");
                textBoxSlova.Focus();
            }
            catch (Exception ex)
            {
                ShowStatus("Unable to load words.", "error");

                MessageBox.Show(
                    "An error occurred while loading words: " + ex.Message,
                    "Loading error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                SetGuessControls(false);

                nextRoundButton.Enabled = true;
                endSessionButton.Enabled = session.IsActive;
            }
        }

        private void unesi_slovo_button_Click(object sender, EventArgs e)
        {
            string input = textBoxSlova.Text.Trim();

            if (input.Length != 1)
            {
                ShowStatus("Please enter a single letter.", "warning");
                return;
            }

            GuessResult result = game.GuessLetter(input[0]);

            textBoxSlova.Clear();

            HandleGuessResult(result);

            if (!session.IsRoundFinished)
            {
                textBoxSlova.Focus();
            }
        }

        private void unesi_rijec_button_Click(object sender, EventArgs e)
        {
            GuessResult result = game.GuessWord(textBoxRijec.Text);

            textBoxRijec.Clear();
            if (!session.IsRoundFinished)
            {
                textBoxRijec.Focus();
            }

            HandleGuessResult(result);
        }

        private void HandleGuessResult(GuessResult result)
        {
            UpdateGameUI();

            switch (result)
            {
                case GuessResult.Correct:
                    ShowStatus("Correct guess!", "success");
                    break;

                case GuessResult.Incorrect:
                    ShowStatus(
                        "Incorrect guess. Try again!", "error");
                    break;

                case GuessResult.AlreadyGuessed:
                    ShowStatus(
                        "You have already guessed this letter.",
                        "warning");
                    break;

                case GuessResult.Invalid:
                    ShowStatus("Invalid input.", "warning");
                    break;

                case GuessResult.Won:
                    FinishRound(true);
                    break;

                case GuessResult.Lost:
                    FinishRound(false);
                    break;
            }
        }

        private void ShowStatus(string message, string type = "info")
        {
            statusLabel.Text = message;

            switch (type)
            {
                case "success":
                    statusLabel.BackColor =
                        Color.FromArgb(19, 78, 74);

                    statusLabel.ForeColor =
                        Color.FromArgb(94, 234, 212);
                    break;

                case "error":
                    statusLabel.BackColor =
                        Color.FromArgb(73, 37, 49);

                    statusLabel.ForeColor =
                        Color.FromArgb(253, 164, 175);
                    break;

                case "warning":
                    statusLabel.BackColor =
                        Color.FromArgb(66, 53, 30);

                    statusLabel.ForeColor =
                        Color.FromArgb(252, 211, 77);
                    break;

                default:
                    statusLabel.BackColor =
                        Color.FromArgb(30, 41, 59);

                    statusLabel.ForeColor =
                        Color.FromArgb(148, 163, 184);
                    break;
            }
        }

        private void UpdateGameUI()
        {
            wordLabel.Text = string.Join(" ",
                game.Word.Select(c =>
                    session.IsRoundFinished ||
                    !char.IsLetter(c) ||
                    game.IsLetterGuessed(c)
                        ? char.ToUpperInvariant(c).ToString()
                        : "_"));

            // Automatically fit the word inside the card
            int fontSize = 26;
            int availableWidth = wordLabel.ClientSize.Width - 16;

            while (fontSize > 8)
            {
                using Font testFont = new(
                    "Consolas",
                    fontSize,
                    FontStyle.Bold
                );

                int textWidth = TextRenderer.MeasureText(
                    wordLabel.Text,
                    testFont
                ).Width;

                if (textWidth <= availableWidth)
                    break;

                fontSize--;
            }

            Font oldFont = wordLabel.Font;

            wordLabel.Font = new Font(
                "Consolas", fontSize, FontStyle.Bold);

            oldFont.Dispose();

            scoreLabel.Text = game.Score.ToString();

            int totalScore = session.GetCurrentTotal(game.Score);

            totalScoreLabel.Text = totalScore.ToString();

            BrSlovaLabel.Text =
                $"{game.Word.Count(char.IsLetter)} letters";

            UpdateUsedLetters();

            panel_za_crtez.Invalidate();
        }
        private void UpdateUsedLetters()
        {
            usedLettersPanel.SuspendLayout();

            // Remove previous letter tiles
            while (usedLettersPanel.Controls.Count > 0)
            {
                usedLettersPanel.Controls[0].Dispose();
            }

            foreach (char letter in game.GuessedLetters.OrderBy(c => c))
            {
                bool isCorrect = game.Word.Any(c =>
                    char.ToUpperInvariant(c) ==
                    char.ToUpperInvariant(letter));

                Label tile = new()
                {
                    Text = char.ToUpperInvariant(letter).ToString(),
                    AutoSize = false,
                    Size = new Size(30, 30),
                    Margin = new Padding(0, 0, 5, 4),

                    TextAlign = ContentAlignment.MiddleCenter,

                    BackColor = isCorrect
                        ? Color.FromArgb(19, 78, 74)
                        : Color.FromArgb(73, 37, 49),

                    ForeColor = isCorrect
                        ? Color.FromArgb(94, 234, 212)
                        : Color.FromArgb(253, 164, 175)
                };

                RoundCorners(tile, 10);

                usedLettersPanel.Controls.Add(tile);
            }

            usedLettersPanel.ResumeLayout();
        }

        private void FinishRound(bool won)
        {
            if (session.IsRoundFinished)
                return;

            session.CompleteRound(game.Score);

            SetGuessControls(false);

            nextRoundButton.Enabled = true;
            endSessionButton.Enabled = true;

            UpdateGameUI();

            if (won)
            {
                ShowStatus(
                    "You won! Ready for the next round?",
                    "success");
            }
            else
            {
                ShowStatus(
                    "Round lost. Try again in the next round!",
                    "error");
            }
        }

        private string? AskPlayerName()
        {
            Color card = Color.FromArgb(30, 41, 59);
            Color text = Color.FromArgb(248, 250, 252);
            Color muted = Color.FromArgb(148, 163, 184);
            Color accent = Color.FromArgb(45, 212, 191);

            using Form dialog = CreateGameDialog(
                "Save your score", 420, 340);

            // Title
            Label title = MakeDialogLabel(
                "Session complete", 21, text, true);

            title.SetBounds(20, 15, 380, 45);
            title.TextAlign = ContentAlignment.MiddleCenter;

            dialog.Controls.Add(title);

            // Final score card
            Panel scoreCard = new()
            {
                BackColor = card
            };

            scoreCard.SetBounds(20, 70, 380, 100);

            RoundCorners(scoreCard, 18);

            Label scoreTitle = MakeDialogLabel(
                "Final score", 11, muted);

            scoreTitle.SetBounds(10, 8, 360, 24);

            scoreTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            Label score = MakeDialogLabel(
                session.TotalScore.ToString(), 26, accent, true);

            score.SetBounds(10, 30, 360, 46);
            score.TextAlign = ContentAlignment.MiddleCenter;

            Label rounds = MakeDialogLabel(
                $"{session.CompletedRounds} " +
                (session.CompletedRounds == 1
                    ? "round completed"
                    : "rounds completed"),
                10,
                muted);

            rounds.SetBounds(10, 73, 360, 20);

            rounds.TextAlign =
                ContentAlignment.MiddleCenter;

            scoreCard.Controls.Add(scoreTitle);
            scoreCard.Controls.Add(score);
            scoreCard.Controls.Add(rounds);

            dialog.Controls.Add(scoreCard);

            // Player name label
            Label nameTitle = MakeDialogLabel(
                "Player name", 11, muted);

            nameTitle.SetBounds(20, 180, 380, 25);

            dialog.Controls.Add(nameTitle);

            // Input container
            Panel inputCard = new()
            {
                BackColor = card
            };

            inputCard.SetBounds(20, 207, 380, 42);

            RoundCorners(inputCard, 12);

            TextBox nameBox = new()
            {
                Text = "Player",
                BackColor = card,
                ForeColor = text,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 13),
                MaxLength = 30
            };

            nameBox.SetBounds(
                12,
                (42 - nameBox.PreferredHeight) / 2,
                356,
                nameBox.PreferredHeight);

            inputCard.Controls.Add(nameBox);
            dialog.Controls.Add(inputCard);

            inputCard.Click += (_, _) => nameBox.Focus();

            // Validation message
            Label validationLabel = MakeDialogLabel(
                "", 10, Color.FromArgb(253, 164, 175));

            validationLabel.SetBounds(20, 252, 380, 23);

            dialog.Controls.Add(validationLabel);

            // Save button
            Button saveButton = MakeDialogButton(
                "Save score",
                Color.FromArgb(15, 118, 110));

            saveButton.SetBounds(20, 280, 185, 42);

            RoundCorners(saveButton, 12);

            saveButton.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(nameBox.Text))
                {
                    validationLabel.Text =
                        "Please enter your name.";

                    nameBox.Focus();
                    return;
                }

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };

            // Cancel button
            Button cancelButton = MakeDialogButton(
                "Cancel",
                Color.FromArgb(51, 65, 85));

            cancelButton.SetBounds(215, 280, 185, 42);

            RoundCorners(cancelButton, 12);

            cancelButton.DialogResult = DialogResult.Cancel;

            dialog.Controls.Add(saveButton);
            dialog.Controls.Add(cancelButton);

            // Keyboard support
            dialog.AcceptButton = saveButton;
            dialog.CancelButton = cancelButton;

            dialog.Shown += (_, _) =>
            {
                nameBox.Focus();
                nameBox.SelectAll();
            };

            nameBox.TextChanged += (_, _) =>
            {
                validationLabel.Text = "";
            };

            return dialog.ShowDialog(this) == DialogResult.OK
                ? nameBox.Text.Trim()
                : null;
        }

        private bool EndSession(bool confirmUnfinished = true)
        {
            if (!session.IsActive)
                return true;

            if (!session.IsRoundFinished && confirmUnfinished)
            {
                DialogResult answer = MessageBox.Show(
                    "The current unfinished round will not count. " +
                    "Do you want to end your session?",
                    "End session",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                    return false;
            }

            if (session.CompletedRounds > 0)
            {
                string? playerName = AskPlayerName();

                if (string.IsNullOrWhiteSpace(playerName))
                    return false;

                try
                {
                    highscore.AddHighscore(
                        playerName, session.TotalScore);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to save your score: " + ex.Message,
                        "Save error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return false;
                }
            }

            if (!session.IsRoundFinished)
                scoreLabel.Text = "-";

            session.EndSession();

            SetGuessControls(false);

            nextRoundButton.Text = "New game";
            nextRoundButton.Enabled = true;
            endSessionButton.Enabled = false;

            totalScoreLabel.Text = session.TotalScore.ToString();

            if (session.CompletedRounds > 0)
            {
                ShowStatus(
                    $"Session saved! Final score: {session.TotalScore}",
                    "success");
            }
            else
            {
                ShowStatus("Session ended. No completed rounds.");
            }

            return true;
        }

        private Form CreateGameDialog(
            string title, int width, int height)
        {
            return new Form
            {
                Text = title,
                ClientSize = new Size(width, height),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.FromArgb(248, 250, 252),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false
            };
        }

        private Label MakeDialogLabel(
            string text,
            int fontSize,
            Color color,
            bool bold = false)
        {
            return new Label
            {
                Text = text,
                AutoSize = false,
                AutoEllipsis = true,
                UseMnemonic = false,
                ForeColor = color,
                Font = new Font(
                    "Segoe UI",
                    fontSize,
                    bold ? FontStyle.Bold : FontStyle.Regular)
            };
        }

        private Button MakeDialogButton(
            string text, Color color)
        {
            Button button = new()
            {
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(71, 85, 105);

            return button;
        }

        private void DisplayHighscores()
        {
            Color card = Color.FromArgb(30, 41, 59);
            Color text = Color.FromArgb(248, 250, 252);
            Color muted = Color.FromArgb(148, 163, 184);
            Color accent = Color.FromArgb(45, 212, 191);

            try
            {
                var entries = highscore.GetHighscores()
                    .OrderByDescending(entry => entry.Score)
                    .Take(10)
                    .ToArray();

                using Form dialog = CreateGameDialog(
                    "Leaderboard", 520, 620);

                // Title
                Label title = MakeDialogLabel(
                    "LEADERBOARD", 24, text, true);

                title.SetBounds(20, 15, 480, 45);
                dialog.Controls.Add(title);

                Label subtitle = MakeDialogLabel(
                    "Top 10 session scores", 11, muted);

                subtitle.SetBounds(20, 60, 480, 25);
                dialog.Controls.Add(subtitle);

                // Column headings
                Label rankTitle = MakeDialogLabel(
                    "RANK", 10, muted, true);

                rankTitle.SetBounds(32, 90, 60, 22);

                Label playerTitle = MakeDialogLabel(
                    "PLAYER", 10, muted, true);

                playerTitle.SetBounds(95, 90, 265, 22);

                Label scoreTitle = MakeDialogLabel(
                    "SCORE", 10, muted, true);

                scoreTitle.SetBounds(370, 90, 115, 22);
                scoreTitle.TextAlign =
                    ContentAlignment.MiddleRight;

                dialog.Controls.Add(rankTitle);
                dialog.Controls.Add(playerTitle);
                dialog.Controls.Add(scoreTitle);

                // Leaderboard rows
                for (int i = 0; i < entries.Length; i++)
                {
                    var entry = entries[i];

                    Panel row = new()
                    {
                        BackColor = card
                    };

                    row.SetBounds(20, 115 + i * 44, 480, 38);

                    RoundCorners(row, 10);

                    Color rankColor = i switch
                    {
                        0 => Color.FromArgb(251, 191, 36),
                        1 => Color.FromArgb(203, 213, 225),
                        2 => Color.FromArgb(217, 119, 6),
                        _ => muted
                    };

                    // Rank
                    Label rank = MakeDialogLabel(
                        $"{i + 1:00}", 13, rankColor, true);

                    rank.SetBounds(12, 0, 60, 38);
                    rank.TextAlign = ContentAlignment.MiddleLeft;

                    // Player name
                    Label player = MakeDialogLabel(
                        entry.PlayerName, 12, text, true);

                    player.SetBounds(75, 0, 265, 38);
                    player.TextAlign =
                        ContentAlignment.MiddleLeft;

                    // Score
                    Label score = MakeDialogLabel(
                        entry.Score.ToString(), 14, accent, true);

                    score.SetBounds(350, 0, 115, 38);
                    score.TextAlign =
                        ContentAlignment.MiddleRight;

                    row.Controls.Add(rank);
                    row.Controls.Add(player);
                    row.Controls.Add(score);

                    dialog.Controls.Add(row);
                }

                // Empty leaderboard
                if (entries.Length == 0)
                {
                    Label emptyLabel = MakeDialogLabel(
                        "No scores recorded yet.", 13, muted);

                    emptyLabel.SetBounds(20, 230, 480, 50);

                    emptyLabel.TextAlign =
                        ContentAlignment.MiddleCenter;

                    dialog.Controls.Add(emptyLabel);
                }

                // Back button
                Button closeButton = MakeDialogButton(
                    "Back to game",
                    Color.FromArgb(15, 118, 110));

                closeButton.SetBounds(20, 560, 480, 42);

                RoundCorners(closeButton, 12);

                closeButton.Click += (_, _) => dialog.Close();

                closeButton.DialogResult = DialogResult.OK;

                dialog.AcceptButton = closeButton;

                dialog.Controls.Add(closeButton);

                dialog.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load the leaderboard: " + ex.Message,
                    "Leaderboard error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        
        private void DrawHangman(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using Pen post = new(
                Color.FromArgb(100, 116, 139), 6);

            using Pen body = new(
                Color.FromArgb(45, 212, 191), 5);

            // Gallows
            g.DrawLine(post, 50, 390, 200, 390);
            g.DrawLine(post, 100, 390, 100, 55);
            g.DrawLine(post, 100, 55, 250, 55);
            g.DrawLine(post, 250, 55, 250, 105);

            int mistakes = game.WrongGuesses;

            // Head
            if (mistakes >= 1)
                g.DrawEllipse(body, 215, 105, 70, 70);

            // Body
            if (mistakes >= 2)
                g.DrawLine(body, 250, 175, 250, 275);

            // Arms
            if (mistakes >= 3)
                g.DrawLine(body, 250, 205, 195, 240);

            if (mistakes >= 4)
                g.DrawLine(body, 250, 205, 305, 240);

            // Legs
            if (mistakes >= 5)
                g.DrawLine(body, 250, 275, 205, 335);

            if (mistakes >= 6)
                g.DrawLine(body, 250, 275, 295, 335);

            // Attempts indicator
            using Font font = new("Segoe UI", 12);

            using SolidBrush textBrush = new(
                Color.FromArgb(203, 213, 225));

            using StringFormat format = new()
            {
                Alignment = StringAlignment.Center
            };

            g.DrawString(
                "Remaining attempts",
                font,
                textBrush,
                new RectangleF(0, 435, 370, 30),
                format);

            for (int i = 0; i < 6; i++)
            {
                Color color = i < game.RemainingAttempts
                    ? Color.FromArgb(45, 212, 191)
                    : Color.FromArgb(71, 85, 105);

                using SolidBrush dot = new(color);

                g.FillEllipse(dot, 113 + i * 26, 475, 14, 14);
            }
        }

        private void SetGuessControls(bool enabled)
        {
            textBoxSlova.Enabled = enabled;
            textBoxRijec.Enabled = enabled;

            unesi_slovo_button.Enabled = enabled;
            unesi_rijec_button.Enabled = enabled;
        }

        protected override bool ProcessCmdKey(
            ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                if (textBoxSlova.Focused &&
                    unesi_slovo_button.Enabled)
                {
                    unesi_slovo_button.PerformClick();
                    return true;
                }

                if (textBoxRijec.Focused &&
                    unesi_rijec_button.Enabled)
                {
                    unesi_rijec_button.PerformClick();
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

    }
}
