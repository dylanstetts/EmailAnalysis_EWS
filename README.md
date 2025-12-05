# EWS Email Sentiment Analyzer

A .NET 8 Windows Forms application that connects to Microsoft 365 mailboxes using Exchange Web Services (EWS) to retrieve emails from specific folders and perform sentiment analysis on them.

## Features

- **App-Only Authentication**: Authenticate using Azure AD app registration with client credentials
- **Folder Search**: Search for folders by name (contains/partial match)
- **Email Retrieval**: Load emails from selected folders with configurable count
- **Pagination**: Navigate through emails with configurable page size (1-100)
- **Sentiment Analysis**: Rule-based sentiment analysis ranking emails 1-10 (10 = most friendly)
- **Export Results**: Export sentiment analysis results to JSON format
- **HTTP Logging**: All HTTP requests and responses (including headers and body) are logged to a local .log file

## Prerequisites

- .NET 8 SDK or runtime
- Azure AD App Registration with:
  - Application permissions: `full_access_as_app` for Office 365 Exchange Online
  - Client secret configured
- Valid M365 mailbox to access

## Configuration

Edit `appsettings.json` with your Azure AD app registration details:

```json
{
  "AzureAd": {
    "TenantId": "your-tenant-id",
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret"
  },
  "Exchange": {
    "ServiceUrl": "https://outlook.office365.com/EWS/Exchange.asmx"
  },
  "Logging": {
    "LogFilePath": "ews_requests.log"
  }
}
```

**Note**: The client secret is currently stored in plain text. For production use, consider using Azure Key Vault or Windows Credential Manager.

## How to Use

### 1. Build and Run
```powershell
dotnet build
dotnet run
```

### 2. Authenticate
- Click the **Authenticate** button to obtain an access token using the configured app credentials
- Status will show "Authentication successful!" when complete

### 3. Search for Folders
- Enter the **Target Email Address** of the mailbox you want to access
- Enter a **Folder Name** (or partial name) to search for
- Click **Search** to find matching folders
- Select a folder from the list

### 4. Load Emails
- Configure how many emails to load (1-100, default: 10)
- Click **Load Emails** to retrieve messages from the selected folder
- Use pagination controls to navigate through results:
  - Set **Page Size** (1-100, default: 10)
  - Use **Previous** and **Next** buttons to navigate pages

### 5. Analyze Sentiment
- Set the number of emails to analyze (1-100, default: 10)
- Click **Analyze Sentiment** to perform sentiment analysis
- Results are sorted from highest to lowest sentiment score (10 = most friendly, 1 = least friendly)

### 6. Export Results
- Click **Export Results (JSON)** to save the analysis results
- Choose a location and filename
- Results include:
  - Subject
  - From address
  - Received date
  - Sentiment score (1-10)
  - Sentiment description
  - Positive/negative indicators count
  - Body preview (first 200 characters)

## Sentiment Analysis

The application uses a rule-based sentiment analyzer that:

- Analyzes both subject and body content
- Counts positive words (e.g., "excellent", "great", "thanks")
- Counts negative words (e.g., "terrible", "problem", "frustrated")
- Detects intensifiers (e.g., "very happy", "extremely disappointed")
- Considers politeness indicators ("please", "kindly")
- Weighs exclamation marks and question marks

### Sentiment Score Scale
- **10**: Extremely Friendly
- **9**: Very Friendly
- **8**: Friendly
- **7**: Somewhat Friendly
- **6**: Slightly Positive
- **5**: Neutral
- **4**: Slightly Negative
- **3**: Somewhat Unfriendly
- **2**: Unfriendly
- **1**: Very Unfriendly

## Logging

All HTTP requests and responses are logged to `ews_requests.log` (or the path specified in `appsettings.json`).

Log entries include:
- Timestamp
- HTTP method and URL
- Request/response headers
- Request/response body
- Authentication requests (with redacted tokens for security)
- EWS SOAP requests and responses

## Project Structure

```
EWSEmailAnalyzer/
├── Services/
│   ├── AuthenticationService.cs    # Azure AD authentication
│   ├── EWSService.cs               # EWS operations
│   ├── SentimentAnalyzer.cs        # Sentiment analysis logic
│   └── HttpLogger.cs               # HTTP request/response logging
├── Models/
│   └── EmailSentimentResult.cs     # Result data model
├── Form1.cs                         # Main GUI logic
├── Form1.Designer.cs               # GUI designer code
├── Program.cs                      # Application entry point
├── appsettings.json                # Configuration file
└── EWSEmailAnalyzer.csproj         # Project file
```

## Required Azure AD Permissions

Your Azure AD app registration needs:
- API Permissions: Office 365 Exchange Online → Application permissions → `full_access_as_app`
- Admin consent granted for the permission

## Future Enhancements

Future enhancements could include:
- Upgrade to Azure AI Language Service for more accurate sentiment analysis
- Secure credential storage (Azure Key Vault, Windows Credential Manager)
- Additional export formats (CSV, Excel)
- More advanced filtering and search capabilities
- Email content preview in the GUI
- Folder path display to distinguish duplicate folder names
- Support for searching across multiple mailboxes

## Troubleshooting

### Authentication Fails
- Verify your Tenant ID, Client ID, and Client Secret in `appsettings.json`
- Ensure the app registration has the required permissions and admin consent
- Check the log file for detailed error messages

### Cannot Find Folders
- Verify the email address has the correct permissions
- Ensure the folder name is correct (search is case-insensitive and uses "contains")
- Check that the mailbox exists and is accessible
- Note: Multiple folders with the same name may exist in different locations (e.g., Inbox vs Archive)

### EWS Connection Issues
- Ensure the Exchange service URL is correct
- Verify network connectivity
- Check the log file for SOAP request/response details

## Contributing

Contributions are welcome! Please see [CONTRIBUTING.md](CONTRIBUTING.md) for details.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Acknowledgments

- Uses the Microsoft Exchange Web Services (EWS) Managed API
- Authentication via Microsoft Authentication Library (MSAL)
