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
        private Panel panel1;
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
            panel1 = new Panel();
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
            flowLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAttempts).BeginInit();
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
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(lblDetails);
            panel1.Controls.Add(lblResult);
            panel1.Controls.Add(lblResultCaption);
            panel1.Controls.Add(lblControl);
            panel1.Controls.Add(progressTime);
            panel1.Controls.Add(lblTimer);
            panel1.Controls.Add(lblAttempts);
            panel1.Controls.Add(btnCheck);
            panel1.Controls.Add(txtAnswer);
            panel1.Controls.Add(lblAnswer);
            panel1.Controls.Add(btnMenu);
            panel1.Controls.Add(btnNew);
            panel1.Controls.Add(btnStart);
            panel1.Controls.Add(numAttempts);
            panel1.Controls.Add(lblAttemptsInput);
            panel1.Controls.Add(txtB);
            panel1.Controls.Add(lblB);
            panel1.Controls.Add(txtA);
            panel1.Controls.Add(lblA);
            panel1.Controls.Add(lblRules);
            panel1.Controls.Add(lblFormula);
            panel1.Controls.Add(lblFormulaCaption);
            resources.ApplyResources(panel1, "panel1");
            panel1.Name = "panel1";
            panel1.Paint += panel1_Paint;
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
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(elementHostBackground);
            Name = "Form1";
            FormClosed += Form1_FormClosed;
            Load += Form1_Load;
            flowLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAttempts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
