using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using Font = System.Drawing.Font;
using FontStyle = System.Drawing.FontStyle;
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
        btnSubmit = new Button();
        btnClear = new Button();
        btnSaveToFile = new Button();
        grpInfo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)currentTime).BeginInit();
        grpAppeal.SuspendLayout();
        SuspendLayout();
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblHeaderTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblHeaderTitle.Location = new Point(25, 20);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new Size(351, 32);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "STUDENT ACADEMIC APPEAL";
        // 
        // lblHeaderSubtitle
        // 
        lblHeaderSubtitle.AutoSize = true;
        lblHeaderSubtitle.Font = new Font("Segoe UI", 9F);
        lblHeaderSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblHeaderSubtitle.Location = new Point(25, 54);
        lblHeaderSubtitle.Name = "lblHeaderSubtitle";
        lblHeaderSubtitle.Size = new Size(547, 20);
        lblHeaderSubtitle.TabIndex = 1;
        lblHeaderSubtitle.Text = "Fill in the required student and course details, then submit your appeal statement.";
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
        grpInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpInfo.ForeColor = Color.FromArgb(15, 23, 42);
        grpInfo.Location = new Point(25, 90);
        grpInfo.Name = "grpInfo";
        grpInfo.Size = new Size(720, 220);
        grpInfo.TabIndex = 2;
        grpInfo.TabStop = false;
        grpInfo.Text = "STUDENT AND COURSE INFORMATION";
        // 
        // currentTime
        // 
        currentTime.Font = new Font("Segoe UI", 9.5F);
        currentTime.Location = new Point(570, 172);
        currentTime.Maximum = new decimal(new int[] { 2050, 0, 0, 0 });
        currentTime.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
        currentTime.Name = "currentTime";
        currentTime.Size = new Size(125, 29);
        currentTime.TabIndex = 13;
        currentTime.Value = new decimal(new int[] { 2026, 0, 0, 0 });
        // 
        // lblYear
        // 
        lblYear.AutoSize = true;
        lblYear.Font = new Font("Segoe UI", 9F);
        lblYear.ForeColor = Color.FromArgb(51, 65, 85);
        lblYear.Location = new Point(570, 150);
        lblYear.Name = "lblYear";
        lblYear.Size = new Size(40, 20);
        lblYear.TabIndex = 12;
        lblYear.Text = "Year:";
        // 
        // cboTerm
        // 
        cboTerm.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTerm.Font = new Font("Segoe UI", 9.5F);
        cboTerm.FormattingEnabled = true;
        cboTerm.Items.AddRange(new object[] { "Fall", "Winter", "Spring", "Summer" });
        cboTerm.Location = new Point(375, 172);
        cboTerm.Name = "cboTerm";
        cboTerm.Size = new Size(175, 29);
        cboTerm.TabIndex = 11;
        // 
        // lblTerm
        // 
        lblTerm.AutoSize = true;
        lblTerm.Font = new Font("Segoe UI", 9F);
        lblTerm.ForeColor = Color.FromArgb(51, 65, 85);
        lblTerm.Location = new Point(375, 150);
        lblTerm.Name = "lblTerm";
        lblTerm.Size = new Size(115, 20);
        lblTerm.TabIndex = 10;
        lblTerm.Text = "Academic Term:";
        // 
        // txtCourse
        // 
        txtCourse.Font = new Font("Segoe UI", 9.5F);
        txtCourse.Location = new Point(20, 172);
        txtCourse.Name = "txtCourse";
        txtCourse.PlaceholderText = "e.g., CS 101 - Intro to Programming";
        txtCourse.Size = new Size(325, 29);
        txtCourse.TabIndex = 9;
        // 
        // lblCourse
        // 
        lblCourse.AutoSize = true;
        lblCourse.Font = new Font("Segoe UI", 9F);
        lblCourse.ForeColor = Color.FromArgb(51, 65, 85);
        lblCourse.Location = new Point(20, 150);
        lblCourse.Name = "lblCourse";
        lblCourse.Size = new Size(155, 20);
        lblCourse.TabIndex = 8;
        lblCourse.Text = "Course (Code && Title):";
        // 
        // txtInstructor
        // 
        txtInstructor.Font = new Font("Segoe UI", 9.5F);
        txtInstructor.Location = new Point(375, 112);
        txtInstructor.Name = "txtInstructor";
        txtInstructor.PlaceholderText = "e.g., Dr. Jane Smith";
        txtInstructor.Size = new Size(320, 29);
        txtInstructor.TabIndex = 7;
        // 
        // lblInstructor
        // 
        lblInstructor.AutoSize = true;
        lblInstructor.Font = new Font("Segoe UI", 9F);
        lblInstructor.ForeColor = Color.FromArgb(51, 65, 85);
        lblInstructor.Location = new Point(375, 90);
        lblInstructor.Name = "lblInstructor";
        lblInstructor.Size = new Size(118, 20);
        lblInstructor.TabIndex = 6;
        lblInstructor.Text = "Instructor Name:";
        // 
        // txtEmail
        // 
        txtEmail.Font = new Font("Segoe UI", 9.5F);
        txtEmail.Location = new Point(20, 112);
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "e.g., student@university.edu";
        txtEmail.Size = new Size(325, 29);
        txtEmail.TabIndex = 5;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI", 9F);
        lblEmail.ForeColor = Color.FromArgb(51, 65, 85);
        lblEmail.Location = new Point(20, 90);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(104, 20);
        lblEmail.TabIndex = 4;
        lblEmail.Text = "Student Email:";
        // 
        // txtStudentId
        // 
        txtStudentId.Font = new Font("Segoe UI", 9.5F);
        txtStudentId.Location = new Point(375, 52);
        txtStudentId.Name = "txtStudentId";
        txtStudentId.PlaceholderText = "e.g., S1098234";
        txtStudentId.Size = new Size(320, 29);
        txtStudentId.TabIndex = 3;
        // 
        // lblStudentId
        // 
        lblStudentId.AutoSize = true;
        lblStudentId.Font = new Font("Segoe UI", 9F);
        lblStudentId.ForeColor = Color.FromArgb(51, 65, 85);
        lblStudentId.Location = new Point(375, 30);
        lblStudentId.Name = "lblStudentId";
        lblStudentId.Size = new Size(95, 20);
        lblStudentId.TabIndex = 2;
        lblStudentId.Text = "Student ID #:";
        // 
        // txtStudentName
        // 
        txtStudentName.Font = new Font("Segoe UI", 9.5F);
        txtStudentName.Location = new Point(20, 52);
        txtStudentName.Name = "txtStudentName";
        txtStudentName.PlaceholderText = "e.g., Alex Johnson";
        txtStudentName.Size = new Size(325, 29);
        txtStudentName.TabIndex = 1;
        // 
        // lblStudentName
        // 
        lblStudentName.AutoSize = true;
        lblStudentName.Font = new Font("Segoe UI", 9F);
        lblStudentName.ForeColor = Color.FromArgb(51, 65, 85);
        lblStudentName.Location = new Point(20, 30);
        lblStudentName.Name = "lblStudentName";
        lblStudentName.Size = new Size(107, 20);
        lblStudentName.TabIndex = 0;
        lblStudentName.Text = "Student Name:";
        // 
        // grpAppeal
        // 
        grpAppeal.Controls.Add(txtAppealSummary);
        grpAppeal.Controls.Add(lblAppealPrompt);
        grpAppeal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpAppeal.ForeColor = Color.FromArgb(15, 23, 42);
        grpAppeal.Location = new Point(25, 325);
        grpAppeal.Name = "grpAppeal";
        grpAppeal.Size = new Size(720, 240);
        grpAppeal.TabIndex = 3;
        grpAppeal.TabStop = false;
        grpAppeal.Text = "SUMMARY OF APPEAL";
        // 
        // txtAppealSummary
        // 
        txtAppealSummary.Font = new Font("Segoe UI", 9.5F);
        txtAppealSummary.Location = new Point(20, 56);
        txtAppealSummary.Multiline = true;
        txtAppealSummary.Name = "txtAppealSummary";
        txtAppealSummary.PlaceholderText = "Provide a clear and concise description of the reason for your appeal, grading concerns, or extenuating circumstances...";
        txtAppealSummary.ScrollBars = ScrollBars.Vertical;
        txtAppealSummary.Size = new Size(675, 168);
        txtAppealSummary.TabIndex = 1;
        // 
        // lblAppealPrompt
        // 
        lblAppealPrompt.AutoSize = true;
        lblAppealPrompt.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblAppealPrompt.ForeColor = Color.FromArgb(71, 85, 105);
        lblAppealPrompt.Location = new Point(20, 28);
        lblAppealPrompt.Name = "lblAppealPrompt";
        lblAppealPrompt.Size = new Size(549, 21);
        lblAppealPrompt.TabIndex = 0;
        lblAppealPrompt.Text = "Use this space to provide a detailed description of the issue you are appealing:";
        // 
        // btnSubmit
        // 
        btnSubmit.BackColor = Color.FromArgb(37, 99, 235);
        btnSubmit.Cursor = Cursors.Hand;
        btnSubmit.FlatAppearance.BorderSize = 0;
        btnSubmit.FlatStyle = FlatStyle.Flat;
        btnSubmit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSubmit.ForeColor = Color.White;
        btnSubmit.Location = new Point(605, 580);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(140, 38);
        btnSubmit.TabIndex = 4;
        btnSubmit.Text = "Submit Appeal";
        btnSubmit.UseVisualStyleBackColor = false;
        btnSubmit.Click += btnSubmit_Click;
        // 
        // btnClear
        // 
        btnClear.BackColor = Color.FromArgb(241, 245, 249);
        btnClear.Cursor = Cursors.Hand;
        btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 9.5F);
        btnClear.ForeColor = Color.FromArgb(51, 65, 85);
        btnClear.Location = new Point(485, 580);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(110, 38);
        btnClear.TabIndex = 5;
        btnClear.Text = "Clear Form";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += btnClear_Click;
        // 
        // btnSaveToFile
        // 
        btnSaveToFile.BackColor = Color.FromArgb(241, 245, 249);
        btnSaveToFile.Cursor = Cursors.Hand;
        btnSaveToFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnSaveToFile.FlatStyle = FlatStyle.Flat;
        btnSaveToFile.Font = new Font("Segoe UI", 9.5F);
        btnSaveToFile.ForeColor = Color.FromArgb(51, 65, 85);
        btnSaveToFile.Location = new Point(25, 580);
        btnSaveToFile.Name = "btnSaveToFile";
        btnSaveToFile.Size = new Size(130, 38);
        btnSaveToFile.TabIndex = 6;
        btnSaveToFile.Text = "Export to Text";
        btnSaveToFile.UseVisualStyleBackColor = false;
        btnSaveToFile.Click += btnSaveToFile_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(250, 250, 250);
        ClientSize = new Size(770, 638);
        Controls.Add(btnSaveToFile);
        Controls.Add(btnClear);
        Controls.Add(btnSubmit);
        Controls.Add(grpAppeal);
        Controls.Add(grpInfo);
        Controls.Add(lblHeaderSubtitle);
        Controls.Add(lblHeaderTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Student Course Appeal Form";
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
    private Button btnSubmit;
    private Button btnClear;
    private Button btnSaveToFile;
}
