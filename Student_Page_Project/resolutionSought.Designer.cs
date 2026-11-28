// Explicit aliases to prevent any CS0104 ambiguity
using Font = System.Drawing.Font;
using FontStyle = System.Drawing.FontStyle;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;
using Color = System.Drawing.Color;

namespace Student_Page
{
    partial class resolutionSought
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
            grpResolution = new GroupBox();
            lblResolutionNote = new Label();
            txtResolutionSought = new TextBox();
            grpAttachments = new GroupBox();
            btnBrowseFile = new Button();
            txtAttachedFile = new TextBox();
            lblAttachDesc = new Label();
            grpChecklist = new GroupBox();
            dtpDate = new DateTimePicker();
            lblDate = new Label();
            txtSignature = new TextBox();
            lblSignature = new Label();
            chkFeePaid = new CheckBox();
            chkTruthful = new CheckBox();
            chkOutcomeIdentified = new CheckBox();
            chkResolutionAttempted = new CheckBox();
            btnSubmit = new Button();
            btnSaveDraft = new Button();
            btnClear = new Button();
            btnBack = new Button();
            grpResolution.SuspendLayout();
            grpAttachments.SuspendLayout();
            grpChecklist.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblHeaderTitle.Location = new System.Drawing.Point(25, 18);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new System.Drawing.Size(434, 32);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "RESOLUTION SOUGHT (Page 3 of 3)";
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblHeaderSubtitle.Location = new System.Drawing.Point(25, 50);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new System.Drawing.Size(550, 20);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Specify the outcome you are seeking and complete the final submission checklist.";
            // 
            // lblModeBadge
            // 
            lblModeBadge.AutoSize = true;
            lblModeBadge.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            lblModeBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblModeBadge.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
            lblModeBadge.Location = new System.Drawing.Point(570, 25);
            lblModeBadge.Padding = new Padding(6, 3, 6, 3);
            lblModeBadge.Name = "lblModeBadge";
            lblModeBadge.Size = new System.Drawing.Size(165, 26);
            lblModeBadge.TabIndex = 8;
            lblModeBadge.Text = "MODE: STUDENT ENTRY";
            // 
            // grpResolution
            // 
            grpResolution.Controls.Add(lblResolutionNote);
            grpResolution.Controls.Add(txtResolutionSought);
            grpResolution.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            grpResolution.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            grpResolution.Location = new System.Drawing.Point(25, 78);
            grpResolution.Name = "grpResolution";
            grpResolution.Size = new System.Drawing.Size(710, 160);
            grpResolution.TabIndex = 2;
            grpResolution.TabStop = false;
            grpResolution.Text = "1. RESOLUTION BEING SOUGHT";
            // 
            // lblResolutionNote
            // 
            lblResolutionNote.AutoSize = true;
            lblResolutionNote.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            lblResolutionNote.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblResolutionNote.Location = new System.Drawing.Point(15, 25);
            lblResolutionNote.Name = "lblResolutionNote";
            lblResolutionNote.Size = new System.Drawing.Size(597, 19);
            lblResolutionNote.TabIndex = 0;
            lblResolutionNote.Text = "Possible resolutions: impartial re-grading, extension of deadlines, alternative assessments, etc.";
            // 
            // txtResolutionSought
            // 
            txtResolutionSought.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            txtResolutionSought.Location = new System.Drawing.Point(15, 48);
            txtResolutionSought.Multiline = true;
            txtResolutionSought.Name = "txtResolutionSought";
            txtResolutionSought.PlaceholderText = "Describe clearly the specific resolution or remedy you are requesting from the Appeal Committee...";
            txtResolutionSought.ScrollBars = ScrollBars.Vertical;
            txtResolutionSought.Size = new System.Drawing.Size(675, 98);
            txtResolutionSought.TabIndex = 1;
            // 
            // grpAttachments
            // 
            grpAttachments.Controls.Add(btnBrowseFile);
            grpAttachments.Controls.Add(txtAttachedFile);
            grpAttachments.Controls.Add(lblAttachDesc);
            grpAttachments.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            grpAttachments.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            grpAttachments.Location = new System.Drawing.Point(25, 248);
            grpAttachments.Name = "grpAttachments";
            grpAttachments.Size = new System.Drawing.Size(710, 95);
            grpAttachments.TabIndex = 3;
            grpAttachments.TabStop = false;
            grpAttachments.Text = "2. SUPPORTING DOCUMENTATION";
            // 
            // btnBrowseFile
            // 
            btnBrowseFile.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            btnBrowseFile.Cursor = Cursors.Hand;
            btnBrowseFile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnBrowseFile.FlatStyle = FlatStyle.Flat;
            btnBrowseFile.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnBrowseFile.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnBrowseFile.Location = new System.Drawing.Point(555, 48);
            btnBrowseFile.Name = "btnBrowseFile";
            btnBrowseFile.Size = new System.Drawing.Size(135, 30);
            btnBrowseFile.TabIndex = 2;
            btnBrowseFile.Text = "Attach File...";
            btnBrowseFile.UseVisualStyleBackColor = false;
            btnBrowseFile.Click += btnBrowseFile_Click;
            // 
            // txtAttachedFile
            // 
            txtAttachedFile.BackColor = System.Drawing.Color.White;
            txtAttachedFile.Font = new System.Drawing.Font("Segoe UI", 9F);
            txtAttachedFile.Location = new System.Drawing.Point(15, 49);
            txtAttachedFile.Name = "txtAttachedFile";
            txtAttachedFile.PlaceholderText = "No file attached (optional: course outline, graded work, emails)...";
            txtAttachedFile.ReadOnly = true;
            txtAttachedFile.Size = new System.Drawing.Size(530, 27);
            txtAttachedFile.TabIndex = 1;
            // 
            // lblAttachDesc
            // 
            lblAttachDesc.AutoSize = true;
            lblAttachDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblAttachDesc.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblAttachDesc.Location = new System.Drawing.Point(15, 25);
            lblAttachDesc.Name = "lblAttachDesc";
            lblAttachDesc.Size = new System.Drawing.Size(434, 19);
            lblAttachDesc.TabIndex = 0;
            lblAttachDesc.Text = "Select any supporting PDF/documents to attach to your appeal submission:";
            // 
            // grpChecklist
            // 
            grpChecklist.Controls.Add(dtpDate);
            grpChecklist.Controls.Add(lblDate);
            grpChecklist.Controls.Add(txtSignature);
            grpChecklist.Controls.Add(lblSignature);
            grpChecklist.Controls.Add(chkFeePaid);
            grpChecklist.Controls.Add(chkTruthful);
            grpChecklist.Controls.Add(chkOutcomeIdentified);
            grpChecklist.Controls.Add(chkResolutionAttempted);
            grpChecklist.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            grpChecklist.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            grpChecklist.Location = new System.Drawing.Point(25, 353);
            grpChecklist.Name = "grpChecklist";
            grpChecklist.Size = new System.Drawing.Size(710, 235);
            grpChecklist.TabIndex = 4;
            grpChecklist.TabStop = false;
            grpChecklist.Text = "3. SUBMISSION CHECKLIST & SIGNATURE";
            // 
            // dtpDate
            // 
            dtpDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new System.Drawing.Point(430, 185);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new System.Drawing.Size(260, 27);
            dtpDate.TabIndex = 7;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblDate.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblDate.Location = new System.Drawing.Point(430, 162);
            lblDate.Name = "lblDate";
            lblDate.Size = new System.Drawing.Size(115, 20);
            lblDate.TabIndex = 6;
            lblDate.Text = "Date Submitted:";
            // 
            // txtSignature
            // 
            txtSignature.Font = new System.Drawing.Font("Segoe UI", 9F);
            txtSignature.Location = new System.Drawing.Point(15, 185);
            txtSignature.Name = "txtSignature";
            txtSignature.PlaceholderText = "Type full name to digitally sign";
            txtSignature.Size = new System.Drawing.Size(380, 27);
            txtSignature.TabIndex = 5;
            // 
            // lblSignature
            // 
            lblSignature.AutoSize = true;
            lblSignature.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSignature.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblSignature.Location = new System.Drawing.Point(15, 162);
            lblSignature.Name = "lblSignature";
            lblSignature.Size = new System.Drawing.Size(207, 20);
            lblSignature.TabIndex = 4;
            lblSignature.Text = "Applicant Digital Signature: *";
            // 
            // chkFeePaid
            // 
            chkFeePaid.AutoSize = true;
            chkFeePaid.Font = new System.Drawing.Font("Segoe UI", 9F);
            chkFeePaid.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            chkFeePaid.Location = new System.Drawing.Point(15, 118);
            chkFeePaid.Name = "chkFeePaid";
            chkFeePaid.Size = new System.Drawing.Size(185, 24);
            chkFeePaid.TabIndex = 3;
            chkFeePaid.Text = "I have paid the appeal fee.";
            chkFeePaid.UseVisualStyleBackColor = true;
            // 
            // chkTruthful
            // 
            chkTruthful.AutoSize = true;
            chkTruthful.Font = new System.Drawing.Font("Segoe UI", 9F);
            chkTruthful.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            chkTruthful.Location = new System.Drawing.Point(15, 90);
            chkTruthful.Name = "chkTruthful";
            chkTruthful.Size = new System.Drawing.Size(437, 24);
            chkTruthful.TabIndex = 2;
            chkTruthful.Text = "I confirm that all information provided is truthful and accurate. *";
            chkTruthful.UseVisualStyleBackColor = true;
            // 
            // chkOutcomeIdentified
            // 
            chkOutcomeIdentified.AutoSize = true;
            chkOutcomeIdentified.Font = new System.Drawing.Font("Segoe UI", 9F);
            chkOutcomeIdentified.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            chkOutcomeIdentified.Location = new System.Drawing.Point(15, 62);
            chkOutcomeIdentified.Name = "chkOutcomeIdentified";
            chkOutcomeIdentified.Size = new System.Drawing.Size(329, 24);
            chkOutcomeIdentified.TabIndex = 1;
            chkOutcomeIdentified.Text = "I have clearly identified the outcome I am seeking.";
            chkOutcomeIdentified.UseVisualStyleBackColor = true;
            // 
            // chkResolutionAttempted
            // 
            chkResolutionAttempted.AutoSize = true;
            chkResolutionAttempted.Font = new System.Drawing.Font("Segoe UI", 9F);
            chkResolutionAttempted.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            chkResolutionAttempted.Location = new System.Drawing.Point(15, 34);
            chkResolutionAttempted.Name = "chkResolutionAttempted";
            chkResolutionAttempted.Size = new System.Drawing.Size(462, 24);
            chkResolutionAttempted.TabIndex = 0;
            chkResolutionAttempted.Text = "I have attempted prior resolution with Instructor, Chair, and Dean. *";
            chkResolutionAttempted.UseVisualStyleBackColor = true;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnSubmit.ForeColor = System.Drawing.Color.White;
            btnSubmit.Location = new System.Drawing.Point(555, 600);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new System.Drawing.Size(180, 38);
            btnSubmit.TabIndex = 5;
            btnSubmit.Text = "Final Submit Appeal";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnSaveDraft
            // 
            btnSaveDraft.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            btnSaveDraft.Cursor = Cursors.Hand;
            btnSaveDraft.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnSaveDraft.FlatStyle = FlatStyle.Flat;
            btnSaveDraft.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnSaveDraft.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnSaveDraft.Location = new System.Drawing.Point(145, 600);
            btnSaveDraft.Name = "btnSaveDraft";
            btnSaveDraft.Size = new System.Drawing.Size(120, 38);
            btnSaveDraft.TabIndex = 6;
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
            btnClear.Location = new System.Drawing.Point(445, 600);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(100, 38);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnBack.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnBack.Location = new System.Drawing.Point(25, 600);
            btnBack.Name = "btnBack";
            btnBack.Size = new System.Drawing.Size(110, 38);
            btnBack.TabIndex = 8;
            btnBack.Text = "< Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // resolutionSought
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            ClientSize = new System.Drawing.Size(760, 655);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnSaveDraft);
            Controls.Add(btnSubmit);
            Controls.Add(grpChecklist);
            Controls.Add(grpAttachments);
            Controls.Add(grpResolution);
            Controls.Add(lblModeBadge);
            Controls.Add(lblHeaderSubtitle);
            Controls.Add(lblHeaderTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "resolutionSought";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Resolution Sought (Page 3 of 3)";
            Load += resolutionSought_Load;
            grpResolution.ResumeLayout(false);
            grpResolution.PerformLayout();
            grpAttachments.ResumeLayout(false);
            grpAttachments.PerformLayout();
            grpChecklist.ResumeLayout(false);
            grpChecklist.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // Variable declarations below #endregion to prevent CS0103
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private Label lblModeBadge;
        private GroupBox grpResolution;
        private Label lblResolutionNote;
        private TextBox txtResolutionSought;
        private GroupBox grpAttachments;
        private Label lblAttachDesc;
        private TextBox txtAttachedFile;
        private Button btnBrowseFile;
        private GroupBox grpChecklist;
        private CheckBox chkResolutionAttempted;
        private CheckBox chkOutcomeIdentified;
        private CheckBox chkTruthful;
        private CheckBox chkFeePaid;
        private Label lblSignature;
        private TextBox txtSignature;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Button btnSubmit;
        private Button btnSaveDraft;
        private Button btnClear;
        private Button btnBack;
    }
}
