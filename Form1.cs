using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using EWSEmailAnalyzer.Services;
using EWSEmailAnalyzer.Models;
using Microsoft.Exchange.WebServices.Data;
using Newtonsoft.Json;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace EWSEmailAnalyzer
{
    public partial class Form1 : Form
    {
        private AuthenticationService? _authService;
        private EWSService? _ewsService;
        private SentimentAnalyzer? _sentimentAnalyzer;
        private HttpLogger? _logger;
        private IConfiguration? _configuration;

        private List<Folder> _foundFolders = new List<Folder>();
        private List<EmailMessage> _currentEmails = new List<EmailMessage>();
        private List<EmailSentimentResult> _sentimentResults = new List<EmailSentimentResult>();
        private int _currentPage = 0;
        private int _pageSize = 10;

        public Form1()
        {
            InitializeComponent();
            InitializeServices();
            SetupEventHandlers();
        }

        private void InitializeServices()
        {
            // Load configuration
            _configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Initialize logger
            var logFilePath = _configuration["Logging:LogFilePath"] ?? "ews_requests.log";
            _logger = new HttpLogger(logFilePath);

            // Initialize services
            var tenantId = _configuration["AzureAd:TenantId"] ?? "";
            var clientId = _configuration["AzureAd:ClientId"] ?? "";
            var clientSecret = _configuration["AzureAd:ClientSecret"] ?? "";

            _authService = new AuthenticationService(tenantId, clientId, clientSecret, _logger);
            _ewsService = new EWSService(_logger);
            _sentimentAnalyzer = new SentimentAnalyzer();

            _foundFolders = new List<Folder>();
            _currentEmails = new List<EmailMessage>();
            _sentimentResults = new List<EmailSentimentResult>();
        }

        private void SetupEventHandlers()
        {
            btnAuthenticate.Click += BtnAuthenticate_Click;
            btnSearchFolders.Click += BtnSearchFolders_Click;
            btnLoadEmails.Click += BtnLoadEmails_Click;
            btnAnalyzeSentiment.Click += BtnAnalyzeSentiment_Click;
            btnExport.Click += BtnExport_Click;
            btnPreviousPage.Click += BtnPreviousPage_Click;
            btnNextPage.Click += BtnNextPage_Click;
            numPageSize.ValueChanged += NumPageSize_ValueChanged;
        }

        private async void BtnAuthenticate_Click(object? sender, EventArgs e)
        {
            try
            {
                btnAuthenticate.Enabled = false;
                lblStatus.Text = "Authenticating...";
                Application.DoEvents();

                await _authService!.GetAccessTokenAsync();

                lblStatus.Text = "Authentication successful!";
                lblStatus.ForeColor = System.Drawing.Color.Green;
                btnSearchFolders.Enabled = true;
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Authentication failed: {ex.Message}";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show($"Authentication failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAuthenticate.Enabled = true;
            }
        }

        private async void BtnSearchFolders_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmailAddress.Text))
            {
                MessageBox.Show("Please enter a target email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFolderName.Text))
            {
                MessageBox.Show("Please enter a folder name to search for.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnSearchFolders.Enabled = false;
                lblStatus.Text = "Searching for folders...";
                Application.DoEvents();

                var serviceUrl = _configuration!["Exchange:ServiceUrl"] ?? "https://outlook.office365.com/EWS/Exchange.asmx";
                var accessToken = _authService!.GetCachedToken();
                
                _ewsService!.Initialize(accessToken, serviceUrl, txtEmailAddress.Text.Trim());

                _foundFolders = await _ewsService!.FindFoldersByNameAsync(txtFolderName.Text.Trim());

                lstFolders.Items.Clear();
                foreach (var folder in _foundFolders)
                {
                    lstFolders.Items.Add($"{folder.DisplayName} (ID: {folder.Id.UniqueId.Substring(0, 20)}...)");
                }

                lblStatus.Text = $"Found {_foundFolders.Count} folder(s)";
                lblStatus.ForeColor = System.Drawing.Color.Green;

                if (_foundFolders.Count > 0)
                {
                    btnLoadEmails.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Search failed: {ex.Message}";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show($"Folder search failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSearchFolders.Enabled = true;
            }
        }

        private async void BtnLoadEmails_Click(object? sender, EventArgs e)
        {
            if (lstFolders.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a folder first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnLoadEmails.Enabled = false;
                lblStatus.Text = "Loading emails...";
                Application.DoEvents();

                var selectedFolder = _foundFolders[lstFolders.SelectedIndex];
                int emailCount = (int)numEmailCount.Value;

                _currentEmails = await _ewsService!.GetEmailsFromFolderAsync(selectedFolder.Id, emailCount);

                _currentPage = 0;
                DisplayCurrentPage();

                lblStatus.Text = $"Loaded {_currentEmails.Count} email(s)";
                lblStatus.ForeColor = System.Drawing.Color.Green;

                btnAnalyzeSentiment.Enabled = true;
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Load failed: {ex.Message}";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show($"Failed to load emails: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLoadEmails.Enabled = true;
            }
        }

        private void DisplayCurrentPage()
        {
            lstEmails.Items.Clear();
            
            int startIndex = _currentPage * _pageSize;
            int endIndex = Math.Min(startIndex + _pageSize, _currentEmails.Count);

            for (int i = startIndex; i < endIndex; i++)
            {
                var email = _currentEmails[i];
                lstEmails.Items.Add($"{email.DateTimeReceived:yyyy-MM-dd HH:mm} - {email.Subject}");
            }

            lblPageInfo.Text = $"Page {_currentPage + 1} of {Math.Ceiling((double)_currentEmails.Count / _pageSize)} (Showing {startIndex + 1}-{endIndex} of {_currentEmails.Count})";

            btnPreviousPage.Enabled = _currentPage > 0;
            btnNextPage.Enabled = endIndex < _currentEmails.Count;
        }

        private async void BtnAnalyzeSentiment_Click(object? sender, EventArgs e)
        {
            try
            {
                btnAnalyzeSentiment.Enabled = false;
                lblStatus.Text = "Analyzing sentiment...";
                Application.DoEvents();

                int analyzeCount = (int)numAnalyzeCount.Value;
                var emailsToAnalyze = _currentEmails.Take(analyzeCount).ToList();

                _sentimentResults.Clear();

                foreach (var email in emailsToAnalyze)
                {
                    var bodyText = email.Body?.Text ?? "";
                    var subject = email.Subject ?? "";
                    
                    var sentiment = _sentimentAnalyzer!.AnalyzeSentiment(subject, bodyText);

                    _sentimentResults.Add(new EmailSentimentResult
                    {
                        Subject = subject,
                        From = email.From?.Address ?? "Unknown",
                        ReceivedDate = email.DateTimeReceived,
                        SentimentScore = sentiment.Score,
                        SentimentDescription = sentiment.Description,
                        PositiveIndicators = sentiment.PositiveIndicators,
                        NegativeIndicators = sentiment.NegativeIndicators,
                        BodyPreview = bodyText.Length > 200 ? bodyText.Substring(0, 200) + "..." : bodyText
                    });
                }

                // Sort by sentiment score (highest to lowest)
                _sentimentResults = _sentimentResults.OrderByDescending(r => r.SentimentScore).ToList();

                // Display results
                lstSentimentResults.Items.Clear();
                foreach (var result in _sentimentResults)
                {
                    lstSentimentResults.Items.Add($"[Score: {result.SentimentScore}/10] {result.Subject} - {result.SentimentDescription}");
                }

                lblStatus.Text = $"Analyzed {_sentimentResults.Count} email(s)";
                lblStatus.ForeColor = System.Drawing.Color.Green;

                btnExport.Enabled = true;
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Analysis failed: {ex.Message}";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show($"Sentiment analysis failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAnalyzeSentiment.Enabled = true;
            }
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "JSON files (*.json)|*.json",
                    DefaultExt = "json",
                    FileName = $"sentiment_results_{DateTime.Now:yyyyMMdd_HHmmss}.json"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    var json = JsonConvert.SerializeObject(_sentimentResults, Formatting.Indented);
                    File.WriteAllText(saveDialog.FileName, json);

                    lblStatus.Text = $"Results exported to {saveDialog.FileName}";
                    lblStatus.ForeColor = System.Drawing.Color.Green;
                    MessageBox.Show($"Results successfully exported to:\n{saveDialog.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Export failed: {ex.Message}";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPreviousPage_Click(object? sender, EventArgs e)
        {
            if (_currentPage > 0)
            {
                _currentPage--;
                DisplayCurrentPage();
            }
        }

        private void BtnNextPage_Click(object? sender, EventArgs e)
        {
            int maxPage = (int)Math.Ceiling((double)_currentEmails.Count / _pageSize) - 1;
            if (_currentPage < maxPage)
            {
                _currentPage++;
                DisplayCurrentPage();
            }
        }

        private void NumPageSize_ValueChanged(object? sender, EventArgs e)
        {
            _pageSize = (int)numPageSize.Value;
            _currentPage = 0;
            if (_currentEmails.Count > 0)
            {
                DisplayCurrentPage();
            }
        }
    }
}
