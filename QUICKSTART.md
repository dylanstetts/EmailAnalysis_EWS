# Quick Start Guide

## Setup (First Time)

1. **Configure Azure AD App Registration**
   - Copy `appsettings.template.json` to `appsettings.json`
   - Edit `appsettings.json` and fill in your:
     - Tenant ID
     - Client ID  
     - Client Secret

2. **Build the Application**
   ```powershell
   dotnet build
   ```

3. **Run the Application**
   ```powershell
   dotnet run
   ```

## Usage Workflow

1. **Authenticate**
   - Click "Authenticate" button
   - Wait for "Authentication successful!" message

2. **Search for Folders**
   - Enter target email address (e.g., `user@contoso.com`)
   - Enter folder name to search for (e.g., `Inbox` or `Project`)
   - Click "Search"
   - Select a folder from the results

3. **Load Emails**
   - Set how many emails to load (default: 10)
   - Click "Load Emails"
   - Navigate through emails using pagination controls

4. **Analyze Sentiment**
   - Set number of emails to analyze (default: 10)
   - Click "Analyze Sentiment"
   - View results ranked by friendliness (10 = most friendly)

5. **Export Results**
   - Click "Export Results (JSON)"
   - Choose save location
   - Results saved in JSON format

## Log Files

All HTTP requests and responses are logged to `ews_requests.log` in the application directory.

## Troubleshooting

**"Authentication failed"**
- Check your app registration credentials in `appsettings.json`
- Verify the app has `full_access_as_app` permission with admin consent

**"Cannot find folders"**
- Ensure the email address is correct
- Verify the app has permission to access the mailbox
- Check folder name spelling

**No emails loaded**
- Verify the folder contains emails
- Check the log file for detailed error messages

## Important Notes

**Security**: The `appsettings.json` file contains sensitive credentials. Keep it secure and do not commit to source control.

**Logs**: HTTP logs may contain sensitive email content. Review before sharing.

**Pagination**: Adjust page size (1-100) to view more or fewer emails per page.

**Sentiment Scores**: 
- 10 = Extremely Friendly
- 5 = Neutral  
- 1 = Very Unfriendly
