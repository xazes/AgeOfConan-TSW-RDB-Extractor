namespace RdbExt.App;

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
        this.lblRdbRoot = new System.Windows.Forms.Label();
        this.txtRdbRoot = new System.Windows.Forms.TextBox();
        this.btnBrowseRdb = new System.Windows.Forms.Button();
        this.lblOutput = new System.Windows.Forms.Label();
        this.txtOutput = new System.Windows.Forms.TextBox();
        this.btnBrowseOutput = new System.Windows.Forms.Button();
        this.btnStart = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.progressBar = new System.Windows.Forms.ProgressBar();
        this.txtLog = new System.Windows.Forms.TextBox();
        this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
        this.lblParallel = new System.Windows.Forms.Label();
        this.nudParallel = new System.Windows.Forms.NumericUpDown();
        ((System.ComponentModel.ISupportInitialize)(this.nudParallel)).BeginInit();
        this.chkPNG = new System.Windows.Forms.CheckBox();
        this.chkDDS = new System.Windows.Forms.CheckBox();
        this.chkOGG = new System.Windows.Forms.CheckBox();
        this.chkJPEG = new System.Windows.Forms.CheckBox();
        this.chkTIFF = new System.Windows.Forms.CheckBox();
        this.chkXML = new System.Windows.Forms.CheckBox();
        this.chkMPEG = new System.Windows.Forms.CheckBox();
        this.chkLIP = new System.Windows.Forms.CheckBox();
        this.chkFCTX = new System.Windows.Forms.CheckBox();
        this.chkFBX = new System.Windows.Forms.CheckBox();
        this.chkTGA = new System.Windows.Forms.CheckBox();
        this.chkDAT = new System.Windows.Forms.CheckBox();
        this.tlpFormats = new System.Windows.Forms.TableLayoutPanel();
        this.SuspendLayout();
        // 
        // lblRdbRoot
        // 
        this.lblRdbRoot.AutoSize = true;
        this.lblRdbRoot.Location = new System.Drawing.Point(12, 15);
        this.lblRdbRoot.Name = "lblRdbRoot";
        this.lblRdbRoot.Size = new System.Drawing.Size(124, 15);
        this.lblRdbRoot.TabIndex = 0;
        this.lblRdbRoot.Text = "RDB-Verzeichnis (Root)";
        // 
        // txtRdbRoot
        // 
        this.txtRdbRoot.Location = new System.Drawing.Point(12, 33);
        this.txtRdbRoot.Name = "txtRdbRoot";
        this.txtRdbRoot.Size = new System.Drawing.Size(560, 23);
        this.txtRdbRoot.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.txtRdbRoot.TabIndex = 1;
        // 
        // btnBrowseRdb
        // 
        this.btnBrowseRdb.Location = new System.Drawing.Point(578, 33);
        this.btnBrowseRdb.Name = "btnBrowseRdb";
        this.btnBrowseRdb.Size = new System.Drawing.Size(75, 23);
        this.btnBrowseRdb.TabIndex = 2;
        this.btnBrowseRdb.Text = "Durchsuchen";
        this.btnBrowseRdb.UseVisualStyleBackColor = true;
        this.btnBrowseRdb.Click += new System.EventHandler(this.btnBrowseRdb_Click);
        // 
        // lblOutput
        // 
        this.lblOutput.AutoSize = true;
        this.lblOutput.Location = new System.Drawing.Point(12, 69);
        this.lblOutput.Name = "lblOutput";
        this.lblOutput.Size = new System.Drawing.Size(77, 15);
        this.lblOutput.TabIndex = 3;
        this.lblOutput.Text = "Ausgabeordner";
        // 
        // txtOutput
        // 
        this.txtOutput.Location = new System.Drawing.Point(12, 87);
        this.txtOutput.Name = "txtOutput";
        this.txtOutput.Size = new System.Drawing.Size(560, 23);
        this.txtOutput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.txtOutput.TabIndex = 4;
        // 
        // btnBrowseOutput
        // 
        this.btnBrowseOutput.Location = new System.Drawing.Point(578, 87);
        this.btnBrowseOutput.Name = "btnBrowseOutput";
        this.btnBrowseOutput.Size = new System.Drawing.Size(75, 23);
        this.btnBrowseOutput.TabIndex = 5;
        this.btnBrowseOutput.Text = "Durchsuchen";
        this.btnBrowseOutput.UseVisualStyleBackColor = true;
        this.btnBrowseOutput.Click += new System.EventHandler(this.btnBrowseOutput_Click);
        //
        // Format Checkboxes
        //
        this.chkPNG.AutoSize = true; this.chkPNG.Name = "chkPNG"; this.chkPNG.Text = "PNG"; this.chkPNG.Checked = true; this.chkPNG.TabIndex = 12;
        this.chkDDS.AutoSize = true; this.chkDDS.Name = "chkDDS"; this.chkDDS.Text = "DDS"; this.chkDDS.Checked = true; this.chkDDS.TabIndex = 13;
        this.chkOGG.AutoSize = true; this.chkOGG.Name = "chkOGG"; this.chkOGG.Text = "OGG"; this.chkOGG.Checked = true; this.chkOGG.TabIndex = 14;
        this.chkJPEG.AutoSize = true; this.chkJPEG.Name = "chkJPEG"; this.chkJPEG.Text = "JPEG"; this.chkJPEG.Checked = true; this.chkJPEG.TabIndex = 15;
        this.chkTIFF.AutoSize = true; this.chkTIFF.Name = "chkTIFF"; this.chkTIFF.Text = "TIFF"; this.chkTIFF.Checked = true; this.chkTIFF.TabIndex = 16;
        this.chkXML.AutoSize = true; this.chkXML.Name = "chkXML"; this.chkXML.Text = "XML"; this.chkXML.Checked = true; this.chkXML.TabIndex = 17;
        this.chkMPEG.AutoSize = true; this.chkMPEG.Name = "chkMPEG"; this.chkMPEG.Text = "MPEG"; this.chkMPEG.Checked = true; this.chkMPEG.TabIndex = 18;
        this.chkLIP.AutoSize = true; this.chkLIP.Name = "chkLIP"; this.chkLIP.Text = "LIP"; this.chkLIP.Checked = true; this.chkLIP.TabIndex = 19;
        this.chkFCTX.AutoSize = true; this.chkFCTX.Name = "chkFCTX"; this.chkFCTX.Text = "FCTX"; this.chkFCTX.Checked = true; this.chkFCTX.TabIndex = 20;
        this.chkFBX.AutoSize = true; this.chkFBX.Name = "chkFBX"; this.chkFBX.Text = "FBX"; this.chkFBX.Checked = true; this.chkFBX.TabIndex = 21;
        this.chkTGA.AutoSize = true; this.chkTGA.Name = "chkTGA"; this.chkTGA.Text = "TGA"; this.chkTGA.Checked = true; this.chkTGA.TabIndex = 22;
        this.chkDAT.AutoSize = true; this.chkDAT.Name = "chkDAT"; this.chkDAT.Text = "DAT/Unknown"; this.chkDAT.Checked = true; this.chkDAT.TabIndex = 23;

        //
        // tlpFormats
        //
        this.tlpFormats.ColumnCount = 6;
        this.tlpFormats.RowCount = 2;
        this.tlpFormats.ColumnStyles.Clear();
        this.tlpFormats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
        this.tlpFormats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
        this.tlpFormats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
        this.tlpFormats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
        this.tlpFormats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
        this.tlpFormats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
        this.tlpFormats.RowStyles.Clear();
        this.tlpFormats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpFormats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpFormats.Location = new System.Drawing.Point(12, 116);
        this.tlpFormats.Name = "tlpFormats";
        this.tlpFormats.Size = new System.Drawing.Size(641, 50);
        this.tlpFormats.AutoSize = true;
        this.tlpFormats.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.tlpFormats.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        // add checkboxes to grid
        this.tlpFormats.Controls.Add(this.chkPNG, 0, 0);
        this.tlpFormats.Controls.Add(this.chkDDS, 1, 0);
        this.tlpFormats.Controls.Add(this.chkOGG, 2, 0);
        this.tlpFormats.Controls.Add(this.chkJPEG, 3, 0);
        this.tlpFormats.Controls.Add(this.chkTIFF, 4, 0);
        this.tlpFormats.Controls.Add(this.chkXML, 5, 0);
        this.tlpFormats.Controls.Add(this.chkMPEG, 0, 1);
        this.tlpFormats.Controls.Add(this.chkLIP, 1, 1);
        this.tlpFormats.Controls.Add(this.chkFCTX, 2, 1);
        this.tlpFormats.Controls.Add(this.chkTGA, 3, 1);
        this.tlpFormats.Controls.Add(this.chkFBX, 4, 1);
        this.tlpFormats.Controls.Add(this.chkDAT, 5, 1);
        // 
        // btnStart
        // 
        this.btnStart.Location = new System.Drawing.Point(12, 180);
        this.btnStart.Name = "btnStart";
        this.btnStart.Size = new System.Drawing.Size(90, 27);
        this.btnStart.TabIndex = 6;
        this.btnStart.Text = "Start";
        this.btnStart.UseVisualStyleBackColor = true;
        this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
        // 
        // btnCancel
        // 
        this.btnCancel.Location = new System.Drawing.Point(108, 180);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(90, 27);
        this.btnCancel.TabIndex = 7;
        this.btnCancel.Text = "Abbrechen";
        this.btnCancel.UseVisualStyleBackColor = true;
        this.btnCancel.Visible = false;
        this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
        // 
        // progressBar
        // 
        this.progressBar.Location = new System.Drawing.Point(204, 180);
        this.progressBar.Name = "progressBar";
        this.progressBar.Size = new System.Drawing.Size(449, 27);
        this.progressBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.progressBar.TabIndex = 8;
        this.progressBar.Visible = false;
        // 
        // txtLog
        // 
        this.txtLog.Location = new System.Drawing.Point(12, 215);
        this.txtLog.Size = new System.Drawing.Size(641, 223);
        this.txtLog.Name = "txtLog";
        this.txtLog.Multiline = true;
        this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtLog.TabIndex = 11;
        this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        // 
        // 
        this.lblParallel.AutoSize = true;
        this.lblParallel.Location = new System.Drawing.Point(468, 69);
        this.lblParallel.Name = "lblParallel";
        this.lblParallel.Size = new System.Drawing.Size(111, 15);
        this.lblParallel.TabIndex = 9;
        this.lblParallel.Text = "Parallelität (Threads)";
        // 
        // nudParallel
        // 
        this.nudParallel.Location = new System.Drawing.Point(585, 66);
        this.nudParallel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
        this.nudParallel.Maximum = new decimal(new int[] {
            64,
            0,
            0,
            0});
        this.nudParallel.Name = "nudParallel";
        this.nudParallel.Size = new System.Drawing.Size(68, 23);
        this.nudParallel.TabIndex = 10;
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(665, 450);
        this.Controls.Add(this.txtLog);
        this.Controls.Add(this.nudParallel);
        this.Controls.Add(this.lblParallel);
        this.Controls.Add(this.progressBar);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.btnStart);
        this.Controls.Add(this.btnBrowseOutput);
        this.Controls.Add(this.tlpFormats);
        this.Controls.Add(this.txtOutput);
        this.Controls.Add(this.lblOutput);
        this.Controls.Add(this.btnBrowseRdb);
        this.Controls.Add(this.txtRdbRoot);
        this.Controls.Add(this.lblRdbRoot);
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "RDB Extractor";
        ((System.ComponentModel.ISupportInitialize)(this.nudParallel)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblRdbRoot;
    private System.Windows.Forms.TextBox txtRdbRoot;
    private System.Windows.Forms.Button btnBrowseRdb;
    private System.Windows.Forms.Label lblOutput;
    private System.Windows.Forms.TextBox txtOutput;
    private System.Windows.Forms.Button btnBrowseOutput;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.ProgressBar progressBar;
    private System.Windows.Forms.TextBox txtLog;
    private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
    private System.Windows.Forms.Label lblParallel;
    private System.Windows.Forms.NumericUpDown nudParallel;
    private System.Windows.Forms.CheckBox chkPNG;
    private System.Windows.Forms.CheckBox chkDDS;
    private System.Windows.Forms.CheckBox chkOGG;
    private System.Windows.Forms.CheckBox chkJPEG;
    private System.Windows.Forms.CheckBox chkTIFF;
    private System.Windows.Forms.CheckBox chkXML;
    private System.Windows.Forms.CheckBox chkMPEG;
    private System.Windows.Forms.CheckBox chkLIP;
    private System.Windows.Forms.CheckBox chkFCTX;
    private System.Windows.Forms.CheckBox chkTGA;
    private System.Windows.Forms.CheckBox chkDAT;
    private System.Windows.Forms.TableLayoutPanel tlpFormats;
    private System.Windows.Forms.CheckBox chkFBX;
}
