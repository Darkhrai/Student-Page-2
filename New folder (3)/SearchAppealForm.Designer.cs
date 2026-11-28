// Explicit aliases to prevent any CS0104 ambiguity
using Font = System.Drawing.Font;
using FontStyle = System.Drawing.FontStyle;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;
using Color = System.Drawing.Color;

namespace Student_Page
{
    partial class SearchAppealForm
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
            grpSearch = new GroupBox();
            btnShowAll = new Button();
            btnSearch = new Button();
            txtSearchQuery = new TextBox();
            lblSearchPrompt = new Label();
            dgvResults = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colCourse = new DataGridViewTextBoxColumn();
            colTerm = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colFilePath = new DataGridViewTextBoxColumn();
            btnOpenAppeal = new Button();
            btnClose = new Button();
            lblStatus = new Label();
            grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblHeaderTitle.Location = new System.Drawing.Point(20, 15);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new System.Drawing.Size(437, 31);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "APPEAL SEARCH ENGINE (Chair && Dean)";
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblHeaderSubtitle.Location = new System.Drawing.Point(20, 46);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new System.Drawing.Size(536, 20);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Search submitted student appeals using the Python search tool for Chair and Dean review.";
            // 
            // grpSearch
            // 
            grpSearch.Controls.Add(btnShowAll);
            grpSearch.Controls.Add(btnSearch);
            grpSearch.Controls.Add(txtSearchQuery);
            grpSearch.Controls.Add(lblSearchPrompt);
            grpSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            grpSearch.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            grpSearch.Location = new System.Drawing.Point(20, 75);
            grpSearch.Name = "grpSearch";
            grpSearch.Size = new System.Drawing.Size(730, 95);
            grpSearch.TabIndex = 2;
            grpSearch.TabStop = false;
            grpSearch.Text = "Search Criteria";
            // 
            // btnShowAll
            // 
            btnShowAll.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            btnShowAll.Cursor = Cursors.Hand;
            btnShowAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnShowAll.FlatStyle = FlatStyle.Flat;
            btnShowAll.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnShowAll.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnShowAll.Location = new System.Drawing.Point(620, 48);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new System.Drawing.Size(95, 30);
            btnShowAll.TabIndex = 3;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSearch.ForeColor = System.Drawing.Color.White;
            btnSearch.Location = new System.Drawing.Point(475, 48);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(135, 30);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search (Python)";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearchQuery
            // 
            txtSearchQuery.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            txtSearchQuery.Location = new System.Drawing.Point(15, 49);
            txtSearchQuery.Name = "txtSearchQuery";
            txtSearchQuery.PlaceholderText = "Enter Student ID, Student Name, Course, or Status...";
            txtSearchQuery.Size = new System.Drawing.Size(445, 29);
            txtSearchQuery.TabIndex = 1;
            // 
            // lblSearchPrompt
            // 
            lblSearchPrompt.AutoSize = true;
            lblSearchPrompt.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSearchPrompt.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblSearchPrompt.Location = new System.Drawing.Point(15, 25);
            lblSearchPrompt.Name = "lblSearchPrompt";
            lblSearchPrompt.Size = new System.Drawing.Size(248, 20);
            lblSearchPrompt.TabIndex = 0;
            lblSearchPrompt.Text = "Search by Student ID, Name, Course:";
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.BackgroundColor = System.Drawing.Color.White;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colCourse, colTerm, colStatus, colDate, colFilePath });
            dgvResults.Location = new System.Drawing.Point(20, 180);
            dgvResults.MultiSelect = false;
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersVisible = false;
            dgvResults.RowHeadersWidth = 51;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.Size = new System.Drawing.Size(730, 240);
            dgvResults.TabIndex = 3;
            dgvResults.DoubleClick += dgvResults_DoubleClick;
            // 
            // colId
            // 
            colId.HeaderText = "Student ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Width = 110;
            // 
            // colName
            // 
            colName.HeaderText = "Student Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.Width = 150;
            // 
            // colCourse
            // 
            colCourse.HeaderText = "Course";
            colCourse.MinimumWidth = 6;
            colCourse.Name = "colCourse";
            colCourse.ReadOnly = true;
            colCourse.Width = 150;
            // 
            // colTerm
            // 
            colTerm.HeaderText = "Term";
            colTerm.MinimumWidth = 6;
            colTerm.Name = "colTerm";
            colTerm.ReadOnly = true;
            colTerm.Width = 100;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 105;
            // 
            // colDate
            // 
            colDate.HeaderText = "Submitted";
            colDate.MinimumWidth = 6;
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            colDate.Width = 110;
            // 
            // colFilePath
            // 
            colFilePath.HeaderText = "FilePath";
            colFilePath.Name = "colFilePath";
            colFilePath.ReadOnly = true;
            colFilePath.Visible = false;
            // 
            // btnOpenAppeal
            // 
            btnOpenAppeal.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnOpenAppeal.Cursor = Cursors.Hand;
            btnOpenAppeal.FlatAppearance.BorderSize = 0;
            btnOpenAppeal.FlatStyle = FlatStyle.Flat;
            btnOpenAppeal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnOpenAppeal.ForeColor = System.Drawing.Color.White;
            btnOpenAppeal.Location = new System.Drawing.Point(500, 435);
            btnOpenAppeal.Name = "btnOpenAppeal";
            btnOpenAppeal.Size = new System.Drawing.Size(250, 38);
            btnOpenAppeal.TabIndex = 4;
            btnOpenAppeal.Text = "Open && Review Appeal (Locked)";
            btnOpenAppeal.UseVisualStyleBackColor = false;
            btnOpenAppeal.Click += btnOpenAppeal_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnClose.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnClose.Location = new System.Drawing.Point(20, 435);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(100, 38);
            btnClose.TabIndex = 5;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblStatus.Location = new System.Drawing.Point(135, 445);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(232, 19);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Ready. Click Search or Show All.";
            // 
            // SearchAppealForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            ClientSize = new System.Drawing.Size(770, 490);
            Controls.Add(lblStatus);
            Controls.Add(btnClose);
            Controls.Add(btnOpenAppeal);
            Controls.Add(dgvResults);
            Controls.Add(grpSearch);
            Controls.Add(lblHeaderSubtitle);
            Controls.Add(lblHeaderTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "SearchAppealForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Python Appeal Search (Chair & Dean)";
            Load += SearchAppealForm_Load;
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private GroupBox grpSearch;
        private Label lblSearchPrompt;
        private TextBox txtSearchQuery;
        private Button btnSearch;
        private Button btnShowAll;
        private DataGridView dgvResults;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colCourse;
        private DataGridViewTextBoxColumn colTerm;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colFilePath;
        private Button btnOpenAppeal;
        private Button btnClose;
        private Label lblStatus;
    }
}
