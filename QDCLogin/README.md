dotnet # QDC Login Test Automation

This project contains automated tests for the QDC (Quick Dry Cleaning) login functionality using SpecFlow, Selenium WebDriver, and NUnit.

## Project Structure

```
QDCTestFrame/
├── Features/
│   ├── Login.feature          # SpecFlow feature file in Gherkin format
│   └── Order.feature          # SpecFlow feature file for order flow
├── StepDefinitions/
│   ├── LoginSteps.cs          # C# step definitions using Selenium
│   └── OrderSteps.cs          # C# step definitions for order flow
├── TestConfiguration.cs       # Test data and environment variable management
├── specflow.json             # SpecFlow configuration
└── QDCTestFrame.csproj       # Project file with dependencies
```

## Prerequisites

- .NET 8.0 SDK
- Chrome browser installed
- ChromeDriver (automatically managed via NuGet package)

## Dependencies

The project uses the following NuGet packages:
- `SpecFlow` (3.9.74) - BDD framework
- `SpecFlow.NUnit` (3.9.74) - NUnit integration
- `Selenium.WebDriver` (4.34.0) - Web automation
- `Selenium.WebDriver.ChromeDriver` (138.0.7204.15700) - Chrome driver
- `NUnit` (4.3.2) - Testing framework
- `DotNetEnv` (2.5.0) - Environment variable management

## Test Scenarios

### Login Module
The login tests cover the following scenarios:

1. **✅ Successful login with valid credentials** (`@positive @smoke`)
2. **🚫 Login with incorrect password** (`@negative`)
3. **🚫 Login with non-existent user** (`@negative`)
4. **🔒 Login with empty fields** (`@validation`)
5. **🔄 Session timeout and re-login** (`@session`)

### Order Module
The order tests cover the following scenarios:

1. **✅ Create a Per Piece Order with Valid Details** (`@positive @smoke`)
   - Login with valid credentials
   - Search for customer by mobile number
   - Create order per pieces
   - Add garment to order
   - Save order and generate invoice

## Configuration

### Environment Variables (.env file)

The project uses a `.env` file to securely store test configuration and credentials. This approach keeps sensitive data out of version control.

#### Setup Steps:

1. **Copy the example file:**
   ```bash
   cp env.example .env
   ```

2. **Edit the .env file** with your actual test credentials:
   ```bash
   # Valid test credentials
   TEST_STORE_EMAIL=your_actual_test_email@example.com
   TEST_STORE_PASSWORD=your_actual_test_password
   TEST_STORE_CODE=your_actual_store_code
   
   # Invalid test data
   INVALID_PASSWORD=wrong_password_for_testing
   FAKE_USER_EMAIL=fake_user@example.com
   
   # Optional: Override URLs if needed
   LOGIN_URL=https://cleankart.quickdrycleaning.com/Login
   DASHBOARD_URL=https://cleankart.quickdrycleaning.com/sub1/App/home?EventClick=True
   
   # Optional: Browser configuration
   BROWSER_TIMEOUT=10
   BROWSER_HEADLESS=false
   
   # Optional: Sleep configuration
   ENABLE_SLEEP=true          # Set to false to disable all sleep calls
   SLEEP_DURATION=2000        # Default sleep duration in milliseconds
   ```

#### Security Notes:
- The `.env` file is automatically ignored by Git (see `.gitignore`)
- Never commit the `.env` file to version control
- Use different credentials for different environments (dev, staging, prod)
- The `env.example` file serves as a template and can be safely committed

### Application URLs and Element IDs

#### Login Module
- **Login URL**: Configurable via `.env` file (default: `https://cleankart.quickdrycleaning.com/Login`)
- **Dashboard URL**: Configurable via `.env` file (default: `https://cleankart.quickdrycleaning.com/sub1/App/home?EventClick=True`)
- **Email Input ID**: `txtUserId`
- **Password Input ID**: `txtPassword`
- **Store Code Input ID**: `txtBranchPin`
- **Login Button ID**: `loginBtn`
- **Error Message Container ID**: `DivContainerInnerStatus`

#### Order Module
- **Customer Dashboard URL**: Configurable via `.env` file (default: `https://cleankart.quickdrycleaning.com/sub1/App/new_admin/CustomerDashboard`)
- **Order Screen URL**: Configurable via `.env` file (default: `https://cleankart.quickdrycleaning.com/sub1/App/Bookings_New/frmbooking`)
- **Booking Screen URL**: Configurable via `.env` file (default: `https://cleankart.quickdrycleaning.com/sub1/App/Bookings_New/frmbooking`)
- **Invoice Screen URL**: Configurable via `.env` file (default: `https://cleankart.quickdrycleaning.com/sub1/App/ThermalPrinter/BookingSlip`)
- **Customer Search Dropdown**: `#drpDefaultCustomerSearch`
- **Customer Search Input**: `#txtCustomer`
- **Create Order Button**: `#lnkDrop`
- **Garment Selector**: `.garment-card`
- **Add to Order Button**: `#achrAddItem`
- **Close Popup Button**: `#btnCancel`
- **Save Order Button**: `#submit`
- **Package Popup**: `#divPkgRchInfo`
- **Skip Button**: `#btnPkgSkip`

## Running Tests

### Using Visual Studio
1. Open the solution in Visual Studio
2. Build the solution
3. Open Test Explorer
4. Run the desired test scenarios

### Using Command Line
```bash
# Navigate to project directory
cd QDCTestFrame

# Run all tests
dotnet test

# Run specific test categories
dotnet test --filter "Category=smoke"
dotnet test --filter "Category=negative"
dotnet test --filter "Category=validation"

# Run specific modules
dotnet test --filter "Category=login"
dotnet test --filter "Category=order"
```

### Using NUnit Console
```bash
nunit3-console.exe QDCTestFrame.dll
```

## Test Execution

### Browser Management
- Tests use ChromeDriver with optimized settings
- Browser is automatically started before each scenario (`[BeforeScenario]`)
- Browser is automatically closed after each scenario (`[AfterScenario]`)
- Chrome options include: maximized window, disabled GPU, no sandbox
- Headless mode can be enabled via `.env` file (`BROWSER_HEADLESS=true`)
- Browser timeout is configurable via `.env` file (`BROWSER_TIMEOUT=10`)

### Wait Strategies
- Explicit waits (10 seconds) for element interactions
- Implicit waits for page navigation
- Configurable sleep timing via environment variables
- Conditional sleep that can be enabled/disabled per environment

### Error Handling
- Graceful handling of missing error elements
- Fallback to page source checking for error messages
- Proper exception handling for element interactions

## Test Data Management

The `TestConfiguration.cs` class provides:
- Default test data constants
- Environment variable integration via `.env` file
- Helper methods for data retrieval
- Secure credential management
- URL and browser configuration management
- Sleep configuration management

## Sleep Configuration

The framework supports configurable sleep timing to control test execution speed:

### Configuration Options
- **ENABLE_SLEEP**: Set to `false` to disable all sleep calls for faster execution
- **SLEEP_DURATION**: Configure default sleep duration in milliseconds

### Usage Examples
```csharp
// Use default sleep duration from configuration
SharedContext.ConditionalSleep();

// Use custom sleep duration
SharedContext.ConditionalSleep(3000);

// Sleep calls are ignored when ENABLE_SLEEP=false
```

### Environment-Specific Settings
- **Development/CI**: `ENABLE_SLEEP=false` for faster execution
- **Debug/Manual**: `ENABLE_SLEEP=true` with longer duration for step-by-step observation
- **Production**: `ENABLE_SLEEP=true` with standard duration for reliability

For detailed information, see [SLEEP_CONFIGURATION.md](SLEEP_CONFIGURATION.md).

## Best Practices

1. **Tagging**: Use appropriate tags (`@positive`, `@negative`, `@smoke`, etc.) for test organization
2. **Data Management**: Use `.env` file for sensitive test data (never commit to version control)
3. **Element Locators**: Use stable element IDs for reliable test execution
4. **Error Handling**: Implement proper exception handling for robust tests
5. **Cleanup**: Ensure proper browser cleanup after each test
6. **Sleep Configuration**: Use conditional sleep for flexible test execution across different environments

## Troubleshooting

### Common Issues

1. **ChromeDriver not found**: Ensure Chrome browser is installed and up to date
2. **Element not found**: Verify element IDs are correct and page is fully loaded
3. **Test data issues**: Check `.env` file configuration or use default test data
4. **Timeout issues**: Adjust wait times in `LoginSteps.cs` if needed

### Debug Mode

To run tests in debug mode:
1. Set breakpoints in `LoginSteps.cs`
2. Run tests in debug mode from Visual Studio
3. Use browser developer tools to inspect elements

## Contributing

When adding new test scenarios:
1. Add the scenario to `Features/Login.feature`
2. Implement corresponding step definitions in `LoginSteps.cs`
3. Update test data in `TestConfiguration.cs` if needed
4. Add appropriate tags for test categorization 