namespace _6Lab
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Integration.ElementHost elementHostBackground;
        //-------------------------------------
        private Panel guessGame;
        private Label lblFormulaCaption;
        private Label lblFormula;
        private Label lblRules;
        private Label lblA;
        private TextBox txtA;
        private Label lblB;
        private TextBox txtB;
        private Label lblAttemptsInput;
        private NumericUpDown numAttempts;
        private Button btnStart;
        private Button btnNew;
        private Button btnMenu;
        private Label lblAnswer;
        private TextBox txtAnswer;
        private Button btnCheck;
        private Label lblAttempts;
        private Label lblTimer;
        private ProgressBar progressTime;
        private Label lblControl;
        private Label lblResultCaption;
        private Label lblResult;
        private Label lblDetails;
        private System.Windows.Forms.Timer gameTimer;
        //--------------------------------------

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            elementHostBackground = new System.Windows.Forms.Integration.ElementHost();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            guessGame = new Panel();
            info = new Panel();
            lblDetails = new Label();
            lblResult = new Label();
            lblResultCaption = new Label();
            lblControl = new Label();
            progressTime = new ProgressBar();
            lblTimer = new Label();
            lblAttempts = new Label();
            btnCheck = new Button();
            txtAnswer = new TextBox();
            lblAnswer = new Label();
            btnMenu = new Button();
            btnNew = new Button();
            btnStart = new Button();
            numAttempts = new NumericUpDown();
            lblAttemptsInput = new Label();
            txtB = new TextBox();
            lblB = new Label();
            txtA = new TextBox();
            lblA = new Label();
            lblRules = new Label();
            lblFormula = new Label();
            lblFormulaCaption = new Label();
            gameTimer = new System.Windows.Forms.Timer(components);
            infoLabel = new Label();
            exitInfo = new Button();
            pictureBox1 = new PictureBox();
            flowLayoutPanel1.SuspendLayout();
            guessGame.SuspendLayout();
            info.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAttempts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // elementHostBackground
            // 
            elementHostBackground.BackColor = Color.Black;
            resources.ApplyResources(elementHostBackground, "elementHostBackground");
            elementHostBackground.Name = "elementHostBackground";
            // 
            // button1
            // 
            resources.ApplyResources(button1, "button1");
            button1.Name = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            resources.ApplyResources(button2, "button2");
            button2.Name = "button2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            resources.ApplyResources(button3, "button3");
            button3.Name = "button3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            resources.ApplyResources(button4, "button4");
            button4.Name = "button4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            resources.ApplyResources(button5, "button5");
            button5.Name = "button5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.Transparent;
            flowLayoutPanel1.Controls.Add(button1);
            flowLayoutPanel1.Controls.Add(button2);
            flowLayoutPanel1.Controls.Add(button3);
            flowLayoutPanel1.Controls.Add(button4);
            flowLayoutPanel1.Controls.Add(button5);
            resources.ApplyResources(flowLayoutPanel1, "flowLayoutPanel1");
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // guessGame
            // 
            guessGame.BackColor = SystemColors.Control;
            guessGame.Controls.Add(info);
            guessGame.Controls.Add(lblDetails);
            guessGame.Controls.Add(lblResult);
            guessGame.Controls.Add(lblResultCaption);
            guessGame.Controls.Add(lblControl);
            guessGame.Controls.Add(progressTime);
            guessGame.Controls.Add(lblTimer);
            guessGame.Controls.Add(lblAttempts);
            guessGame.Controls.Add(btnCheck);
            guessGame.Controls.Add(txtAnswer);
            guessGame.Controls.Add(lblAnswer);
            guessGame.Controls.Add(btnMenu);
            guessGame.Controls.Add(btnNew);
            guessGame.Controls.Add(btnStart);
            guessGame.Controls.Add(numAttempts);
            guessGame.Controls.Add(lblAttemptsInput);
            guessGame.Controls.Add(txtB);
            guessGame.Controls.Add(lblB);
            guessGame.Controls.Add(txtA);
            guessGame.Controls.Add(lblA);
            guessGame.Controls.Add(lblRules);
            guessGame.Controls.Add(lblFormula);
            guessGame.Controls.Add(lblFormulaCaption);
            resources.ApplyResources(guessGame, "guessGame");
            guessGame.Name = "guessGame";
            guessGame.Paint += panel1_Paint;
            // 
            // info
            // 
            info.Controls.Add(pictureBox1);
            info.Controls.Add(exitInfo);
            info.Controls.Add(infoLabel);
            resources.ApplyResources(info, "info");
            info.Name = "info";
            // 
            // lblDetails
            // 
            resources.ApplyResources(lblDetails, "lblDetails");
            lblDetails.Name = "lblDetails";
            // 
            // lblResult
            // 
            resources.ApplyResources(lblResult, "lblResult");
            lblResult.Name = "lblResult";
            // 
            // lblResultCaption
            // 
            resources.ApplyResources(lblResultCaption, "lblResultCaption");
            lblResultCaption.Name = "lblResultCaption";
            // 
            // lblControl
            // 
            resources.ApplyResources(lblControl, "lblControl");
            lblControl.Name = "lblControl";
            // 
            // progressTime
            // 
            resources.ApplyResources(progressTime, "progressTime");
            progressTime.Maximum = 1000;
            progressTime.Name = "progressTime";
            progressTime.Style = ProgressBarStyle.Continuous;
            progressTime.Value = 1000;
            // 
            // lblTimer
            // 
            resources.ApplyResources(lblTimer, "lblTimer");
            lblTimer.Name = "lblTimer";
            // 
            // lblAttempts
            // 
            resources.ApplyResources(lblAttempts, "lblAttempts");
            lblAttempts.Name = "lblAttempts";
            // 
            // btnCheck
            // 
            resources.ApplyResources(btnCheck, "btnCheck");
            btnCheck.Name = "btnCheck";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
            // 
            // txtAnswer
            // 
            resources.ApplyResources(txtAnswer, "txtAnswer");
            txtAnswer.Name = "txtAnswer";
            txtAnswer.KeyDown += txtAnswer_KeyDown;
            // 
            // lblAnswer
            // 
            resources.ApplyResources(lblAnswer, "lblAnswer");
            lblAnswer.Name = "lblAnswer";
            // 
            // btnMenu
            // 
            resources.ApplyResources(btnMenu, "btnMenu");
            btnMenu.Name = "btnMenu";
            btnMenu.UseVisualStyleBackColor = true;
            btnMenu.Click += btnMenu_Click;
            // 
            // btnNew
            // 
            resources.ApplyResources(btnNew, "btnNew");
            btnNew.Name = "btnNew";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnStart
            // 
            resources.ApplyResources(btnStart, "btnStart");
            btnStart.Name = "btnStart";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // numAttempts
            // 
            resources.ApplyResources(numAttempts, "numAttempts");
            numAttempts.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numAttempts.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAttempts.Name = "numAttempts";
            numAttempts.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // lblAttemptsInput
            // 
            resources.ApplyResources(lblAttemptsInput, "lblAttemptsInput");
            lblAttemptsInput.Name = "lblAttemptsInput";
            // 
            // txtB
            // 
            resources.ApplyResources(txtB, "txtB");
            txtB.Name = "txtB";
            txtB.KeyDown += txtB_KeyDown;
            // 
            // lblB
            // 
            resources.ApplyResources(lblB, "lblB");
            lblB.Name = "lblB";
            // 
            // txtA
            // 
            resources.ApplyResources(txtA, "txtA");
            txtA.Name = "txtA";
            txtA.KeyDown += txtA_KeyDown;
            // 
            // lblA
            // 
            resources.ApplyResources(lblA, "lblA");
            lblA.Name = "lblA";
            // 
            // lblRules
            // 
            resources.ApplyResources(lblRules, "lblRules");
            lblRules.Name = "lblRules";
            // 
            // lblFormula
            // 
            resources.ApplyResources(lblFormula, "lblFormula");
            lblFormula.Name = "lblFormula";
            // 
            // lblFormulaCaption
            // 
            resources.ApplyResources(lblFormulaCaption, "lblFormulaCaption");
            lblFormulaCaption.Name = "lblFormulaCaption";
            // 
            // gameTimer
            // 
            gameTimer.Tick += gameTimer_Tick;
            // 
            // infoLabel
            // 
            resources.ApplyResources(infoLabel, "infoLabel");
            infoLabel.Name = "infoLabel";
            // 
            // exitInfo
            // 
            resources.ApplyResources(exitInfo, "exitInfo");
            exitInfo.Name = "exitInfo";
            exitInfo.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            resources.ApplyResources(pictureBox1, "pictureBox1");
            pictureBox1.Name = "pictureBox1";
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(guessGame);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(elementHostBackground);
            Name = "Form1";
            FormClosed += Form1_FormClosed;
            Load += Form1_Load;
            flowLayoutPanel1.ResumeLayout(false);
            guessGame.ResumeLayout(false);
            guessGame.PerformLayout();
            info.ResumeLayout(false);
            info.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAttempts).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel info;
        private Label infoLabel;
        private Button exitInfo;
        private PictureBox pictureBox1;
    }
}
