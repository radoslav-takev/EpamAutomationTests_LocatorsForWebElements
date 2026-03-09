using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace EpamAutomationTests.Tests
{
    public class EpamCareerTests
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(30);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
            driver.Dispose();
        }

        protected void NavigateToHome()
        {
            driver.Navigate().GoToUrl("https://www.epam.com/");
        }

        //Test Case 1
        [TestCase("Java")]
        [TestCase("Python")]
        public void ValidateUserCanSearchPosition(string language)
        {
            NavigateToHome();

            // Accept cookies
            var acceptBtn = wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("onetrust-accept-btn-handler")));

            Thread.Sleep(TimeSpan.FromSeconds(3));
            acceptBtn.Click();
           
            // Careers link (LinkText locator)
            wait.Until(ExpectedConditions.ElementToBeClickable(By.LinkText("Careers")));
            driver.FindElement(By.LinkText("Careers")).Click();


            // Navigate to Search (XPath)
            driver.FindElement(By.XPath("//span[contains(text(),'Start Your Search Here')]")).Click();


            // Keywords input (CSS locator)
            var keywordsInput = driver.FindElement(By.CssSelector("[aria-label='search']"));
            keywordsInput.Clear();
            keywordsInput.SendKeys(language);

            var acceptBtn2 = wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("onetrust-accept-btn-handler")));
            acceptBtn2.Click();

            // Unselect a country if a default one is picked//in my case Bulgaria
            //driver.FindElement(By.ClassName("css-8mmkcg")).Click();
            wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("css-8mmkcg")));
            
            driver.FindElement(By.ClassName("css-8mmkcg")).Click();

            // Remote checkbox 

            var checkboxInput = wait.Until(d => d.FindElement(By.CssSelector("input[name='vacancy_type-Remote']")));
            // If input is not interactable, click the label instead
            var label = checkboxInput.FindElement(By.XPath("..//label"));
            // go to parent and find its label
            wait.Until(ExpectedConditions.ElementToBeClickable(label)); // if using extras
            label.Click();

            // Find button (CSS selector)
            driver.FindElement(By.XPath("//button[@data-event-action='click' and @type='submit']")).Click();

            // Latest job result (XPath with operator last())
            var latestJob = wait.Until(d => d.FindElement(By.XPath("(//div[contains(@class,'JobCard_panel__gTD7e')])[last()]")));
            
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", latestJob.TagName);
           
            TestContext.WriteLine("Tag: " + latestJob.TagName);
            TestContext.WriteLine("Class: " + latestJob.GetAttribute("class"));
            TestContext.WriteLine("Data-id: " + latestJob.GetAttribute("data-id"));
            TestContext.WriteLine("Text: " + latestJob.Text);

            var dropdownBtn = wait.Until(d => latestJob.FindElement(By.XPath(".//button[contains(@class,'dropdown') or contains(@class,'menu-toggle')]")));
            dropdownBtn.Click();


            // View and apply button (XPath with axes)
            var applyBtn = latestJob.FindElement(By.XPath(".//button[@data-event-action='click' and @data-event-label='apply_button']"));
            applyBtn.Click();

            // Validate programming language appears on page
            wait.Until(d => d.PageSource.Contains(language));
            Assert.IsTrue(driver.PageSource.Contains(language));
        }

        // Test Case #2
        [TestCase("“BLOCKCHAIN”/”Cloud”/”Automation”")]
        public void ValidateGlobalSearch(string keyword)
        {
            driver.Navigate().GoToUrl("https://www.epam.com/");

            var acceptAllCookies = wait.Until(d =>
                d.FindElement(By.Id("onetrust-accept-btn-handler")));
            acceptAllCookies.Click();

            // Search icon (CSS)
            var searchIcon = wait.Until(d =>
                d.FindElement(By.XPath("//span[@class='search-icon dark-icon header-search__search-icon']"))
            );
            searchIcon.Click();

            // Search input (ID locator)
            var searchInput = wait.Until(d =>
                d.FindElement(By.Id("new_form_search"))
            );
            searchInput.SendKeys(keyword);
            Console.WriteLine(keyword);
            // Find button (XPath relative)
            var findButton = driver.FindElement(By.XPath("//button[contains(@class,'search-button')]"));
            findButton.Click();

            // Collect results
            var results = wait.Until(d =>
                d.FindElements(By.CssSelector(".search-results__item a"))
            );

            // LINQ validation
            bool allContainKeyword = results
                .Select(r => r.Text.ToLower())
                .Where(text => !string.IsNullOrWhiteSpace(text))
                .All(text => text.Contains(keyword.ToLower()));

            Assert.IsTrue(allContainKeyword);
        }
    }
}