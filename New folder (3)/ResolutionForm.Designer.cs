// Explicit aliases to completely prevent CS0104 ambiguity
using Font = System.Drawing.Font;
using FontStyle = System.Drawing.FontStyle;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;
using Color = System.Drawing.Color;

namespace Student_Page
{
    partial class ResolutionForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblHeaderTitle = new Label();
            lblHeaderSubtitle = new Label();
            lblModeBadge = new Label();
            grpStep1 = new GroupBox();
            txtStep1Outcome = new TextBox();
            lblStep1Outcome = new Label();
            txtStep1Name = new TextBox();
            lblStep1Name = new Label();
            grpStep2 = new GroupBox();
            txtStep2Outcome = new TextBox();
            lblStep2Outcome = new Label();
            txtStep2Name = new TextBox();
            lblStep2Name = new Label();
            grpStep3 = new GroupBox();
            txtStep3Outcome = new TextBox();
            lblStep3Outcome = new Label();
            txtStep3Name = new TextBox();
            lblStep3Name = new Label();
            btnNext = new Button();
            btnBack = new Button();
            btnSaveDraft = new Button();
            btnClear = new Button();
            grpStep1.SuspendLayout();
            grpStep2.SuspendLayout();
            grpStep3.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblHeaderTitle.Location = new System.Drawing.Point(25, 18);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new System.Drawing.Size(378, 32);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "SEEKING RESOLUTION (Page 2 of 3)";
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblHeaderSubtitle.Location = new System.Drawing.Point(25, 50);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new System.Drawing.Size(537, 20);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Describe the steps you have taken to seek a resolution prior to this formal appeal.";
            // 
            // lblModeBadge
            // 
            lblModeBadge.AutoSize = true;
            lblModeBadge.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            lblModeBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblModeBadge.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
            lblModeBadge.Location = new System.Drawing.Point(565, 25);
            lblModeBadge.Padding = new Padding(6, 3, 6, 3);
            lblModeBadge.Name = "lblModeBadge";
            lblModeBadge.Size = new System.Drawing.Size(165, 26);
            lblModeBadge.TabIndex = 9;
            lblModeBadge.Text = "MODE: STUDENT ENTRY";
            // 
            // grpStep1
            // 
            grpStep1.Controls.Add(txtStep1Outcome);
            grpStep1.Controls.Add(lblStep1Outcome);
            grpStep1.Controls.Add(txtStep1Name);
            grpStep1.Controls.Add(lblStep1Name);
            grpStep1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            grpStep1.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            grpStep1.Location = new System.Drawing.Point(25, 80);
            grpStep1.Name = "grpStep1";
            grpStep1.Size = new System.Drawing.Size(705, 160);
            grpStep1.TabIndex = 2;
            grpStep1.TabStop = false;
            grpStep1.Text = "STEP 1: INSTRUCTOR OR FACULTY MEMBER";
            // 
            // txtStep1Outcome
            // 
            txtStep1Outcome.Font = new System.Drawing.Font("Segoe UI", 9F);
            txtStep1Outcome.Location = new System.Drawing.Point(15, 96);
            txtStep1Outcome.Multiline = true;
            txtStep1Outcome.Name = "txtStep1Outcome";
            txtStep1Outcome.PlaceholderText = "Describe the outcome of your communication with your instructor regarding this matter...";
            txtStep1Outcome.ScrollBars = ScrollBars.Vertical;
            txtStep1Outcome.Size = new System.Drawing.Size(675, 52);
            txtStep1Outcome.TabIndex = 3;
            txtStep1Outcome.TextChanged += Step1_TextChanged;
            // 
            // lblStep1Outcome
            // 
            lblStep1Outcome.AutoSize = true;
            lblStep1Outcome.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStep1Outcome.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblStep1Outcome.Location = new System.Drawing.Point(15, 74);
            lblStep1Outcome.Name = "lblStep1Outcome";
            lblStep1Outcome.Size = new System.Drawing.Size(379, 20);
            lblStep1Outcome.TabIndex = 2;
            lblStep1Outcome.Text = "Outcome of communication (and/or summary of emails):";
            // 
            // txtStep1Name
            // 
            txtStep1Name.Font = new System.Drawing.Font("Segoe UI", 9F);
            txtStep1Name.Location = new System.Drawing.Point(15, 44);
            txtStep1Name.Name = "txtStep1Name";
            txtStep1Name.PlaceholderText = "e.g., Dr. Jane Smith";
            txtStep1Name.Size = new System.Drawing.Size(320, 27);
            txtStep1Name.TabIndex = 1;
            txtStep1Name.TextChanged += Step1_TextChanged;
            // 
            // lblStep1Name
            // 
            lblStep1Name.AutoSize = true;
            lblStep1Name.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStep1Name.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblStep1Name.Location = new System.Drawing.Point(15, 23);
            lblStep1Name.Name = "lblStep1Name";
            lblStep1Name.Size = new System.Drawing.Size(189, 20);
            lblStep1Name.TabIndex = 0;
            lblStep1Name.Text = "Name of Instructor/Faculty:";
            // 
            // grpStep2
            // 
            grpStep2.Controls.Add(txtStep2Outcome);
            grpStep2.Controls.Add(lblStep2Outcome);
            grpStep2.Controls.Add(txtStep2Name);
            grpStep2.Controls.Add(lblStep2Name);
            grpStep2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            grpStep2.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            grpStep2.Location = new System.Drawing.Point(25, 250);
            grpStep2.Name = "grpStep2";
            grpStep2.Size = new System.Drawing.Size(705, 160);
            grpStep2.TabIndex = 3;
            grpStep2.TabStop = false;
            grpStep2.Text = "STEP 2: DEPARTMENT CHAIR OR PROGRAM DIRECTOR";
            // 
            // txtStep2Outcome
            // 
            txtStep2Outcome.Font = new System.Drawing.Font("Segoe UI", 9F);
            txtStep2Outcome.Location = new System.Drawing.Point(15, 96);
            txtStep2Outcome.Multiline = true;
            txtStep2Outcome.Name = "txtStep2Outcome";
            txtStep2Outcome.PlaceholderText = "Describe the outcome or response received from the Department Chair or Program Director...";
            txtStep2Outcome.ScrollBars = ScrollBars.Vertical;
            txtStep2Outcome.Size = new System.Drawing.Size(675, 52);
            txtStep2Outcome.TabIndex = 3;
            txtStep2Outcome.TextChanged += Step2_TextChanged;
            // 
            // lblStep2Outcome
            // 
            lblStep2Outcome.AutoSize = true;
            lblStep2Outcome.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStep2Outcome.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblStep2Outcome.Location = new System.Drawing.Point(15, 74);
            lblStep2Outcome.Name = "lblStep2Outcome";
            lblStep2Outcome.Size = new System.Drawing.Size(379, 20);
            lblStep2Outcome.TabIndex = 2;
            lblStep2Outcome.Text = "Outcome of communication (and/or summary of emails):";
            // 
            // txtStep2Name
            // 
            txtStep2Name.Font = new System.Drawing.Font("Segoe UI", 9F);
            txtStep2Name.Location = new System.Drawing.Point(15, 44);
            txtStep2Name.Name = "txtStep2Name";
            txtStep2Name.PlaceholderText = "e.g., Prof. Robert Davis";
            txtStep2Name.Size = new System.Drawing.Size(320, 27);
            txtStep2Name.TabIndex = 1;
            txtStep2Name.TextChanged += Step2_TextChanged;
            // 
            // lblStep2Name
            // 
            lblStep2Name.AutoSize = true;
            lblStep2Name.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStep2Name.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblStep2Name.Location = new System.Drawing.Point(15, 23);
            lblStep2Name.Name = "lblStep2Name";
            lblStep2Name.Size = new System.Drawing.Size(248, 20);
            lblStep2Name.TabIndex = 0;
            lblStep2Name.Text = "Name of Department Chair/Director:";
            // 
            // grpStep3
            // 
            grpStep3.Controls.Add(txtStep3Outcome);
            grpStep3.Controls.Add(lblStep3Outcome);
            grpStep3.Controls.Add(txtStep3Name);
            grpStep3.Controls.Add(lblStep3Name);
            grpStep3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            grpStep3.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            grpStep3.Location = new System.Drawing.Point(25, 420);
            grpStep3.Name = "grpStep3";
            grpStep3.Size = new System.Drawing.Size(705, 160);
            grpStep3.TabIndex = 4;
            grpStep3.TabStop = false;
            grpStep3.Text = "STEP 3: DEAN OR FACULTY DESIGNATE";
            // 
            // txtStep3Outcome
            // 
            txtStep3Outcome.Font = new System.Drawing.Font("Segoe UI", 9F);
            txtStep3Outcome.Location = new System.Drawing.Point(15, 96);
            txtStep3Outcome.Multiline = true;
            txtStep3Outcome.Name = "txtStep3Outcome";
            txtStep3Outcome.PlaceholderText = "Describe the final response or decision given by the Dean's office...";
            txtStep3Outcome.ScrollBars = ScrollBars.Vertical;
            txtStep3Outcome.Size = new System.Drawing.Size(675, 52);
            txtStep3Outcome.TabIndex = 3;
            // 
            // lblStep3Outcome
            // 
            lblStep3Outcome.AutoSize = true;
            lblStep3Outcome.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStep3Outcome.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblStep3Outcome.Location = new System.Drawing.Point(15, 74);
            lblStep3Outcome.Name = "lblStep3Outcome";
            lblStep3Outcome.Size = new System.Drawing.Size(379, 20);
            lblStep3Outcome.TabIndex = 2;
            lblStep3Outcome.Text = "Outcome of communication (and/or summary of emails):";
            // 
            // txtStep3Name
            // 
            txtStep3Name.Font = new System.Drawing.Font("Segoe UI", 9F);
            txtStep3Name.Location = new System.Drawing.Point(15, 44);
            txtStep3Name.Name = "txtStep3Name";
            txtStep3Name.PlaceholderText = "e.g., Dean Sarah Connor";
            txtStep3Name.Size = new System.Drawing.Size(320, 27);
            txtStep3Name.TabIndex = 1;
            // 
            // lblStep3Name
            // 
            lblStep3Name.AutoSize = true;
            lblStep3Name.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStep3Name.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblStep3Name.Location = new System.Drawing.Point(15, 23);
            lblStep3Name.Name = "lblStep3Name";
            lblStep3Name.Size = new System.Drawing.Size(206, 20);
            lblStep3Name.TabIndex = 0;
            lblStep3Name.Text = "Name of Dean or Designate:";
            // 
            // btnNext
            // 
            btnNext.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnNext.Cursor = Cursors.Hand;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnNext.ForeColor = System.Drawing.Color.White;
            btnNext.Location = new System.Drawing.Point(540, 595);
            btnNext.Name = "btnNext";
            btnNext.Size = new System.Drawing.Size(190, 38);
            btnNext.TabIndex = 5;
            btnNext.Text = "Next: Page 3 >";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnBack.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnBack.Location = new System.Drawing.Point(25, 595);
            btnBack.Name = "btnBack";
            btnBack.Size = new System.Drawing.Size(115, 38);
            btnBack.TabIndex = 6;
            btnBack.Text = "< Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnSaveDraft
            // 
            btnSaveDraft.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            btnSaveDraft.Cursor = Cursors.Hand;
            btnSaveDraft.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnSaveDraft.FlatStyle = FlatStyle.Flat;
            btnSaveDraft.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnSaveDraft.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnSaveDraft.Location = new System.Drawing.Point(150, 595);
            btnSaveDraft.Name = "btnSaveDraft";
            btnSaveDraft.Size = new System.Drawing.Size(115, 38);
            btnSaveDraft.TabIndex = 7;
            btnSaveDraft.Text = "Save Draft";
            btnSaveDraft.UseVisualStyleBackColor = false;
            btnSaveDraft.Click += btnSaveDraft_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnClear.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnClear.Location = new System.Drawing.Point(430, 595);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(95, 38);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // ResolutionForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            ClientSize = new System.Drawing.Size(755, 650);
            Controls.Add(btnClear);
            Controls.Add(btnSaveDraft);
            Controls.Add(btnBack);
            Controls.Add(btnNext);
            Controls.Add(grpStep3);
            Controls.Add(grpStep2);
            Controls.Add(grpStep1);
            Controls.Add(lblModeBadge);
            Controls.Add(lblHeaderSubtitle);
            Controls.Add(lblHeaderTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ResolutionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Seeking Resolution (Page 2 of 3)";
            Load += ResolutionForm_Load;
            grpStep1.ResumeLayout(false);
            grpStep1.PerformLayout();
            grpStep2.ResumeLayout(false);
            grpStep2.PerformLayout();
            grpStep3.ResumeLayout(false);
            grpStep3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private Label lblModeBadge;
        private GroupBox grpStep1;
        private TextBox txtStep1Outcome;
        private Label lblStep1Outcome;
        private TextBox txtStep1Name;
        private Label lblStep1Name;
        private GroupBox grpStep2;
        private TextBox txtStep2Outcome;
        private Label lblStep2Outcome;
        private TextBox txtStep2Name;
        private Label lblStep2Name;
        private GroupBox grpStep3;
        private TextBox txtStep3Outcome;
        private Label lblStep3Outcome;
        private TextBox txtStep3Name;
        private Label lblStep3Name;
        private Button btnNext;
        private Button btnBack;
        private Button btnSaveDraft;
        private Button btnClear;
    }
}
