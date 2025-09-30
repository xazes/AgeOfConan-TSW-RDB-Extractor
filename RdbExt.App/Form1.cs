using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using RdbExt.Core;

namespace RdbExt.App;

public partial class Form1 : Form
{
    private readonly RdbIndexService _indexService = new();
    private readonly RdbDataExtractor _extractor = new();
    private CancellationTokenSource? _cts;

    public Form1()
    {
        InitializeComponent();
        txtOutput.Text = "";
        try
        {
            var cores = Math.Max(1, Environment.ProcessorCount);
            if (cores <= (int)nudParallel.Maximum) nudParallel.Value = cores;
            else nudParallel.Value = nudParallel.Maximum;
        }
        catch { /* ignore if designer not ready */ }
    }

    private void btnBrowseRdb_Click(object sender, EventArgs e)
    {
        if (folderBrowserDialog1.ShowDialog(this) == DialogResult.OK)
        {
            txtRdbRoot.Text = folderBrowserDialog1.SelectedPath;
        }
    }

    private void btnBrowseOutput_Click(object sender, EventArgs e)
    {
        if (folderBrowserDialog1.ShowDialog(this) == DialogResult.OK)
        {
            txtOutput.Text = folderBrowserDialog1.SelectedPath;
        }
    }

    private async void btnStart_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtRdbRoot.Text) || string.IsNullOrWhiteSpace(txtOutput.Text))
        {
            return;
        }

        _cts = new CancellationTokenSource();
        ToggleBusy(true);
        btnCancel.Visible = true;

        txtLog.Clear();

        try
        {
            AppendLog($"Lade Index: {txtRdbRoot.Text}\\le.idx\r\n");
            var (header, records) = await _indexService.LoadIndexAsync(txtRdbRoot.Text);
            AppendLog($"Version: {header.Version}, Records: {header.RecordCount}\r\n");

            var progress = new Progress<string>(msg => AppendLog(msg + "\r\n"));
            int par = (int)Math.Max(1, nudParallel.Value);
            var opts = new ExtractionOptions
            {
                OutputDir = txtOutput.Text,
                IncludePNG = chkPNG.Checked,
                IncludeDDS = chkDDS.Checked,
                IncludeOGG = chkOGG.Checked,
                IncludeJPEG = chkJPEG.Checked,
                IncludeTIFF = chkTIFF.Checked,
                IncludeXML = chkXML.Checked,
                IncludeMPEG = chkMPEG.Checked,
                IncludeLIP = chkLIP.Checked,
                IncludeFCTX = chkFCTX.Checked,
                IncludeFBX = chkFBX.Checked,
                IncludeTGA = chkTGA.Checked,
                IncludeDAT = chkDAT.Checked,
            };
            await _extractor.ExtractAllAsync(txtRdbRoot.Text, txtOutput.Text, header, records, opts, progress, _cts.Token, par);

            AppendLog("Fertig.\r\n");
        }
        catch (Exception ex)
        {
            AppendLog("Fehler: " + ex.Message + "\r\n");
            MessageBox.Show(this, ex.ToString(), "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            ToggleBusy(false);
            btnCancel.Visible = false;
            _cts = null;
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        _cts?.Cancel();
    }

    private void ToggleBusy(bool busy)
    {
        progressBar.Visible = busy;
        btnStart.Enabled = !busy;
        btnBrowseRdb.Enabled = !busy;
        btnBrowseOutput.Enabled = !busy;
        txtRdbRoot.Enabled = !busy;
        txtOutput.Enabled = !busy;
    }

    private void AppendLog(string text)
    {
        txtLog.AppendText(text);
    }
}
