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
            WaitKro(20);
             Assert.IsTrue(driver.Title.Contains("Amazon rainforest"));
            Cleanup();
        }
        public void WaitKro(int timeout)
        {
            TimeSpan timeoutt = TimeSpan.FromSeconds(timeout);
            WebDriverWait wait = new WebDriverWait(driver, timeoutt);
        }
        public void pauseRukoZra()
        {
           
        }
    }
}
