using Newtonsoft.Json.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace TestProject1
{
    public class Tests: TestsBase
    {
        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [TearDown]
        public void Cleanup()
        {
            driver.Dispose();
        }

        [Test]
        public void GoogleSearchTest()
        {
            driver.Navigate().GoToUrl("https://www.wikipedia.org/");
            IWebElement textBox = driver.FindElement(By.Name("search"));
            textBox.SendKeys("Amazon rainforest" + Keys.Enter);
            //Wait(20);
            Pause(20);
             Assert.IsTrue(driver.Title.Contains("Amazon rainforest"));
            Cleanup();
        }
        public void Wait(int timeout)
        {
            TimeSpan timeoutt = TimeSpan.FromSeconds(timeout);
            WebDriverWait wait = new WebDriverWait(driver, timeoutt);
        }
        public void Pause(long seconds)
        {
            Console.WriteLine($"Waiting {seconds} seconds OR press ENTER to continue...");

            Task waitTask = Task.Delay(TimeSpan.FromSeconds(seconds ));
            Task inputTask = Task.Run(() => Console.ReadLine());

            Task.WaitAny(waitTask, inputTask);
        }

    }
}
