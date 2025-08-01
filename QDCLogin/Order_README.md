# Order Creation Test Automation

This document describes the automated test scenarios for the Order Creation module in the QDC (Quick Dry Cleaning) application.

## Overview

The Order Creation module includes two main test scenarios:
1. **Per Piece Order Creation** - Creating orders where items are charged per piece
2. **Per Weight Order Creation** - Creating orders where items are charged by weight

## Test Scenarios

### Scenario 1: Create a Per Piece Order with Valid Details
- **Tags**: `@positive`, `@smoke`, `@per_piece`
- **Flow**: Login → Customer Search → Create Per Piece Order → Add Garments → Save Order → Generate Invoice

### Scenario 2: Create a Per Weight Order with Valid Details  
- **Tags**: `@positive`, `@smoke`, `@per_weight`
- **Flow**: Login → Customer Search → Create Per Weight Order → Add Garments → Checkout → Save Order → Generate Invoice

## Files Created

### 1. Features/Order.feature
- Gherkin format feature file with Background and two scenarios
- Uses environment variables for credentials
- Includes proper tagging for test organization

### 2. StepDefinitions/OrderSteps.cs
- C# step definitions using Selenium WebDriver
- ChromeDriver implementation with NUnit assertions
- Browser lifecycle management with `[BeforeScenario]` and `[AfterScenario]`
- Environment variable integration for secure credential handling

## Configuration

### Environment Variables Required
Set the following environment variables in your `.env` file:

```env
# Test Credentials
TEST_STORE_EMAIL=your_test_email
TEST_STORE_PASSWORD=your_test_password  
TEST_STORE_CODE=your_store_code

# Application URLs
LOGIN_URL=https://cleankart.quickdrycleaning.com/Login
DASHBOARD_URL=https://cleankart.quickdrycleaning.com/sub1/App/home?EventClick=True
CUSTOMER_DASHBOARD_URL=https://cleankart.quickdrycleaning.com/sub1/App/new_admin/CustomerDashboard
ORDER_SCREEN_URL=https://cleankart.quickdrycleaning.com/sub1/App/Bookings_New/frmbooking
BOOKING_SCREEN_URL=https://cleankart.quickdrycleaning.com/sub1/App/Bookings_New/frmbooking
INVOICE_SCREEN_URL=https://cleankart.quickdrycleaning.com/sub1/App/ThermalPrinter/BookingSlip
PER_WEIGHT_BOOKING_SCREEN_URL=https://cleankart.quickdrycleaning.com/sub1/App/Bookings_New/LaundryBooking
GARMENT_SCREEN_URL=https://cleankart.quickdrycleaning.com/sub1/App/Bookings_New/LaundryBooking

# Browser Configuration
BROWSER_TIMEOUT=10
BROWSER_HEADLESS=false
```

## Element Selectors Used

### Login Elements
- Email Input: `#txtUserId`
- Password Input: `#txtPassword`  
- Store Code Input: `#txtBranchPin`
- Login Button: `#loginBtn`

### Customer Search Elements
- Search Dropdown: `#drpDefaultCustomerSearch`
- Mobile Option: `value="Mobile"`
- Customer Search Input: `#txtCustomer`
- First Search Result: `.searchList li:first-child`

### Order Creation Elements
- Create Order Per Pieces Button: `#lnkDrop`
- Create Order Per Weight Button: `#lnkLaundry`
- Garment Card: `.garment-card`
- Add to Order Button: `#achrAddItem`
- Close Button: `#btnCancel`
- Save Order Button: `#submit`
- Continue Button: `#btnPopUpAddGarment`
- Checkout Button: `#btnCreateOrder`
- Per Weight Save Order Button: `#btnCreateBooking`

### Package and Invoice Elements
- Package Popup: `#divPkgRchInfo`
- Skip Button: `#btnPkgSkip`

## Running the Tests

### Run All Order Tests
```bash
dotnet test --filter "Category=order"
```

### Run Specific Scenarios
```bash
# Run Per Piece Order tests
dotnet test --filter "Category=per_piece"

# Run Per Weight Order tests  
dotnet test --filter "Category=per_weight"
```

### Run Smoke Tests
```bash
dotnet test --filter "Category=smoke"
```

## Test Data

The tests use the following test data:
- **Customer Mobile Number**: `9810755331` (hardcoded in scenarios)
- **Credentials**: Loaded from environment variables for security

## Browser Management

- **Driver**: ChromeDriver
- **Lifecycle**: Managed with `[BeforeScenario]` and `[AfterScenario]` attributes
- **Wait Strategy**: WebDriverWait with explicit waits
- **Timeout**: Configurable via `BROWSER_TIMEOUT` environment variable

## Dependencies

- **Selenium WebDriver**: For browser automation
- **NUnit**: For assertions and test framework
- **SpecFlow**: For BDD implementation
- **DotNetEnv**: For environment variable management

## Notes

1. **Security**: All credentials are loaded from environment variables to avoid hardcoding sensitive data
2. **Reliability**: Includes explicit waits and Thread.Sleep for UI stability
3. **Maintainability**: Uses shared context and configuration classes
4. **Extensibility**: Easy to add new order scenarios by following the existing pattern

## Troubleshooting

### Common Issues
1. **Element Not Found**: Check if selectors have changed in the application
2. **Timeout Errors**: Increase `BROWSER_TIMEOUT` value
3. **Login Failures**: Verify environment variables are set correctly
4. **Browser Issues**: Ensure ChromeDriver version matches Chrome browser version

### Debug Mode
Enable debug output by setting environment variable:
```env
DEBUG=true
```

This will print additional information about element interactions and page navigation. 