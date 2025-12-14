using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace RegularExam
{
    public class TimeWise_Tests
    {
        private IWebDriver driver;
        private readonly string BaseUrl = "https://d1dzr3dh7g0qgk.cloudfront.net/";

        private string lastCreatedTaskName;
        private string lastEditedTaskDescription;
        private string lastTaskName;

        private Random random;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            var chromeOptions = new ChromeOptions();
            chromeOptions.AddUserProfilePreference("password_manager_enabled", false);
            chromeOptions.AddUserProfilePreference("credentials_enable_service", false);
            chromeOptions.AddUserProfilePreference("profile.password_manager_leak_detection", false);
            chromeOptions.AddUserProfilePreference("profile.password_manager_enabled", false);
            chromeOptions.AddArgument("--disable-save-password-bubble");

            random = new Random();
            driver = new ChromeDriver();

            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            driver.Navigate().GoToUrl(BaseUrl + "User/LoginRegister");
            driver.FindElement(By.XPath("//a[text()='Login']")).Click();
            driver.FindElement(By.Id("loginName")).SendKeys("RegExam@abv.bg");
            driver.FindElement(By.Id("loginPassword")).SendKeys("RegExam123");
            driver.FindElement(By.XPath("//button[@type='submit']")).Click();
        }
        [Test, Order(1)]
        public void Add_Task_Without_Name_Test()
        {
            driver.Navigate().GoToUrl(BaseUrl + "Home/Main");
            driver.FindElement(By.XPath("//span[text()='To-do']")).Click();
            driver.FindElement(By.XPath("//a[text()='Create Task']")).Click();

            driver.FindElement(By.XPath("//textarea[@name='Description']")).SendKeys("Some description");

            var createButton = driver.FindElement(By.XPath("//button[text()='Create']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", createButton);

            Assert.That(driver.Url, Is.EqualTo(BaseUrl + "Task/Create"));
        }
        [Test, Order(2)]
        public void Add_Task_With_Random_Name_Test()
        {
            lastCreatedTaskName = "Task_" + random.Next(999, 100000).ToString();
            lastEditedTaskDescription = "I need to buy the main products for the Christmas table_" + random.Next(999, 100000).ToString();

            driver.Navigate().GoToUrl(BaseUrl + "Task/ToDo");
            driver.FindElement(By.XPath("//a[text()='Create Task']")).Click();

            driver.FindElement(By.XPath("//input[@name='TaskName']")).SendKeys(lastCreatedTaskName);
            driver.FindElement(By.XPath("//textarea[@name='Description']")).SendKeys(lastEditedTaskDescription);
            driver.FindElement(By.Name("StartDate")).SendKeys(DateTime.Now.ToString("dd/MM/yyyyHH:mm"));
            driver.FindElement(By.Name("EndDate")).SendKeys(DateTime.Now.AddDays(1).ToString("dd/MM/yyyyHH:mm"));

            var status = new SelectElement(driver.FindElement(By.Name("Status")));
            status.SelectByText("To-Do");

            var createButton = driver.FindElement(By.XPath("//button[text()='Create']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", createButton);

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            wait.Until(x => x.Url.Contains("Task/ToDo"));

            var lastTask = wait.Until(x => x.FindElement(By.XPath($"(//h5[text()='{lastCreatedTaskName}'])[last()]")));

            Assert.That(lastTask.Text, Is.EqualTo(lastCreatedTaskName));
            lastTaskName = lastCreatedTaskName;
        }
        [Test, Order(3)]
        public void Edit_Last_Added_Task_Test()
        {
            driver.Navigate().GoToUrl(BaseUrl + "Task/ToDo");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            var lastTaskNameElement = wait.Until(x => x.FindElement(By.XPath("(//h5)[last()]")));

            string originalTaskName = lastTaskNameElement.Text;
            string editedTaskName = "Edited: " + lastTaskName;

            var editButton = wait.Until(x => x.FindElement(By.XPath("(//a[text()='Edit'])[last()]")));

            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", editButton);

            wait.Until(x => x.Url.Contains("/Task/Edit"));

            var taskNameInput = driver.FindElement(By.Name("TaskName"));
            taskNameInput.Click();
            taskNameInput.SendKeys(Keys.Control + "a");
            taskNameInput.SendKeys(Keys.Delete);
            taskNameInput.SendKeys(editedTaskName);

            var button = driver.FindElement(By.XPath("//button[@type='submit']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", button);

            wait.Until(x => x.Url.Contains("/Task/ToDo"));

            var updatedLastTaskName = wait.Until(x => x.FindElement(By.XPath("(//h5)[last()]")));

            Assert.That(updatedLastTaskName.Text, Is.EqualTo(editedTaskName));
            lastTaskName = editedTaskName;
        }
        [Test, Order(4)]
        public void Move_Last_Added_Task_Test()
        {
            driver.Navigate().GoToUrl(BaseUrl + "Task/ToDo");
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            var lastTaskNameElement = wait.Until(x => x.FindElement(By.XPath("(//h5)[last()]")));

            string taskNameToMove = lastTaskNameElement.Text;
            lastTaskName = taskNameToMove;

            var moveButton = wait.Until(x => x.FindElement(By.XPath("(//a[contains(text(),'In Progress')])[last()]")));

            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", moveButton);

            wait.Until(x => x.Url.Contains("/Task/ToDo"));

            Assert.That(driver.PageSource.Contains(lastTaskName), Is.False);
        }
        [Test, Order(5)]
        public void Delete_Last_Added_Task_Test()
        {
            driver.Navigate().GoToUrl(BaseUrl + "Task/InProgress");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            var lastTaskNameElement = wait.Until(x => x.FindElement(By.XPath("(//h5)[last()]")));
            string taskNameToDelete = lastTaskNameElement.Text;

            var deleteButton = wait.Until(x => x.FindElement(By.XPath("(//a[text()='Delete'])[last()]")));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", deleteButton);

            var yesButton = wait.Until(x => x.FindElement(By.XPath("//button[text()='Yes']")));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", yesButton);

            wait.Until(drv => drv.FindElements(By.XPath($"//h5[text()='{taskNameToDelete}']")).Count == 0);

            Assert.That(driver.FindElements(By.XPath($"//h5[text()='{taskNameToDelete}']")).Count, Is.EqualTo(0));
        }
        [OneTimeTearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}