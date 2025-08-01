using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;
using TechTalk.SpecFlow;
using System;
using System.Threading;

namespace QDCTestFrame.StepDefinitions
{
    [Binding]
    public class OrderSteps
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

        // Note: Login steps are handled by LoginSteps.cs to avoid duplicate step definitions

        // Customer Search Steps
        [When(@"the user selects dropdown and choose ""([^""]*)""")]
        public void WhenTheUserSelectsDropdownAndChoose(string option)
        {
            var dropdown = _driver.FindElement(By.CssSelector("#drpDefaultCustomerSearch"));
            var select = new SelectElement(dropdown);
            select.SelectByValue(option);
            SharedContext.ConditionalSleep(2000);
        }

        [When(@"Search for ""([^""]*)""")]
        public void WhenSearchFor(string searchTerm)
        {
            try
            {
                // Wait for the search field to be visible and interactable
                _wait.Until(driver => driver.FindElement(By.CssSelector("#txtCustomer")).Displayed && driver.FindElement(By.CssSelector("#txtCustomer")).Enabled);
                var searchField = _driver.FindElement(By.CssSelector("#txtCustomer"));
                searchField.Clear();
                searchField.SendKeys(searchTerm);
                
                Console.WriteLine($"Searching for customer: {searchTerm}");
                
                // Wait for search results to load (similar to your approach)
                SharedContext.ConditionalSleep(3000);
                
                // Check for customer dropdown results using your approach
                try
                {
                    var customerDropdown = _driver.FindElements(By.XPath("//div[contains(@class, 'tt-dataset-0')]"));
                    if (customerDropdown.Count > 0)
                    {
                        Console.WriteLine($"Found {customerDropdown.Count} customer dropdown results using tt-dataset-0");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error checking tt-dataset-0: {ex.Message}");
                }
                
                // Try to find search results with different possible selectors
                var possibleSelectors = new[]
                {
                    ".searchList li",
                    ".select2-results__option",
                    ".search-results li",
                    ".customer-list li",
                    ".results-list li",
                    "[data-customer-item]",
                    ".customer-item",
                    ".tt-suggestion",
                    ".tt-dataset-0 div"
                };
                
                bool foundResults = false;
                foreach (var selector in possibleSelectors)
                {
                    var results = _driver.FindElements(By.CssSelector(selector));
                    if (results.Count > 0)
                    {
                        Console.WriteLine($"Found {results.Count} search results using selector: {selector}");
                        foundResults = true;
                        break;
                    }
                }
                
                if (!foundResults)
                {
                    Console.WriteLine("No search results found with any selector. This might be expected if the customer doesn't exist.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during search: {ex.Message}");
                throw;
            }
        }

        [When(@"clicks on the top result")]
        public void WhenClicksOnTheTopResult()
        {
            try
            {
                // Wait for customer dropdown results to be visible (similar to your approach)
                var customerListDropdown = _wait.Until(driver => 
                    driver.FindElements(By.XPath("//div[contains(@class, 'tt-dataset-0')]")));
                
                if (customerListDropdown.Count > 0)
                {
                    // Select the first customer from the dropdown (top result)
                    var firstCustomer = customerListDropdown[0];
                    firstCustomer.Click();
                    Console.WriteLine("Successfully clicked on first customer from dropdown using tt-dataset-0");
                    SharedContext.ConditionalSleep(3000);
                    return;
                }
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("Customer dropdown not found with tt-dataset-0, trying alternative selectors...");
            }
            
            // Fallback to alternative selectors if the main approach fails
            var possibleSelectors = new[]
            {
                ".searchList li:first-child",
                ".select2-results__option:first-child",
                ".search-results li:first-child",
                ".customer-list li:first-child", 
                ".results-list li:first-child",
                "[data-customer-item]:first-child",
                ".customer-item:first-child",
                ".tt-suggestion:first-child",
                ".tt-dataset-0 div:first-child"
            };
            
            foreach (var selector in possibleSelectors)
            {
                try
                {
                    // Wait for element to be clickable
                    _wait.Until(driver => driver.FindElement(By.CssSelector(selector)).Displayed && driver.FindElement(By.CssSelector(selector)).Enabled);
                    var element = _driver.FindElement(By.CssSelector(selector));
                    element.Click();
                    Thread.Sleep(3000);
                    Console.WriteLine($"Successfully clicked on customer using selector: {selector}");
                    return;
                }
                catch (WebDriverTimeoutException)
                {
                    Console.WriteLine($"Selector {selector} not found or not clickable");
                    continue;
                }
            }
            
            // If no results found, throw a more descriptive error
            throw new NoSuchElementException("No customer search results found. Please verify the customer mobile number exists in the system or check if the search functionality is working properly.");
        }

        [Then(@"the user should be redirected to the customer details screen")]
        public void ThenTheUserShouldBeRedirectedToTheCustomerDetailsScreen()
        {
            _wait.Until(driver => driver.Url.Contains("CustomerDashboard"));
            Assert.That(_driver.Url, Does.Contain("CustomerDashboard"), "User should be redirected to customer details screen");
        }

        // Per Piece Order Steps
        [When(@"clicks on ""Create Order Per Pieces""")]
        public void WhenClicksOnCreateOrderPerPieces()
        {
            var createOrderButton = _driver.FindElement(By.CssSelector("#lnkDrop"));
            createOrderButton.Click();
            Thread.Sleep(3000);
        }

        [Then(@"the user should be redirected to the Order Screen")]
        public void ThenTheUserShouldBeRedirectedToTheOrderScreen()
        {
            _wait.Until(driver => driver.Url.Contains("frmbooking"));
            Assert.That(_driver.Url, Does.Contain("frmbooking"), "User should be redirected to order screen");
        }

        [When(@"choose any garment visible")]
        public void WhenChooseAnyGarmentVisible()
        {
            try
            {
                // Wait for garment elements to be visible
                Thread.Sleep(2000);
                
                // Use the exact garment selector ID provided
                var garment = _driver.FindElement(By.CssSelector(".Garment-Binding"));
                garment.Click();
                
                Console.WriteLine("Successfully clicked on garment using .Garment-Binding selector");
                Thread.Sleep(2000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error selecting garment: {ex.Message}");
                throw;
            }
        }

        [When(@"clicks on ""Add to Order""")]
        public void WhenClicksOnAddToOrder()
        {
            var addToOrderButton = _driver.FindElement(By.CssSelector("#achrAddItem"));
            addToOrderButton.Click();
            Thread.Sleep(2000);
        }

        [When(@"clicks on ""Close""")]
        public void WhenClicksOnClose()
        {
            var closeButton = _driver.FindElement(By.CssSelector("#btnCancel"));
            closeButton.Click();
            Thread.Sleep(2000);
        }

        [Then(@"the user should be redirected to the Booking Screen")]
        public void ThenTheUserShouldBeRedirectedToTheBookingScreen()
        {
            _wait.Until(driver => driver.Url.Contains("frmbooking"));
            Assert.That(_driver.Url, Does.Contain("frmbooking"), "User should be redirected to booking screen");
        }

        [When(@"clicks on ""Save Order""")]
        public void WhenClicksOnSaveOrder()
        {
            try
            {
                // Wait for save order button to be visible
                Thread.Sleep(2000);
                
                // Use the exact save order button ID provided
                var saveButton = _driver.FindElement(By.CssSelector("#btnCreateOrder"));
                saveButton.Click();
                
                Console.WriteLine("Successfully clicked on Save Order using #btnCreateOrder selector");
                Thread.Sleep(3000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error clicking Save Order: {ex.Message}");
                throw;
            }
        }

        [Then(@"the user should see a Package Details pop-up")]
        public void ThenTheUserShouldSeeAPackageDetailsPop_Up()
        {
            var packagePopup = _driver.FindElement(By.CssSelector("#divPkgRchInfo"));
            Assert.That(packagePopup.Displayed, "Package details popup should be visible");
        }

        [When(@"clicks on ""Skip""")]
        public void WhenClicksOnSkip()
        {
            var skipButton = _driver.FindElement(By.CssSelector("#btnPkgSkip"));
            skipButton.Click();
            Thread.Sleep(3000);
        }

        [Then(@"the user should be redirected to the Invoice Screen")]
        public void ThenTheUserShouldBeRedirectedToTheInvoiceScreen()
        {
            _wait.Until(driver => driver.Url.Contains("BookingSlip"));
            Assert.That(_driver.Url, Does.Contain("BookingSlip"), "User should be redirected to invoice screen");
        }

        // Per Weight Order Steps
        [When(@"clicks on ""Create Order Per Weight""")]
        public void WhenClicksOnCreateOrderPerWeight()
        {
            var createOrderButton = _driver.FindElement(By.CssSelector("#lnkLaundry"));
            createOrderButton.Click();
            Thread.Sleep(3000);
        }

        [Then(@"the user should be redirected to the per weight Booking Screen")]
        public void ThenTheUserShouldBeRedirectedToThePerWeightBookingScreen()
        {
            _wait.Until(driver => driver.Url.Contains("LaundryBooking"));
            Assert.That(_driver.Url, Does.Contain("LaundryBooking"), "User should be redirected to per weight booking screen");
        }

        [When(@"clicks on ""Garment Details""")]
        public void WhenClicksOnGarmentDetails()
        {
            try
            {
                // Wait for garment details button to be visible
                Thread.Sleep(2000);
                
                // Use the exact garment details button ID provided
                var garmentDetailsButton = _driver.FindElement(By.CssSelector("#btnAddGarment"));
                garmentDetailsButton.Click();
                
                Console.WriteLine("Successfully clicked on Garment Details using #btnAddGarment selector");
                Thread.Sleep(3000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error clicking Garment Details: {ex.Message}");
                throw;
            }
        }

        [Then(@"the user should be redirected to the Garment Screen")]
        public void ThenTheUserShouldBeRedirectedToTheGarmentScreen()
        {
            _wait.Until(driver => driver.Url.Contains("LaundryBooking"));
            Assert.That(_driver.Url, Does.Contain("LaundryBooking"), "User should be redirected to garment screen");
        }

        [When(@"clicks on ""Continue""")]
        public void WhenClicksOnContinue()
        {
            var continueButton = _driver.FindElement(By.CssSelector("#btnPopUpAddGarment"));
            continueButton.Click();
            Thread.Sleep(2000);
        }

        [When(@"clicks on ""Add To Cart""")]
        public void WhenClicksOnAddToCart()
        {
            try
            {
                // Wait for add to cart button to be visible
                Thread.Sleep(2000);
                
                // Use the exact add to cart button ID provided
                var addToCartButton = _driver.FindElement(By.CssSelector("#achrAddItem"));
                addToCartButton.Click();
                
                Console.WriteLine("Successfully clicked on Add To Cart using #achrAddItem selector");
                Thread.Sleep(3000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error clicking Add To Cart: {ex.Message}");
                throw;
            }
        }

        [When(@"clicks on ""Checkout""")]
        public void WhenClicksOnCheckout()
        {
            try
            {
                // Wait for checkout button to be visible and interactable
                Thread.Sleep(2000);
                
                // Use the exact checkout button ID provided
                var checkoutButton = _driver.FindElement(By.CssSelector("#btnCreateOrder"));
                
                // Scroll to the checkout button to make it visible and clickable
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", checkoutButton);
                Thread.Sleep(1000); // Wait for scroll to complete
                
                checkoutButton.Click();
                
                Console.WriteLine("Successfully clicked on Checkout using #btnCreateOrder selector");
                Thread.Sleep(3000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error clicking Checkout: {ex.Message}");
                throw;
            }
        }

        [When(@"clicks on per Weight ""Save Order""")]
        public void WhenClicksOnPerWeightSaveOrder()
        {
            var saveOrderButton = _driver.FindElement(By.CssSelector("#btnCreateBooking"));
            saveOrderButton.Click();
            Thread.Sleep(3000);
        }

        [When(@"double click on the garment")]
        public void WhenDoubleClickOnTheGarment()
        {
            try
            {
                // Wait for garment elements to be visible
                Thread.Sleep(2000);
                
                // Use the exact garment selector ID provided
                var garment = _driver.FindElement(By.CssSelector(".Garment-Binding"));
                
                // Double-click on the garment using Actions
                var actions = new Actions(_driver);
                actions.DoubleClick(garment).Perform();
                
                Console.WriteLine("Successfully double-clicked on garment using .Garment-Binding selector");
                Thread.Sleep(2000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error double-clicking garment: {ex.Message}");
                throw;
            }
        }
    }
} 