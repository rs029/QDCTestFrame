using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace QDCTestFrame.StepDefinitions
{
    public static class SharedContext
    {
        public static IWebDriver Driver { get; private set; }
        public static WebDriverWait Wait { get; private set; }

        public static void InitializeDriver()
        {
            if (Driver == null)
            {
                var options = new ChromeOptions();
                options.AddArgument("--start-maximized");
                options.AddArgument("--disable-gpu");
                options.AddArgument("--no-sandbox");
                options.AddArgument("--disable-dev-shm-usage");
                
                // Add headless mode if configured
                if (TestConfiguration.GetBrowserHeadless())
                {
                    options.AddArgument("--headless");
                }
                
                Driver = new ChromeDriver(options);
                Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(TestConfiguration.GetBrowserTimeout()));
                
                // Configure the driver to handle unexpected alerts
                Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
                
                // Set up alert handling capabilities
                Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
            }
        }

        public static void CleanupDriver()
        {
            try
            {
                if (Driver != null)
                {
                    Driver.Quit();
                    Driver.Dispose();
                }
            }
            catch (Exception ex)
            {
                // Log the exception but don't fail the test
                Console.WriteLine($"Error during driver cleanup: {ex.Message}");
            }
            finally
            {
                Driver = null;
                Wait = null;
            }
        }

        /// <summary>
        /// Performs a conditional sleep based on the ENABLE_SLEEP configuration.
        /// If ENABLE_SLEEP is true, it will sleep for the specified duration.
        /// If ENABLE_SLEEP is false, no sleep will occur.
        /// </summary>
        /// <param name="customDuration">Optional custom duration in milliseconds. If not provided, uses SLEEP_DURATION from config.</param>
        public static void ConditionalSleep(int? customDuration = null)
        {
            TestConfiguration.ConditionalSleep(customDuration);
        }
    }
} 