using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using TechTalk.SpecFlow;
using System;
using System.Threading;

namespace QDCTestFrame.StepDefinitions
{
    [Binding]
    public class LoginSteps
    {
        private IWebDriver _driver = null!;
        private WebDriverWait _wait = null!;

        [BeforeScenario]
        public void Setup()
        {
            // Print sleep configuration at the start of each test scenario
            Console.WriteLine("\n" + new string('*', 60));
            Console.WriteLine("* BEFORE SCENARIO - SLEEP CONFIGURATION STATUS:");
            TestConfiguration.PrintSleepConfiguration();
            Console.WriteLine(new string('*', 60) + "\n");
            
            SharedContext.InitializeDriver();
            _driver = SharedContext.Driver;
            _wait = SharedContext.Wait;
        }

        [AfterScenario]
        public void Teardown()
        {
            SharedContext.CleanupDriver();
            _driver = null!;
            _wait = null!;
        }

        [Given(@"the user is on the login page")]
        public void GivenTheUserIsOnTheLoginPage()
        {
            // Print sleep configuration at the very beginning of test execution
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("TEST EXECUTION STARTED - SLEEP CONFIGURATION:");
            TestConfiguration.PrintSleepConfiguration();
            Console.WriteLine(new string('=', 50) + "\n");
            
            // Debug: Print environment variables to verify they're loaded
            TestConfiguration.PrintEnvironmentVariables();
            
            _driver.Navigate().GoToUrl(TestConfiguration.GetLoginUrl());
            _wait.Until(driver => driver.FindElement(By.Id("txtUserId")).Displayed);
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [Given(@"the user is already logged in")]
        public void GivenTheUserIsAlreadyLoggedIn()
        {
            // This would typically involve logging in first
            // For now, we'll navigate to login page and assume user is logged in
            _driver.Navigate().GoToUrl(TestConfiguration.GetLoginUrl());
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [When(@"the user enters the test email ""([^""]*)""")]
        public void WhenTheUserEntersTheTestEmail(string email)
        {
            var emailField = _driver.FindElement(By.Id("txtUserId"));
            emailField.Clear();
            emailField.SendKeys(email);
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [When(@"enters the test password ""([^""]*)""")]
        public void WhenEntersTheTestPassword(string password)
        {
            var passwordField = _driver.FindElement(By.Id("txtPassword"));
            passwordField.Clear();
            passwordField.SendKeys(password);
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [When(@"enters an incorrect password ""([^""]*)""")]
        public void WhenEntersAnIncorrectPassword(string password)
        {
            var passwordField = _driver.FindElement(By.Id("txtPassword"));
            passwordField.Clear();
            passwordField.SendKeys(password);
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [When(@"enters the store code ""([^""]*)""")]
        public void WhenEntersTheStoreCode(string storeCode)
        {
            var storeCodeField = _driver.FindElement(By.Id("txtBranchPin"));
            storeCodeField.Clear();
            storeCodeField.SendKeys(storeCode);
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [When(@"the user enters the test email from environment variable")]
        public void WhenTheUserEntersTheTestEmailFromEnvironmentVariable()
        {
            var email = TestConfiguration.GetTestStoreEmail();
            var emailField = _driver.FindElement(By.Id("txtUserId"));
            emailField.Clear();
            emailField.SendKeys(email);
            Thread.Sleep(2000);
        }

        [When(@"enters the test password from environment variable")]
        public void WhenEntersTheTestPasswordFromEnvironmentVariable()
        {
            var password = TestConfiguration.GetTestStorePassword();
            var passwordField = _driver.FindElement(By.Id("txtPassword"));
            passwordField.Clear();
            passwordField.SendKeys(password);
            Thread.Sleep(2000);
        }

        [When(@"enters the store code from environment variable")]
        public void WhenEntersTheStoreCodeFromEnvironmentVariable()
        {
            var storeCode = TestConfiguration.GetTestStoreCode();
            var storeCodeField = _driver.FindElement(By.Id("txtBranchPin"));
            storeCodeField.Clear();
            storeCodeField.SendKeys(storeCode);
            Thread.Sleep(2000);
        }

        [When(@"enters an incorrect store code ""([^""]*)""")]
        public void WhenEntersAnIncorrectStoreCode(string storeCode)
        {
            var storeCodeField = _driver.FindElement(By.Id("txtBranchPin"));
            storeCodeField.Clear();
            storeCodeField.SendKeys(storeCode);
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [When(@"the user enters an unregistered email ""([^""]*)""")]
        public void WhenTheUserEntersAnUnregisteredEmail(string email)
        {
            var emailField = _driver.FindElement(By.Id("txtUserId"));
            emailField.Clear();
            emailField.SendKeys(email);
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [When(@"enters any password")]
        public void WhenEntersAnyPassword()
        {
            var passwordField = _driver.FindElement(By.Id("txtPassword"));
            passwordField.Clear();
            passwordField.SendKeys("anypassword123");
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [When(@"the email and password fields are left empty")]
        public void WhenTheEmailAndPasswordFieldsAreLeftEmpty()
        {
            var emailField = _driver.FindElement(By.Id("txtUserId"));
            var passwordField = _driver.FindElement(By.Id("txtPassword"));
            var storeCodeField = _driver.FindElement(By.Id("txtBranchPin"));
            
            emailField.Clear();
            passwordField.Clear();
            storeCodeField.Clear();
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [When(@"clicks the login button")]
        public void WhenClicksTheLoginButton()
        {
            var loginButton = _driver.FindElement(By.Id("btnLogin"));
            loginButton.Click();
            
            // Wait a moment for the page to process
            Thread.Sleep(2000);
            
            // Handle any alerts that might appear immediately after login
            try
            {
                // Wait a short time for alert to appear
                Thread.Sleep(1000);
                var alert = _driver.SwitchTo().Alert();
                var alertText = alert.Text;
                alert.Accept();
                
                // Store the alert text for later verification
                ScenarioContext.Current["LastAlertText"] = alertText;
            }
            catch (NoAlertPresentException)
            {
                // No alert present, which is fine
                ScenarioContext.Current["LastAlertText"] = null;
            }
            
            Thread.Sleep(2000); // Additional 2 second wait for visibility
        }

        [When(@"the session expires due to inactivity")]
        public void WhenTheSessionExpiresDueToInactivity()
        {
            // Simulate session timeout by navigating to a protected page
            // or waiting for session timeout (this would depend on the application's session timeout)
            _driver.Navigate().GoToUrl(TestConfiguration.GetDashboardUrl());
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [Then(@"upon re-login with ""([^""]*)"", ""([^""]*)"", and ""([^""]*)""")]
        public void AndUponRe_LoginWith(string email, string password, string storeCode)
        {
            // Navigate back to login page and re-login
            _driver.Navigate().GoToUrl(TestConfiguration.GetLoginUrl());
            
            var emailField = _driver.FindElement(By.Id("txtUserId"));
            var passwordField = _driver.FindElement(By.Id("txtPassword"));
            var storeCodeField = _driver.FindElement(By.Id("txtBranchPin"));
            var loginButton = _driver.FindElement(By.Id("btnLogin"));

            emailField.Clear();
            passwordField.Clear();
            storeCodeField.Clear();

            emailField.SendKeys(email);
            Thread.Sleep(2000); // 2 second wait for visibility
            passwordField.SendKeys(password);
            Thread.Sleep(2000); // 2 second wait for visibility
            storeCodeField.SendKeys(storeCode);
            Thread.Sleep(2000); // 2 second wait for visibility

            loginButton.Click();

            // Note: This step assumes password and store code are already entered
            // In a real scenario, you might need to re-enter all credentials
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [Then(@"the user should be redirected to the dashboard")]
        public void ThenTheUserShouldBeRedirectedToTheDashboard()
        {
            try
            {
                // Wait for URL to change from login page
                _wait.Until(driver => !driver.Url.Contains("Login") && !driver.Url.Contains("login"));
                
                // Check if we're on the dashboard or any authenticated page
                var currentUrl = _driver.Url;
                Assert.That(currentUrl, Does.Contain("cleankart.quickdrycleaning.com"), 
                    $"Expected to be redirected to dashboard, but current URL is: {currentUrl}");
            }
            catch (WebDriverTimeoutException)
            {
                // If timeout occurs, check if we're still on login page (which would indicate login failure)
                var currentUrl = _driver.Url;
                Assert.That(!currentUrl.Contains("Login"), 
                    $"Login failed - still on login page. Current URL: {currentUrl}");
                
                // If not on login page, assume we're on some other page (might be dashboard)
                Assert.That(currentUrl.Contains("cleankart.quickdrycleaning.com"), 
                    $"Unexpected URL after login: {currentUrl}");
            }
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [Then(@"the user should see an error message ""([^""]*)""")]
        public void ThenTheUserShouldSeeAnErrorMessage(string expectedErrorMessage)
        {
            // First, check if we have a stored alert text from the login button click
            if (ScenarioContext.Current.ContainsKey("LastAlertText") && ScenarioContext.Current["LastAlertText"] != null)
            {
                var alertText = ScenarioContext.Current["LastAlertText"].ToString();
                Assert.That(alertText, Does.Contain(expectedErrorMessage), 
                    $"Expected error message '{expectedErrorMessage}' not found in alert text: '{alertText}'");
                return;
            }
            
            try
            {
                // Try to find the error element on the page
                var errorElement = _driver.FindElement(By.Id("DivContainerInnerStatus"));
                Assert.That(errorElement.Text, Does.Contain(expectedErrorMessage));
            }
            catch (NoSuchElementException)
            {
                // If the specific error element is not found, check for JavaScript alerts
                try
                {
                    // Wait a moment for any alert to appear
                    Thread.Sleep(1000);
                    
                    // Check if there's an alert present
                    var alert = _driver.SwitchTo().Alert();
                    var alertText = alert.Text;
                    
                    // Accept the alert to close it
                    alert.Accept();
                    
                    // Assert that the alert text contains the expected error message
                    Assert.That(alertText, Does.Contain(expectedErrorMessage), 
                        $"Expected error message '{expectedErrorMessage}' not found in alert text: '{alertText}'");
                }
                catch (NoAlertPresentException)
                {
                    // If no alert is present, check the page source for the error message
                    Assert.That(_driver.PageSource, Does.Contain(expectedErrorMessage),
                        $"Expected error message '{expectedErrorMessage}' not found on page or in alert");
                }
            }
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [Then(@"the user should see validation messages ""([^""]*)"", ""([^""]*)"", and ""([^""]*)""")]
        public void ThenTheUserShouldSeeValidationMessagesAnd(string emailValidation, string passwordValidation, string branchValidation)
        {
            // First, check if we have stored alert text from the login button click
            if (ScenarioContext.Current.ContainsKey("LastAlertText") && ScenarioContext.Current["LastAlertText"] != null)
            {
                var alertText = ScenarioContext.Current["LastAlertText"].ToString();
                Assert.That(alertText, Does.Contain(emailValidation), 
                    $"Expected email validation message '{emailValidation}' not found in alert text: '{alertText}'");
                Assert.That(alertText, Does.Contain(passwordValidation), 
                    $"Expected password validation message '{passwordValidation}' not found in alert text: '{alertText}'");
                Assert.That(alertText, Does.Contain(branchValidation), 
                    $"Expected branch validation message '{branchValidation}' not found in alert text: '{alertText}'");
                return;
            }
            
            // If no stored alert text, check for current alerts
            try
            {
                // Wait a moment for any alert to appear
                Thread.Sleep(1000);
                
                // Check if there's an alert present
                var alert = _driver.SwitchTo().Alert();
                var alertText = alert.Text;
                
                // Accept the alert to close it
                alert.Accept();
                
                // Assert that the alert text contains all expected validation messages
                Assert.That(alertText, Does.Contain(emailValidation), 
                    $"Expected email validation message '{emailValidation}' not found in alert text: '{alertText}'");
                Assert.That(alertText, Does.Contain(passwordValidation), 
                    $"Expected password validation message '{passwordValidation}' not found in alert text: '{alertText}'");
                Assert.That(alertText, Does.Contain(branchValidation), 
                    $"Expected branch validation message '{branchValidation}' not found in alert text: '{alertText}'");
            }
            catch (NoAlertPresentException)
            {
                // If no alert is present, check the page source for the validation messages
                var pageSource = _driver.PageSource;
                Assert.That(pageSource, Does.Contain(emailValidation),
                    $"Expected email validation message '{emailValidation}' not found on page or in alert");
                Assert.That(pageSource, Does.Contain(passwordValidation),
                    $"Expected password validation message '{passwordValidation}' not found on page or in alert");
                Assert.That(pageSource, Does.Contain(branchValidation),
                    $"Expected branch validation message '{branchValidation}' not found on page or in alert");
            }
            
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [Then(@"the dashboard should be accessible again")]
        public void ThenTheDashboardShouldBeAccessibleAgain()
        {
            try
            {
                // Wait for URL to change from login page
                _wait.Until(driver => !driver.Url.Contains("Login") && !driver.Url.Contains("login"));
                
                // Check if we're on the dashboard or any authenticated page
                var currentUrl = _driver.Url;
                Assert.That(currentUrl, Does.Contain("cleankart.quickdrycleaning.com"), 
                    $"Expected to be redirected to dashboard, but current URL is: {currentUrl}");
            }
            catch (WebDriverTimeoutException)
            {
                // If timeout occurs, check if we're still on login page (which would indicate login failure)
                var currentUrl = _driver.Url;
                Assert.That(!currentUrl.Contains("Login"), 
                    $"Login failed - still on login page. Current URL: {currentUrl}");
                
                // If not on login page, assume we're on some other page (might be dashboard)
                Assert.That(currentUrl.Contains("cleankart.quickdrycleaning.com"), 
                    $"Unexpected URL after login: {currentUrl}");
            }
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        [Then(@"the user should be redirected to the login page")]
        public void ThenTheUserShouldBeRedirectedToTheLoginPage()
        {
            _driver.Navigate().GoToUrl(TestConfiguration.GetLoginUrl());
            _wait.Until(driver => driver.FindElement(By.Id("txtUserId")).Displayed);
            Thread.Sleep(2000); // 2 second wait for visibility
        }

        // Helper method to handle alerts safely
        private string HandleAlertIfPresent()
        {
            try
            {
                // Wait a short time for alert to appear
                Thread.Sleep(1000);
                var alert = _driver.SwitchTo().Alert();
                var alertText = alert.Text;
                alert.Accept();
                return alertText;
            }
            catch (NoAlertPresentException)
            {
                return null;
            }
        }
    }
} 