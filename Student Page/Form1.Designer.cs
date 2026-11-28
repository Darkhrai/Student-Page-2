// Explicit aliases to completely prevent CS0104 ambiguity
using Font = System.Drawing.Font;
using FontStyle = System.Drawing.FontStyle;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;
using Color = System.Drawing.Color;

namespace Student_Page;

partial class Form1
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
        grpInfo = new GroupBox();
        currentTime = new NumericUpDown();
        lblYear = new Label();
        cboTerm = new ComboBox();
        lblTerm = new Label();
        txtCourse = new TextBox();
        lblCourse = new Label();
        txtInstructor = new TextBox();
        lblInstructor = new Label();
        txtEmail = new TextBox();
        lblEmail = new Label();
        txtStudentId = new TextBox();
        lblStudentId = new Label();
        txtStudentName = new TextBox();
        lblStudentName = new Label();
        grpAppeal = new GroupBox();
        txtAppealSummary = new TextBox();
        lblAppealPrompt = new Label();
        btnNext = new Button();
        btnSaveAppeal = new Button();
        btnLoadAppeal = new Button();
        btnSearch = new Button();
        btnClear = new Button();
        btnSwitchRole = new Button();
        grpInfo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)currentTime).BeginInit();
        grpAppeal.SuspendLayout();
        SuspendLayout();
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
        lblHeaderTitle.Location = new System.Drawing.Point(25, 18);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new System.Drawing.Size(438, 32);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "STUDENT ACADEMIC APPEAL (Page 1)";
        // 
        // lblHeaderSubtitle
        // 
        lblHeaderSubtitle.AutoSize = true;
        lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblHeaderSubtitle.Location = new System.Drawing.Point(25, 52);
        lblHeaderSubtitle.Name = "lblHeaderSubtitle";
        lblHeaderSubtitle.Size = new System.Drawing.Size(547, 20);
        lblHeaderSubtitle.TabIndex = 1;
        lblHeaderSubtitle.Text = "Fill in the required student and course details, then submit your appeal statement.";
        // 
        // lblModeBadge
        // 
        lblModeBadge.AutoSize = true;
        lblModeBadge.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
        lblModeBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        lblModeBadge.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
        lblModeBadge.Location = new System.Drawing.Point(580, 25);
        lblModeBadge.Padding = new Padding(6, 3, 6, 3);
        lblModeBadge.Name = "lblModeBadge";
        lblModeBadge.Size = new System.Drawing.Size(165, 26);
        lblModeBadge.TabIndex = 7;
        lblModeBadge.Text = "MODE: STUDENT ENTRY";
        // 
        // grpInfo
        // 
        grpInfo.Controls.Add(currentTime);
        grpInfo.Controls.Add(lblYear);
        grpInfo.Controls.Add(cboTerm);
        grpInfo.Controls.Add(lblTerm);
        grpInfo.Controls.Add(txtCourse);
        grpInfo.Controls.Add(lblCourse);
        grpInfo.Controls.Add(txtInstructor);
        grpInfo.Controls.Add(lblInstructor);
        grpInfo.Controls.Add(txtEmail);
        grpInfo.Controls.Add(lblEmail);
        grpInfo.Controls.Add(txtStudentId);
        grpInfo.Controls.Add(lblStudentId);
        grpInfo.Controls.Add(txtStudentName);
        grpInfo.Controls.Add(lblStudentName);
        grpInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        grpInfo.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        grpInfo.Location = new System.Drawing.Point(25, 85);
        grpInfo.Name = "grpInfo";
        grpInfo.Size = new System.Drawing.Size(720, 220);
        grpInfo.TabIndex = 2;
        grpInfo.TabStop = false;
        grpInfo.Text = "STUDENT AND COURSE INFORMATION";
        // 
        // currentTime
        // 
        currentTime.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        currentTime.Location = new System.Drawing.Point(570, 172);
        currentTime.Maximum = new decimal(new int[] { 2050, 0, 0, 0 });
        currentTime.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
        currentTime.Name = "currentTime";
        currentTime.Size = new System.Drawing.Size(125, 29);
        currentTime.TabIndex = 13;
        currentTime.Value = new decimal(new int[] { 2026, 0, 0, 0 });
        // 
        // lblYear
        // 
        lblYear.AutoSize = true;
        lblYear.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblYear.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        lblYear.Location = new System.Drawing.Point(570, 150);
        lblYear.Name = "lblYear";
        lblYear.Size = new System.Drawing.Size(40, 20);
        lblYear.TabIndex = 12;
        lblYear.Text = "Year:";
        // 
        // cboTerm
        // 
        cboTerm.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTerm.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cboTerm.FormattingEnabled = true;
        cboTerm.Items.AddRange(new object[] { "Fall", "Winter", "Spring", "Summer" });
        cboTerm.Location = new System.Drawing.Point(375, 172);
        cboTerm.Name = "cboTerm";
        cboTerm.Size = new System.Drawing.Size(175, 29);
        cboTerm.TabIndex = 11;
        // 
        // lblTerm
        // 
        lblTerm.AutoSize = true;
        lblTerm.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblTerm.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        lblTerm.Location = new System.Drawing.Point(375, 150);
        lblTerm.Name = "lblTerm";
        lblTerm.Size = new System.Drawing.Size(111, 20);
        lblTerm.TabIndex = 10;
        lblTerm.Text = "Academic Term:";
        // 
        // txtCourse
        // 
        txtCourse.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtCourse.Location = new System.Drawing.Point(20, 172);
        txtCourse.Name = "txtCourse";
        txtCourse.PlaceholderText = "e.g., CS 101 - Intro to Programming";
        txtCourse.Size = new System.Drawing.Size(325, 29);
        txtCourse.TabIndex = 9;
        // 
        // lblCourse
        // 
        lblCourse.AutoSize = true;
        lblCourse.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblCourse.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        lblCourse.Location = new System.Drawing.Point(20, 150);
        lblCourse.Name = "lblCourse";
        lblCourse.Size = new System.Drawing.Size(157, 20);
        lblCourse.TabIndex = 8;
        lblCourse.Text = "Course (Code && Title):";
        // 
        // txtInstructor
        // 
        txtInstructor.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtInstructor.Location = new System.Drawing.Point(375, 112);
        txtInstructor.Name = "txtInstructor";
        txtInstructor.PlaceholderText = "e.g., Dr. Jane Smith";
        txtInstructor.Size = new System.Drawing.Size(320, 29);
        txtInstructor.TabIndex = 7;
        // 
        // lblInstructor
        // 
        lblInstructor.AutoSize = true;
        lblInstructor.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblInstructor.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        lblInstructor.Location = new System.Drawing.Point(375, 90);
        lblInstructor.Name = "lblInstructor";
        lblInstructor.Size = new System.Drawing.Size(119, 20);
        lblInstructor.TabIndex = 6;
        lblInstructor.Text = "Instructor Name:";
        // 
        // txtEmail
        // 
        txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtEmail.Location = new System.Drawing.Point(20, 112);
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "e.g., student@university.edu";
        txtEmail.Size = new System.Drawing.Size(325, 29);
        txtEmail.TabIndex = 5;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblEmail.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        lblEmail.Location = new System.Drawing.Point(20, 90);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new System.Drawing.Size(106, 20);
        lblEmail.TabIndex = 4;
        lblEmail.Text = "Student Email:";
        // 
        // txtStudentId
        // 
        txtStudentId.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtStudentId.Location = new System.Drawing.Point(375, 52);
        txtStudentId.Name = "txtStudentId";
        txtStudentId.PlaceholderText = "e.g., S1098234";
        txtStudentId.Size = new System.Drawing.Size(320, 29);
        txtStudentId.TabIndex = 3;
        // 
        // lblStudentId
        // 
        lblStudentId.AutoSize = true;
        lblStudentId.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblStudentId.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        lblStudentId.Location = new System.Drawing.Point(375, 30);
        lblStudentId.Name = "lblStudentId";
        lblStudentId.Size = new System.Drawing.Size(98, 20);
        lblStudentId.TabIndex = 2;
        lblStudentId.Text = "Student ID #:";
        // 
        // txtStudentName
        // 
        txtStudentName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtStudentName.Location = new System.Drawing.Point(20, 52);
        txtStudentName.Name = "txtStudentName";
        txtStudentName.PlaceholderText = "e.g., Alex Johnson";
        txtStudentName.Size = new System.Drawing.Size(325, 29);
        txtStudentName.TabIndex = 1;
        // 
        // lblStudentName
        // 
        lblStudentName.AutoSize = true;
        lblStudentName.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblStudentName.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        lblStudentName.Location = new System.Drawing.Point(20, 30);
        lblStudentName.Name = "lblStudentName";
        lblStudentName.Size = new System.Drawing.Size(107, 20);
        lblStudentName.TabIndex = 0;
        lblStudentName.Text = "Student Name:";
        // 
        // grpAppeal
        // 
        grpAppeal.Controls.Add(txtAppealSummary);
        grpAppeal.Controls.Add(lblAppealPrompt);
        grpAppeal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        grpAppeal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        grpAppeal.Location = new System.Drawing.Point(25, 320);
        grpAppeal.Name = "grpAppeal";
        grpAppeal.Size = new System.Drawing.Size(720, 240);
        grpAppeal.TabIndex = 3;
        grpAppeal.TabStop = false;
        grpAppeal.Text = "SUMMARY OF APPEAL";
        // 
        // txtAppealSummary
        // 
        txtAppealSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtAppealSummary.Location = new System.Drawing.Point(20, 56);
        txtAppealSummary.Multiline = true;
        txtAppealSummary.Name = "txtAppealSummary";
        txtAppealSummary.PlaceholderText = "Provide a clear and concise description of the reason for your appeal, grading concerns, or extenuating circumstances...";
        txtAppealSummary.ScrollBars = ScrollBars.Vertical;
        txtAppealSummary.Size = new System.Drawing.Size(675, 168);
        txtAppealSummary.TabIndex = 1;
        // 
        // lblAppealPrompt
        // 
        lblAppealPrompt.AutoSize = true;
        lblAppealPrompt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
        lblAppealPrompt.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
        lblAppealPrompt.Location = new System.Drawing.Point(20, 28);
        lblAppealPrompt.Name = "lblAppealPrompt";
        lblAppealPrompt.Size = new System.Drawing.Size(495, 20);
        lblAppealPrompt.TabIndex = 0;
        lblAppealPrompt.Text = "Use this space to provide a detailed description of the issue you are appealing:";
        // 
        // btnNext
        // 
        btnNext.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnNext.Cursor = Cursors.Hand;
        btnNext.FlatAppearance.BorderSize = 0;
        btnNext.FlatStyle = FlatStyle.Flat;
        btnNext.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnNext.ForeColor = System.Drawing.Color.White;
        btnNext.Location = new System.Drawing.Point(545, 580);
        btnNext.Name = "btnNext";
        btnNext.Size = new System.Drawing.Size(200, 38);
        btnNext.TabIndex = 4;
        btnNext.Text = "Next: Seeking Resolution >";
        btnNext.UseVisualStyleBackColor = false;
        btnNext.Click += btnNext_Click;
        // 
        // btnSaveAppeal
        // 
        btnSaveAppeal.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        btnSaveAppeal.Cursor = Cursors.Hand;
        btnSaveAppeal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnSaveAppeal.FlatStyle = FlatStyle.Flat;
        btnSaveAppeal.Font = new System.Drawing.Font("Segoe UI", 9F);
        btnSaveAppeal.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnSaveAppeal.Location = new System.Drawing.Point(25, 580);
        btnSaveAppeal.Name = "btnSaveAppeal";
        btnSaveAppeal.Size = new System.Drawing.Size(100, 38);
        btnSaveAppeal.TabIndex = 5;
        btnSaveAppeal.Text = "Save Draft";
        btnSaveAppeal.UseVisualStyleBackColor = false;
        btnSaveAppeal.Click += btnSaveAppeal_Click;
        // 
        // btnLoadAppeal
        // 
        btnLoadAppeal.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        btnLoadAppeal.Cursor = Cursors.Hand;
        btnLoadAppeal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnLoadAppeal.FlatStyle = FlatStyle.Flat;
        btnLoadAppeal.Font = new System.Drawing.Font("Segoe UI", 9F);
        btnLoadAppeal.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnLoadAppeal.Location = new System.Drawing.Point(135, 580);
        btnLoadAppeal.Name = "btnLoadAppeal";
        btnLoadAppeal.Size = new System.Drawing.Size(110, 38);
        btnLoadAppeal.TabIndex = 6;
        btnLoadAppeal.Text = "Load Appeal...";
        btnLoadAppeal.UseVisualStyleBackColor = false;
        btnLoadAppeal.Click += btnLoadAppeal_Click;
        // 
        // btnSearch
        // 
        btnSearch.BackColor = System.Drawing.Color.FromArgb(243, 232, 255);
        btnSearch.Cursor = Cursors.Hand;
        btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(216, 180, 254);
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnSearch.ForeColor = System.Drawing.Color.FromArgb(126, 34, 206);
        btnSearch.Location = new System.Drawing.Point(255, 580);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new System.Drawing.Size(185, 38);
        btnSearch.TabIndex = 7;
        btnSearch.Text = "Search (Chair && Dean)";
        btnSearch.UseVisualStyleBackColor = false;
        btnSearch.Click += btnSearch_Click;
        // 
        // btnClear
        // 
        btnClear.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        btnClear.Cursor = Cursors.Hand;
        btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new System.Drawing.Font("Segoe UI", 9F);
        btnClear.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnClear.Location = new System.Drawing.Point(450, 580);
        btnClear.Name = "btnClear";
        btnClear.Size = new System.Drawing.Size(85, 38);
        btnClear.TabIndex = 8;
        btnClear.Text = "Clear";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += btnClear_Click;
        // 
        // btnSwitchRole
        // 
        btnSwitchRole.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        btnSwitchRole.Cursor = Cursors.Hand;
        btnSwitchRole.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnSwitchRole.FlatStyle = FlatStyle.Flat;
        btnSwitchRole.Font = new System.Drawing.Font("Segoe UI", 8F);
        btnSwitchRole.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnSwitchRole.Location = new System.Drawing.Point(645, 53);
        btnSwitchRole.Name = "btnSwitchRole";
        btnSwitchRole.Size = new System.Drawing.Size(100, 26);
        btnSwitchRole.TabIndex = 9;
        btnSwitchRole.Text = "Switch Role";
        btnSwitchRole.UseVisualStyleBackColor = false;
        btnSwitchRole.Click += btnSwitchRole_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
        ClientSize = new System.Drawing.Size(770, 638);
        Controls.Add(btnSwitchRole);
        Controls.Add(lblModeBadge);
        Controls.Add(btnClear);
        Controls.Add(btnSearch);
        Controls.Add(btnLoadAppeal);
        Controls.Add(btnSaveAppeal);
        Controls.Add(btnNext);
        Controls.Add(grpAppeal);
        Controls.Add(grpInfo);
        Controls.Add(lblHeaderSubtitle);
        Controls.Add(lblHeaderTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Student Course Appeal Form (Page 1)";
        Load += Form1_Load;
        grpInfo.ResumeLayout(false);
        grpInfo.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)currentTime).EndInit();
        grpAppeal.ResumeLayout(false);
        grpAppeal.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblHeaderTitle;
    private Label lblHeaderSubtitle;
    private Label lblModeBadge;
    private GroupBox grpInfo;
    private Label lblStudentName;
    private TextBox txtStudentName;
    private Label lblStudentId;
    private TextBox txtStudentId;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblInstructor;
    private TextBox txtInstructor;
    private Label lblCourse;
    private TextBox txtCourse;
    private Label lblTerm;
    private ComboBox cboTerm;
    private Label lblYear;
    private NumericUpDown currentTime;
    private GroupBox grpAppeal;
    private Label lblAppealPrompt;
    private TextBox txtAppealSummary;
    private Button btnNext;
    private Button btnSaveAppeal;
    private Button btnLoadAppeal;
    private Button btnSearch;
    private Button btnClear;
    private Button btnSwitchRole;
}
