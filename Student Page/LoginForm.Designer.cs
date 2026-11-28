using Font = System.Drawing.Font;
using FontStyle = System.Drawing.FontStyle;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;
using Color = System.Drawing.Color;

namespace Student_Page
{
    partial class LoginForm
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            grpRole = new GroupBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            lblPasscode = new Label();
            txtPasscode = new TextBox();
            lblHint = new Label();
            btnContinue = new Button();
            btnExit = new Button();
            grpRole.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(24, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ACADEMIC APPEAL PORTAL";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(24, 54);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(330, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Select your role to continue to the appeal system.";
            // 
            // grpRole
            // 
            grpRole.Controls.Add(lblHint);
            grpRole.Controls.Add(txtPasscode);
            grpRole.Controls.Add(lblPasscode);
            grpRole.Controls.Add(cboRole);
            grpRole.Controls.Add(lblRole);
            grpRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpRole.ForeColor = Color.FromArgb(15, 23, 42);
            grpRole.Location = new Point(24, 88);
            grpRole.Name = "grpRole";
            grpRole.Size = new Size(390, 180);
            grpRole.TabIndex = 2;
            grpRole.TabStop = false;
            grpRole.Text = "ROLE & ACCESS";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 9F);
            lblRole.ForeColor = Color.FromArgb(51, 65, 85);
            lblRole.Location = new Point(16, 30);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(92, 20);
            lblRole.TabIndex = 0;
            lblRole.Text = "Select Role:";
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Font = new Font("Segoe UI", 9.5F);
            cboRole.FormattingEnabled = true;
            cboRole.Items.AddRange(new object[] { "Student", "Department Chair", "Dean" });
            cboRole.Location = new Point(16, 53);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(355, 29);
            cboRole.TabIndex = 1;
            cboRole.SelectedIndexChanged += cboRole_SelectedIndexChanged;
            // 
            // lblPasscode
            // 
            lblPasscode.AutoSize = true;
            lblPasscode.Font = new Font("Segoe UI", 9F);
            lblPasscode.ForeColor = Color.FromArgb(51, 65, 85);
            lblPasscode.Location = new Point(16, 94);
            lblPasscode.Name = "lblPasscode";
            lblPasscode.Size = new Size(140, 20);
            lblPasscode.TabIndex = 2;
            lblPasscode.Text = "Staff Passcode:";
            // 
            // txtPasscode
            // 
            txtPasscode.Font = new Font("Segoe UI", 9.5F);
            txtPasscode.Location = new Point(16, 117);
            txtPasscode.Name = "txtPasscode";
            txtPasscode.PasswordChar = '•';
            txtPasscode.PlaceholderText = "Not required for Students";
            txtPasscode.Size = new Size(355, 29);
            txtPasscode.TabIndex = 3;
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblHint.Location = new Point(16, 152);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(310, 18);
            lblHint.TabIndex = 4;
            lblHint.Text = "Demo passcodes — Chair: chair123 | Dean: dean123";
            // 
            // btnContinue
            // 
            btnContinue.BackColor = Color.FromArgb(37, 99, 235);
            btnContinue.Cursor = Cursors.Hand;
            btnContinue.FlatAppearance.BorderSize = 0;
            btnContinue.FlatStyle = FlatStyle.Flat;
            btnContinue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnContinue.ForeColor = Color.White;
            btnContinue.Location = new Point(254, 282);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new Size(160, 38);
            btnContinue.TabIndex = 3;
            btnContinue.Text = "Continue";
            btnContinue.UseVisualStyleBackColor = false;
            btnContinue.Click += btnContinue_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(241, 245, 249);
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 9.5F);
            btnExit.ForeColor = Color.FromArgb(51, 65, 85);
            btnExit.Location = new Point(24, 282);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 38);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            // 
            // LoginForm
            // 
            AcceptButton = btnContinue;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(440, 340);
            Controls.Add(btnExit);
            Controls.Add(btnContinue);
            Controls.Add(grpRole);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Academic Appeal Portal - Sign In";
            Load += LoginForm_Load;
            grpRole.ResumeLayout(false);
            grpRole.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private GroupBox grpRole;
        private Label lblRole;
        private ComboBox cboRole;
        private Label lblPasscode;
        private TextBox txtPasscode;
        private Label lblHint;
        private Button btnContinue;
        private Button btnExit;
    }
}
