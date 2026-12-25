using System.Globalization;

namespace _6Lab
{
    public partial class Form1 : Form
    {
        private const int RoundTimeSeconds = 30;

        private readonly GuessingTimer _roundClock = new(RoundTimeSeconds);

        private double _correctAnswer;
        private int _attemptsLeft;
        private int _totalAttempts;
        private int _attemptsUsed;
        private bool _roundActive;

        public Form1()
        {
            InitializeComponent();
            elementHostBackground.Child = new _6Lab.Controls.BackgroundVideo();
            guessGame.BringToFront();
            info.BringToFront();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ShowMenu();
            ResetToSetup();
        }

        private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
        {
            StopRound();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowGuessingGame();
        }

        private void ShowGuessingGame()
        {
            flowLayoutPanel1.Visible = false;
            guessGame.Visible = true;
            guessGame.BringToFront();
            ResetToSetup();
            txtA.Focus();
        }

        private void ShowInfo()
        {
            flowLayoutPanel1.Visible = false;
            info.Visible = true;
            info.BringToFront();
            ResetToSetup();
            infoLabel.Focus();
        }

        private void ShowMenu()
        {
            StopRound();
            guessGame.Visible = false;
            info.Visible = false;
            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.BringToFront();
        }

        private void exitInfo_Click(object? sender, EventArgs e)
        {
            ShowMenu();
            button4.Focus();
        }

        private void btnMenu_Click(object? sender, EventArgs e)
        {
            ShowMenu();
            button1.Focus();
        }

        private void StopRound()
        {
            _roundActive = false;
            _roundClock.Stop();
            gameTimer.Stop();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            ShowInfo();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы точно хотите выйти?", "Подтверждение выхода.", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void elementHostBackground_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        //--------------------------------------------
        private void ResetToSetup()
        {
            _roundClock.Reset();
            gameTimer.Stop();
            _roundActive = false;
            _correctAnswer = 0;
            _attemptsLeft = 0;
            _totalAttempts = 0;
            _attemptsUsed = 0;

            txtA.Enabled = true;
            txtB.Enabled = true;
            numAttempts.Enabled = true;
            txtA.Text = string.Empty;
            txtB.Text = string.Empty;
            numAttempts.Value = 3;

            txtAnswer.Enabled = false;
            txtAnswer.Text = string.Empty;

            btnStart.Enabled = true;
            btnCheck.Enabled = false;
            btnNew.Enabled = true;

            progressTime.Value = progressTime.Maximum;
            lblTimer.Text = $"Осталось времени: {RoundTimeSeconds:0.0} с";
            lblAttempts.Text = "Осталось попыток: —";
            lblControl.Text = "Контроль вычислений: —";

            ShowMessage(
                "Введите параметры и нажмите «Начать игру»",
                "Задайте угол a, число b и количество попыток. На решение даётся 30 секунд; ответ округляется до двух знаков после запятой.");
        }

        private void btnStart_Click(object? sender, EventArgs e)
        {
            StartRound();
        }

        private void btnNew_Click(object? sender, EventArgs e)
        {
            ResetToSetup();
            txtA.Focus();
        }

        private void StartRound()
        {
            if (_roundActive || !TryValidateAndCalculate(out double answer))
            {
                return;
            }

            _correctAnswer = answer;
            _totalAttempts = (int)numAttempts.Value;
            _attemptsLeft = _totalAttempts;
            _attemptsUsed = 0;
            _roundActive = true;

            txtA.Enabled = false;
            txtB.Enabled = false;
            numAttempts.Enabled = false;

            txtAnswer.Enabled = true;
            txtAnswer.Text = string.Empty;

            btnStart.Enabled = false;
            btnCheck.Enabled = true;
            btnNew.Enabled = true;

            lblAttempts.Text = $"Осталось попыток: {_attemptsLeft} из {_totalAttempts}";
            lblControl.Text = "Контроль вычислений: пройден";
            progressTime.Value = progressTime.Maximum;

            _roundClock.Reset();
            _roundClock.Start();
            gameTimer.Start();
            UpdateTimerDisplay();

            ShowMessage(
                "Игра началась! Угадайте результат.",
                $"Попыток: {_totalAttempts}. Время на решение: {RoundTimeSeconds} секунд. Введите ответ и нажмите «Проверить».");

            txtAnswer.Focus();
        }

        private bool TryValidateAndCalculate(out double answer)
        {
            answer = 0;

            if (!GuessingInputValidator.TryParseDouble(txtA.Text, out double a, out string error))
            {
                ShowInputError("Параметр a: " + error, txtA);
                return false;
            }

            if (!GuessingInputValidator.TryParseDouble(txtB.Text, out double b, out error))
            {
                ShowInputError("Параметр b: " + error, txtB);
                return false;
            }

            if (!GuessingInputValidator.ValidateAngle(a, out error))
            {
                ShowInputError("Параметр a: " + error, txtA);
                return false;
            }

            if (!GuessingInputValidator.ValidateB(b, out error))
            {
                ShowInputError("Параметр b: " + error, txtB);
                return false;
            }

            if (!GuessingInputValidator.ValidateAttempts((int)numAttempts.Value, out error))
            {
                ShowInputError("Количество попыток: " + error, numAttempts);
                return false;
            }

            if (!GuessingFunction.TryCalculateVerified(a, b, out answer, out _, out error))
            {
                ShowInputError(error, txtA);
                return false;
            }

            return true;
        }

        private void btnCheck_Click(object? sender, EventArgs e)
        {
            CheckAnswer();
        }

        private void txtAnswer_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                CheckAnswer();
            }
        }

        private void txtA_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtB.Focus();
                txtB.SelectAll();
            }
        }

        private void txtB_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                StartRound();
            }
        }

        private void CheckAnswer()
        {
            if (!_roundActive)
            {
                return;
            }

            if (!GuessingInputValidator.TryParseDouble(txtAnswer.Text, out double answer, out string error))
            {
                ShowInputError("Ваш ответ: " + error, txtAnswer);
                return;
            }

            _attemptsUsed++;

            if (GuessingInputValidator.IsAnswerCorrect(_correctAnswer, answer))
            {
                FinishRound(RoundOutcome.Won);
                return;
            }

            _attemptsLeft--;
            lblAttempts.Text = $"Осталось попыток: {Math.Max(0, _attemptsLeft)} из {_totalAttempts}";

            if (_attemptsLeft > 0)
            {
                string formattedAnswer = FormatNumber(Math.Round(answer, 2));
                ShowMessage(
                    "Ответ неверный.",
                    $"Ваш ответ: {formattedAnswer}. Осталось попыток: {_attemptsLeft} из {_totalAttempts}.");
                txtAnswer.SelectAll();
                txtAnswer.Focus();
            }
            else
            {
                FinishRound(RoundOutcome.Lost);
            }
        }

        private void gameTimer_Tick(object? sender, EventArgs e)
        {
            if (!_roundActive)
            {
                return;
            }

            UpdateTimerDisplay();

            if (_roundClock.IsExpired)
            {
                FinishRound(RoundOutcome.Timeout);
            }
        }

        private void UpdateTimerDisplay()
        {
            double remainingSeconds = _roundClock.Remaining.TotalSeconds;
            lblTimer.Text = $"Осталось времени: {remainingSeconds:0.0} с";

            int progressValue = (int)Math.Round(_roundClock.Progress * progressTime.Maximum);
            progressTime.Value = Math.Clamp(progressValue, progressTime.Minimum, progressTime.Maximum);
        }

        private void FinishRound(RoundOutcome outcome)
        {
            if (!_roundActive)
            {
                return;
            }

            _roundActive = false;
            _roundClock.Stop();
            gameTimer.Stop();
            UpdateTimerDisplay();

            if (outcome == RoundOutcome.Timeout)
            {
                progressTime.Value = progressTime.Minimum;
                lblTimer.Text = "Осталось времени: 0,0 с";
            }

            txtA.Enabled = true;
            txtB.Enabled = true;
            numAttempts.Enabled = true;

            txtAnswer.Enabled = false;
            btnStart.Enabled = true;
            btnCheck.Enabled = false;

            lblControl.Text = "Контроль вычислений: пройден ✓";

            string correctAnswer = FormatNumber(_correctAnswer);
            string elapsed = _roundClock.Elapsed.TotalSeconds.ToString("0.0", CultureInfo.CurrentCulture);
            string details =
                $"Верный ответ: {correctAnswer}. Время: {elapsed} с. Использовано попыток: {_attemptsUsed} из {_totalAttempts}.";

            switch (outcome)
            {
                case RoundOutcome.Won:
                    ShowMessage("Поздравляем! Ответ верный.", details);
                    break;
                case RoundOutcome.Lost:
                    ShowMessage("Ответ неверный. Попытки закончились.", details);
                    break;
                case RoundOutcome.Timeout:
                    ShowMessage("Время вышло! Игра завершена.", details);
                    break;
            }
        }

        private void ShowInputError(string message, Control control)
        {
            ShowMessage("Ошибка ввода", message);
            control.Focus();

            if (control is TextBoxBase textBox)
            {
                textBox.SelectAll();
            }
        }

        private void ShowMessage(string title, string details)
        {
            lblResult.Text = title;
            lblDetails.Text = details;
        }

        private static string FormatNumber(double value)
        {
            return value.ToString("0.00", CultureInfo.CurrentCulture);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private enum RoundOutcome
        {
            Won,
            Lost,
            Timeout
        }
    }
}
