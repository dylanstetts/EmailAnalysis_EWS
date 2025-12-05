using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Exchange.WebServices.Data;
using System.Threading.Tasks;

namespace EWSEmailAnalyzer.Services
{
    public class EWSService
    {
        private readonly HttpLogger _logger;
        private ExchangeService? _service;

        public EWSService(HttpLogger logger)
        {
            _logger = logger;
        }

        public void Initialize(string accessToken, string serviceUrl, string emailAddress)
        {
            _service = new ExchangeService(ExchangeVersion.Exchange2013_SP1)
            {
                Url = new Uri(serviceUrl),
                Credentials = new OAuthCredentials(accessToken),
                ImpersonatedUserId = new ImpersonatedUserId(ConnectingIdType.SmtpAddress, emailAddress),
                TraceEnabled = true,
                TraceFlags = TraceFlags.All
            };

            // Hook into EWS tracing to log requests/responses
            _service.TraceListener = new EWSTraceListener(_logger);
        }

        public async System.Threading.Tasks.Task<List<Folder>> FindFoldersByNameAsync(string folderNameContains)
        {
            try
            {
                var folders = new List<Folder>();
                
                // Search in root folders
                var folderView = new FolderView(100);
                folderView.PropertySet = new PropertySet(BasePropertySet.FirstClassProperties);
                folderView.Traversal = FolderTraversal.Deep;

                var searchFilter = new SearchFilter.ContainsSubstring(FolderSchema.DisplayName, folderNameContains);
                
                var findResults = await System.Threading.Tasks.Task.Run(() => _service!.FindFolders(WellKnownFolderName.MsgFolderRoot, searchFilter, folderView));
                
                folders.AddRange(findResults.Folders);

                return folders;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FindFolders failed: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }

        public async System.Threading.Tasks.Task<List<EmailMessage>> GetEmailsFromFolderAsync(FolderId folderId, int count)
        {
            try
            {
                var emails = new List<EmailMessage>();
                var itemView = new ItemView(count);
                itemView.PropertySet = new PropertySet(
                    BasePropertySet.FirstClassProperties,
                    ItemSchema.Subject,
                    ItemSchema.DateTimeReceived,
                    EmailMessageSchema.From,
                    EmailMessageSchema.Sender
                );

                var findResults = await System.Threading.Tasks.Task.Run(() => _service!.FindItems(folderId, itemView));

                foreach (var item in findResults.Items)
                {
                    if (item is EmailMessage email)
                    {
                        // Load the body
                        await System.Threading.Tasks.Task.Run(() => email.Load(new PropertySet(ItemSchema.Subject, ItemSchema.Body, ItemSchema.DateTimeReceived, EmailMessageSchema.From)));
                        emails.Add(email);
                    }
                }

                return emails;
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetEmails failed: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }
    }

    // Custom trace listener to log EWS requests/responses
    public class EWSTraceListener : ITraceListener
    {
        private readonly HttpLogger _logger;

        public EWSTraceListener(HttpLogger logger)
        {
            _logger = logger;
        }

        public void Trace(string traceType, string traceMessage)
        {
            if (traceType == "EwsRequest")
            {
                _logger.LogRequest("POST", "EWS SOAP Request", "Content-Type: text/xml", traceMessage);
            }
            else if (traceType == "EwsResponse")
            {
                _logger.LogResponse(200, "Content-Type: text/xml", traceMessage);
            }
        }
    }
}
