using System;
using System.IO;
using DotNetEnv;
using System.Threading;

namespace QDCTestFrame
{
    public static class TestConfiguration
    {
        static TestConfiguration()
        {
            // Load .env file if it exists
            // Try multiple possible locations for the .env file
            var possiblePaths = new[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), ".env"), // Current directory
                Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", ".env"), // Project root (from bin/Debug/net8.0)
                Path.Combine(Directory.GetCurrentDirectory(), "..", "..", ".env"), // Project root (from bin/Debug)
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", ".env"), // Alternative path
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env") // Base directory
            };

            foreach (var envPath in possiblePaths)
            {
                if (File.Exists(envPath))
                {
                    Env.Load(envPath);
                    Console.WriteLine($"Loaded .env file from: {envPath}");
                    break;
                }
            }

            // Print sleep configuration status
            PrintSleepConfiguration();
        }

        // Test data constants - these should be replaced with actual environment variables
        public static class TestData
        {
            public const string TEST_STORE_EMAIL = "S_admin";
            public const string TEST_STORE_PASSWORD = "admin@123";
            public const string TEST_STORE_CODE = "SUB1";
            public const string INVALID_PASSWORD = "1234";
            public const string FAKE_USER_EMAIL = "C_admin";
        }

        // Environment variable keys
        public static class EnvironmentKeys
        {
            public const string TEST_STORE_EMAIL = "TEST_STORE_EMAIL";
            public const string TEST_STORE_PASSWORD = "TEST_STORE_PASSWORD";
            public const string TEST_STORE_CODE = "TEST_STORE_CODE";
            public const string INVALID_PASSWORD = "INVALID_PASSWORD";
            public const string FAKE_USER_EMAIL = "FAKE_USER_EMAIL";
        }

        // Helper method to get test data from environment variables or use defaults
        public static string GetTestData(string key, string defaultValue = "")
        {
            // First try to get from .env loaded variables, then from system environment
            var value = Env.GetString(key, null);
            if (value != null)
            {
                return value;
            }
            return Environment.GetEnvironmentVariable(key) ?? defaultValue;
        }

        // Specific getters for test data
        public static string GetTestStoreEmail()
        {
            return GetTestData(EnvironmentKeys.TEST_STORE_EMAIL, TestData.TEST_STORE_EMAIL);
        }

        public static string GetTestStorePassword()
        {
            return GetTestData(EnvironmentKeys.TEST_STORE_PASSWORD, TestData.TEST_STORE_PASSWORD);
        }

        public static string GetTestStoreCode()
        {
            return GetTestData(EnvironmentKeys.TEST_STORE_CODE, TestData.TEST_STORE_CODE);
        }

        public static string GetInvalidPassword()
        {
            return GetTestData(EnvironmentKeys.INVALID_PASSWORD, TestData.INVALID_PASSWORD);
        }

        public static string GetFakeUserEmail()
        {
            return GetTestData(EnvironmentKeys.FAKE_USER_EMAIL, TestData.FAKE_USER_EMAIL);
        }

        // URL Configuration
        public static string GetLoginUrl()
        {
            return GetTestData("LOGIN_URL", "https://cleankart.quickdrycleaning.com/Login");
        }

        public static string GetDashboardUrl()
        {
            return GetTestData("DASHBOARD_URL", "https://cleankart.quickdrycleaning.com/sub1/App/home?EventClick=True");
        }

        public static string GetCustomerDashboardUrl()
        {
            return GetTestData("CUSTOMER_DASHBOARD_URL", "https://cleankart.quickdrycleaning.com/sub1/App/new_admin/CustomerDashboard");
        }

        public static string GetOrderScreenUrl()
        {
            return GetTestData("ORDER_SCREEN_URL", "https://cleankart.quickdrycleaning.com/sub1/App/Bookings_New/frmbooking");
        }

        public static string GetBookingScreenUrl()
        {
            return GetTestData("BOOKING_SCREEN_URL", "https://cleankart.quickdrycleaning.com/sub1/App/Bookings_New/frmbooking");
        }

        public static string GetInvoiceScreenUrl()
        {
            return GetTestData("INVOICE_SCREEN_URL", "https://cleankart.quickdrycleaning.com/sub1/App/ThermalPrinter/BookingSlip");
        }

        public static string GetPerWeightBookingScreenUrl()
        {
            return GetTestData("PER_WEIGHT_BOOKING_SCREEN_URL", "https://cleankart.quickdrycleaning.com/sub1/App/Bookings_New/LaundryBooking");
        }

        public static string GetGarmentScreenUrl()
        {
            return GetTestData("GARMENT_SCREEN_URL", "https://cleankart.quickdrycleaning.com/sub1/App/Bookings_New/LaundryBooking");
        }

        // Browser Configuration
        public static int GetBrowserTimeout()
        {
            var timeout = GetTestData("BROWSER_TIMEOUT", "10");
            return int.TryParse(timeout, out var result) ? result : 10;
        }

        public static bool GetBrowserHeadless()
        {
            var headless = GetTestData("BROWSER_HEADLESS", "false");
            return bool.TryParse(headless, out var result) && result;
        }

        // Sleep Configuration
        public static bool GetEnableSleep()
        {
            var enableSleep = GetTestData("ENABLE_SLEEP", "true");
            return bool.TryParse(enableSleep, out var result) && result;
        }

        public static int GetSleepDuration()
        {
            var sleepDuration = GetTestData("SLEEP_DURATION", "2000");
            return int.TryParse(sleepDuration, out var result) ? result : 2000;
        }

        // Helper method for conditional sleep
        public static void ConditionalSleep(int? customDuration = null)
        {
            if (GetEnableSleep())
            {
                var duration = customDuration ?? GetSleepDuration();
                Thread.Sleep(duration);
            }
        }

        // Method to print sleep configuration status
        public static void PrintSleepConfiguration()
        {
            var enableSleep = GetEnableSleep();
            var sleepDuration = GetSleepDuration();
            
            Console.WriteLine("=== Sleep Configuration Status ===");
            Console.WriteLine($"ENABLE_SLEEP: {enableSleep}");
            if (enableSleep)
            {
                Console.WriteLine($"SLEEP_DURATION: {sleepDuration}ms ({sleepDuration / 1000.0} seconds)");
            }
            Console.WriteLine("==================================");
        }

        // Debug method to verify environment variables are loaded
        public static void PrintEnvironmentVariables()
        {
            Console.WriteLine("=== Environment Variable Debug Info ===");
            Console.WriteLine($"TEST_STORE_EMAIL from .env: {Env.GetString("TEST_STORE_EMAIL", "NOT_FOUND")}");
            Console.WriteLine($"TEST_STORE_PASSWORD from .env: {Env.GetString("TEST_STORE_PASSWORD", "NOT_FOUND")}");
            Console.WriteLine($"TEST_STORE_CODE from .env: {Env.GetString("TEST_STORE_CODE", "NOT_FOUND")}");
            Console.WriteLine($"Current Directory: {Directory.GetCurrentDirectory()}");
            Console.WriteLine($"Base Directory: {AppDomain.CurrentDomain.BaseDirectory}");
            
            // Check multiple possible .env file locations
            var possiblePaths = new[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), ".env"),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", ".env"),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "..", ".env"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", ".env"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env")
            };

            foreach (var envPath in possiblePaths)
            {
                Console.WriteLine($".env file at {envPath}: {File.Exists(envPath)}");
            }
            
            Console.WriteLine("========================================");
        }
    }
} 