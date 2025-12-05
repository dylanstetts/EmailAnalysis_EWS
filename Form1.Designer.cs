namespace EWSEmailAnalyzer;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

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
        this.components = new System.ComponentModel.Container();
        
        // Initialize controls
        this.lblEmailAddress = new System.Windows.Forms.Label();
        this.txtEmailAddress = new System.Windows.Forms.TextBox();
        this.lblFolderName = new System.Windows.Forms.Label();
        this.txtFolderName = new System.Windows.Forms.TextBox();
        this.btnAuthenticate = new System.Windows.Forms.Button();
        this.btnSearchFolders = new System.Windows.Forms.Button();
        this.lstFolders = new System.Windows.Forms.ListBox();
        this.btnLoadEmails = new System.Windows.Forms.Button();
        this.lblEmailCount = new System.Windows.Forms.Label();
        this.numEmailCount = new System.Windows.Forms.NumericUpDown();
        this.lstEmails = new System.Windows.Forms.ListBox();
        this.lblPageSize = new System.Windows.Forms.Label();
        this.numPageSize = new System.Windows.Forms.NumericUpDown();
        this.btnPreviousPage = new System.Windows.Forms.Button();
        this.btnNextPage = new System.Windows.Forms.Button();
        this.lblPageInfo = new System.Windows.Forms.Label();
        this.lblAnalyzeCount = new System.Windows.Forms.Label();
        this.numAnalyzeCount = new System.Windows.Forms.NumericUpDown();
        this.btnAnalyzeSentiment = new System.Windows.Forms.Button();
        this.lstSentimentResults = new System.Windows.Forms.ListBox();
        this.btnExport = new System.Windows.Forms.Button();
        this.lblStatus = new System.Windows.Forms.Label();
        this.grpAuth = new System.Windows.Forms.GroupBox();
        this.grpSearch = new System.Windows.Forms.GroupBox();
        this.grpEmails = new System.Windows.Forms.GroupBox();
        this.grpSentiment = new System.Windows.Forms.GroupBox();

        ((System.ComponentModel.ISupportInitialize)(this.numEmailCount)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numPageSize)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numAnalyzeCount)).BeginInit();
        this.grpAuth.SuspendLayout();
        this.grpSearch.SuspendLayout();
        this.grpEmails.SuspendLayout();
        this.grpSentiment.SuspendLayout();
        this.SuspendLayout();

        // 
        // grpAuth
        // 
        this.grpAuth.Controls.Add(this.btnAuthenticate);
        this.grpAuth.Location = new System.Drawing.Point(12, 12);
        this.grpAuth.Name = "grpAuth";
        this.grpAuth.Size = new System.Drawing.Size(1160, 60);
        this.grpAuth.TabIndex = 0;
        this.grpAuth.TabStop = false;
        this.grpAuth.Text = "Authentication";

        // 
        // btnAuthenticate
        // 
        this.btnAuthenticate.Location = new System.Drawing.Point(15, 22);
        this.btnAuthenticate.Name = "btnAuthenticate";
        this.btnAuthenticate.Size = new System.Drawing.Size(150, 25);
        this.btnAuthenticate.TabIndex = 0;
        this.btnAuthenticate.Text = "Authenticate";
        this.btnAuthenticate.UseVisualStyleBackColor = true;

        // 
        // grpSearch
        // 
        this.grpSearch.Controls.Add(this.lblEmailAddress);
        this.grpSearch.Controls.Add(this.txtEmailAddress);
        this.grpSearch.Controls.Add(this.lblFolderName);
        this.grpSearch.Controls.Add(this.txtFolderName);
        this.grpSearch.Controls.Add(this.btnSearchFolders);
        this.grpSearch.Controls.Add(this.lstFolders);
        this.grpSearch.Location = new System.Drawing.Point(12, 78);
        this.grpSearch.Name = "grpSearch";
        this.grpSearch.Size = new System.Drawing.Size(560, 280);
        this.grpSearch.TabIndex = 1;
        this.grpSearch.TabStop = false;
        this.grpSearch.Text = "Folder Search";

        // 
        // lblEmailAddress
        // 
        this.lblEmailAddress.AutoSize = true;
        this.lblEmailAddress.Location = new System.Drawing.Point(15, 25);
        this.lblEmailAddress.Name = "lblEmailAddress";
        this.lblEmailAddress.Size = new System.Drawing.Size(120, 15);
        this.lblEmailAddress.TabIndex = 0;
        this.lblEmailAddress.Text = "Target Email Address:";

        // 
        // txtEmailAddress
        // 
        this.txtEmailAddress.Location = new System.Drawing.Point(140, 22);
        this.txtEmailAddress.Name = "txtEmailAddress";
        this.txtEmailAddress.Size = new System.Drawing.Size(400, 23);
        this.txtEmailAddress.TabIndex = 1;

        // 
        // lblFolderName
        // 
        this.lblFolderName.AutoSize = true;
        this.lblFolderName.Location = new System.Drawing.Point(15, 55);
        this.lblFolderName.Name = "lblFolderName";
        this.lblFolderName.Size = new System.Drawing.Size(76, 15);
        this.lblFolderName.TabIndex = 2;
        this.lblFolderName.Text = "Folder Name:";

        // 
        // txtFolderName
        // 
        this.txtFolderName.Location = new System.Drawing.Point(140, 52);
        this.txtFolderName.Name = "txtFolderName";
        this.txtFolderName.Size = new System.Drawing.Size(300, 23);
        this.txtFolderName.TabIndex = 3;

        // 
        // btnSearchFolders
        // 
        this.btnSearchFolders.Enabled = false;
        this.btnSearchFolders.Location = new System.Drawing.Point(450, 52);
        this.btnSearchFolders.Name = "btnSearchFolders";
        this.btnSearchFolders.Size = new System.Drawing.Size(90, 23);
        this.btnSearchFolders.TabIndex = 4;
        this.btnSearchFolders.Text = "Search";
        this.btnSearchFolders.UseVisualStyleBackColor = true;

        // 
        // lstFolders
        // 
        this.lstFolders.FormattingEnabled = true;
        this.lstFolders.ItemHeight = 15;
        this.lstFolders.Location = new System.Drawing.Point(15, 85);
        this.lstFolders.Name = "lstFolders";
        this.lstFolders.Size = new System.Drawing.Size(525, 184);
        this.lstFolders.TabIndex = 5;

        // 
        // grpEmails
        // 
        this.grpEmails.Controls.Add(this.lblEmailCount);
        this.grpEmails.Controls.Add(this.numEmailCount);
        this.grpEmails.Controls.Add(this.btnLoadEmails);
        this.grpEmails.Controls.Add(this.lstEmails);
        this.grpEmails.Controls.Add(this.lblPageSize);
        this.grpEmails.Controls.Add(this.numPageSize);
        this.grpEmails.Controls.Add(this.btnPreviousPage);
        this.grpEmails.Controls.Add(this.btnNextPage);
        this.grpEmails.Controls.Add(this.lblPageInfo);
        this.grpEmails.Location = new System.Drawing.Point(578, 78);
        this.grpEmails.Name = "grpEmails";
        this.grpEmails.Size = new System.Drawing.Size(594, 280);
        this.grpEmails.TabIndex = 2;
        this.grpEmails.TabStop = false;
        this.grpEmails.Text = "Emails";

        // 
        // lblEmailCount
        // 
        this.lblEmailCount.AutoSize = true;
        this.lblEmailCount.Location = new System.Drawing.Point(15, 25);
        this.lblEmailCount.Name = "lblEmailCount";
        this.lblEmailCount.Size = new System.Drawing.Size(94, 15);
        this.lblEmailCount.TabIndex = 0;
        this.lblEmailCount.Text = "Emails to Load:";

        // 
        // numEmailCount
        // 
        this.numEmailCount.Location = new System.Drawing.Point(115, 22);
        this.numEmailCount.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        this.numEmailCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numEmailCount.Name = "numEmailCount";
        this.numEmailCount.Size = new System.Drawing.Size(70, 23);
        this.numEmailCount.TabIndex = 1;
        this.numEmailCount.Value = new decimal(new int[] { 10, 0, 0, 0 });

        // 
        // btnLoadEmails
        // 
        this.btnLoadEmails.Enabled = false;
        this.btnLoadEmails.Location = new System.Drawing.Point(200, 22);
        this.btnLoadEmails.Name = "btnLoadEmails";
        this.btnLoadEmails.Size = new System.Drawing.Size(100, 23);
        this.btnLoadEmails.TabIndex = 2;
        this.btnLoadEmails.Text = "Load Emails";
        this.btnLoadEmails.UseVisualStyleBackColor = true;

        // 
        // lstEmails
        // 
        this.lstEmails.FormattingEnabled = true;
        this.lstEmails.ItemHeight = 15;
        this.lstEmails.Location = new System.Drawing.Point(15, 52);
        this.lstEmails.Name = "lstEmails";
        this.lstEmails.Size = new System.Drawing.Size(565, 169);
        this.lstEmails.TabIndex = 3;

        // 
        // lblPageSize
        // 
        this.lblPageSize.AutoSize = true;
        this.lblPageSize.Location = new System.Drawing.Point(15, 230);
        this.lblPageSize.Name = "lblPageSize";
        this.lblPageSize.Size = new System.Drawing.Size(60, 15);
        this.lblPageSize.TabIndex = 4;
        this.lblPageSize.Text = "Page Size:";

        // 
        // numPageSize
        // 
        this.numPageSize.Location = new System.Drawing.Point(80, 228);
        this.numPageSize.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        this.numPageSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numPageSize.Name = "numPageSize";
        this.numPageSize.Size = new System.Drawing.Size(70, 23);
        this.numPageSize.TabIndex = 5;
        this.numPageSize.Value = new decimal(new int[] { 10, 0, 0, 0 });

        // 
        // btnPreviousPage
        // 
        this.btnPreviousPage.Enabled = false;
        this.btnPreviousPage.Location = new System.Drawing.Point(160, 228);
        this.btnPreviousPage.Name = "btnPreviousPage";
        this.btnPreviousPage.Size = new System.Drawing.Size(75, 23);
        this.btnPreviousPage.TabIndex = 6;
        this.btnPreviousPage.Text = "< Previous";
        this.btnPreviousPage.UseVisualStyleBackColor = true;

        // 
        // btnNextPage
        // 
        this.btnNextPage.Enabled = false;
        this.btnNextPage.Location = new System.Drawing.Point(240, 228);
        this.btnNextPage.Name = "btnNextPage";
        this.btnNextPage.Size = new System.Drawing.Size(75, 23);
        this.btnNextPage.TabIndex = 7;
        this.btnNextPage.Text = "Next >";
        this.btnNextPage.UseVisualStyleBackColor = true;

        // 
        // lblPageInfo
        // 
        this.lblPageInfo.AutoSize = true;
        this.lblPageInfo.Location = new System.Drawing.Point(325, 232);
        this.lblPageInfo.Name = "lblPageInfo";
        this.lblPageInfo.Size = new System.Drawing.Size(0, 15);
        this.lblPageInfo.TabIndex = 8;

        // 
        // grpSentiment
        // 
        this.grpSentiment.Controls.Add(this.lblAnalyzeCount);
        this.grpSentiment.Controls.Add(this.numAnalyzeCount);
        this.grpSentiment.Controls.Add(this.btnAnalyzeSentiment);
        this.grpSentiment.Controls.Add(this.lstSentimentResults);
        this.grpSentiment.Controls.Add(this.btnExport);
        this.grpSentiment.Location = new System.Drawing.Point(12, 364);
        this.grpSentiment.Name = "grpSentiment";
        this.grpSentiment.Size = new System.Drawing.Size(1160, 240);
        this.grpSentiment.TabIndex = 3;
        this.grpSentiment.TabStop = false;
        this.grpSentiment.Text = "Sentiment Analysis";

        // 
        // lblAnalyzeCount
        // 
        this.lblAnalyzeCount.AutoSize = true;
        this.lblAnalyzeCount.Location = new System.Drawing.Point(15, 25);
        this.lblAnalyzeCount.Name = "lblAnalyzeCount";
        this.lblAnalyzeCount.Size = new System.Drawing.Size(110, 15);
        this.lblAnalyzeCount.TabIndex = 0;
        this.lblAnalyzeCount.Text = "Emails to Analyze:";

        // 
        // numAnalyzeCount
        // 
        this.numAnalyzeCount.Location = new System.Drawing.Point(130, 22);
        this.numAnalyzeCount.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        this.numAnalyzeCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numAnalyzeCount.Name = "numAnalyzeCount";
        this.numAnalyzeCount.Size = new System.Drawing.Size(70, 23);
        this.numAnalyzeCount.TabIndex = 1;
        this.numAnalyzeCount.Value = new decimal(new int[] { 10, 0, 0, 0 });

        // 
        // btnAnalyzeSentiment
        // 
        this.btnAnalyzeSentiment.Enabled = false;
        this.btnAnalyzeSentiment.Location = new System.Drawing.Point(215, 22);
        this.btnAnalyzeSentiment.Name = "btnAnalyzeSentiment";
        this.btnAnalyzeSentiment.Size = new System.Drawing.Size(130, 23);
        this.btnAnalyzeSentiment.TabIndex = 2;
        this.btnAnalyzeSentiment.Text = "Analyze Sentiment";
        this.btnAnalyzeSentiment.UseVisualStyleBackColor = true;

        // 
        // lstSentimentResults
        // 
        this.lstSentimentResults.FormattingEnabled = true;
        this.lstSentimentResults.ItemHeight = 15;
        this.lstSentimentResults.Location = new System.Drawing.Point(15, 52);
        this.lstSentimentResults.Name = "lstSentimentResults";
        this.lstSentimentResults.Size = new System.Drawing.Size(1125, 139);
        this.lstSentimentResults.TabIndex = 3;

        // 
        // btnExport
        // 
        this.btnExport.Enabled = false;
        this.btnExport.Location = new System.Drawing.Point(15, 200);
        this.btnExport.Name = "btnExport";
        this.btnExport.Size = new System.Drawing.Size(150, 25);
        this.btnExport.TabIndex = 4;
        this.btnExport.Text = "Export Results (JSON)";
        this.btnExport.UseVisualStyleBackColor = true;

        // 
        // lblStatus
        // 
        this.lblStatus.AutoSize = true;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblStatus.Location = new System.Drawing.Point(27, 615);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(40, 15);
        this.lblStatus.TabIndex = 4;
        this.lblStatus.Text = "Ready";

        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1184, 641);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.grpSentiment);
        this.Controls.Add(this.grpEmails);
        this.Controls.Add(this.grpSearch);
        this.Controls.Add(this.grpAuth);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "Form1";
        this.Text = "EWS Email Sentiment Analyzer";
        ((System.ComponentModel.ISupportInitialize)(this.numEmailCount)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numPageSize)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numAnalyzeCount)).EndInit();
        this.grpAuth.ResumeLayout(false);
        this.grpSearch.ResumeLayout(false);
        this.grpSearch.PerformLayout();
        this.grpEmails.ResumeLayout(false);
        this.grpEmails.PerformLayout();
        this.grpSentiment.ResumeLayout(false);
        this.grpSentiment.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblEmailAddress;
    private System.Windows.Forms.TextBox txtEmailAddress;
    private System.Windows.Forms.Label lblFolderName;
    private System.Windows.Forms.TextBox txtFolderName;
    private System.Windows.Forms.Button btnAuthenticate;
    private System.Windows.Forms.Button btnSearchFolders;
    private System.Windows.Forms.ListBox lstFolders;
    private System.Windows.Forms.Button btnLoadEmails;
    private System.Windows.Forms.Label lblEmailCount;
    private System.Windows.Forms.NumericUpDown numEmailCount;
    private System.Windows.Forms.ListBox lstEmails;
    private System.Windows.Forms.Label lblPageSize;
    private System.Windows.Forms.NumericUpDown numPageSize;
    private System.Windows.Forms.Button btnPreviousPage;
    private System.Windows.Forms.Button btnNextPage;
    private System.Windows.Forms.Label lblPageInfo;
    private System.Windows.Forms.Label lblAnalyzeCount;
    private System.Windows.Forms.NumericUpDown numAnalyzeCount;
    private System.Windows.Forms.Button btnAnalyzeSentiment;
    private System.Windows.Forms.ListBox lstSentimentResults;
    private System.Windows.Forms.Button btnExport;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.GroupBox grpAuth;
    private System.Windows.Forms.GroupBox grpSearch;
    private System.Windows.Forms.GroupBox grpEmails;
    private System.Windows.Forms.GroupBox grpSentiment;
}
