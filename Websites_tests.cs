using NUnit;
using OpenQA.Selenium;  
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace TestProject3
{
    public class Websites_tests
    {
        IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            //відкриває ініціалізується для роботи у браузері Chrome
            //driver = new ChromeDriver();
            //драйвер ініціалізується для роботи у браузері Edge
            driver = new EdgeDriver();

            //керує вікном браузера таким чиносбом, щоб воно було на весь екран
            driver.Manage().Window.Maximize();
        }

        [Test]
        public void Test1()
        {
            //переходимо на сайт за вказаним url
            driver.Navigate().GoToUrl("https://www.admlucid.com/");

            //перевіряємо чи url що відображається у браузері відповідає очікуваній
            Assert.That(driver.Url, Is.EqualTo("https://www.admlucid.com/"));
            //перевіряємо чи заголовок сторінки теперішннього вікна браузера відповідає очікуваній
            Assert.That(driver.Title, Is.EqualTo("Home Page - Admlucid"));

        }

        [Test]
        public void TestBox()
        {
            // Open web elements page
            driver.Navigate().GoToUrl("https://www.admlucid.com/home/webelements");

            // Find text box by ID and clear previous text (очищає поле вводу)
            driver.FindElement(By.Id("Text1")).Clear();

            // Enter new text into the input box (вводить новий текст)
            driver.FindElement(By.Id("Text1")).SendKeys("adm123456");
        }


        [Test]
        public void TestArea()
        {
            // Open web elements page
            driver.Navigate().GoToUrl("https://www.admlucid.com/home/webelements");

            // Find text area by Name and clear it
            driver.FindElement(By.Name("TextArea2")).Clear();

            // Enter text into the text area (вводить текст у багаторядкове поле)
            driver.FindElement(By.Name("TextArea2")).SendKeys("This is my first selenium test");
        }

        [Test]
        public void Button()
        {
            // Open web elements page
            driver.Navigate().GoToUrl("https://www.admlucid.com/home/webelements");

            // Find button by ID and click it (натискає кнопку)
            driver.FindElement(By.Id("Button1")).Click();

            // Pause for 1 second to allow alert to appear (чекає 1 секунду)
            Thread.Sleep(1000);

            // Switch to alert and accept it (закриває спливаюче вікно)
            driver.SwitchTo().Alert().Accept();
        }

        [Test]
        public void RadioButtonCheckBox()
        {
            // Open web elements page
            driver.Navigate().GoToUrl("https://www.admlucid.com/home/webelements");

            // Check the checkbox element by ID (вибирає checkbox)
            driver.FindElement(By.Id("Checkbox1")).Click();

            // Select radio button by Name (вибирає radio button)
            driver.FindElement(By.Name("Radio2")).Click();
        }

        [Test]
        public void FileInput()
        {
            // Open web elements page
            driver.Navigate().GoToUrl("https://www.admlucid.com/home/webelements");

            // Upload file by sending file path to the file input element (завантажує файл)
            driver.FindElement(By.CssSelector("#File4")).SendKeys("D:\\text.txt");
        }


        [Test]
        public void FormSubmit()
        {
            // Open form page
            driver.Navigate().GoToUrl("https://www.admlucid.com/home/webelements");

            // Fill out Name field
            driver.FindElement(By.Name("Name")).SendKeys("Smith Daniel");

            // Fill out Email field
            driver.FindElement(By.Name("EMail")).SendKeys("Smith@admlucid.com");

            // Fill out Telephone field
            driver.FindElement(By.Name("Telephone")).SendKeys("780-88923436");

            // Choose the last gender radio button (вибирає стать)
            driver.FindElements(By.Name("Gender")).LastOrDefault()?.Click();

            // Work with dropdown list (Select) for age
            var selectElement = driver.FindElement(By.Name("age"));
            var select = new SelectElement(selectElement);
            select.SelectByText("4"); // Select option with text "4"

            // Work with another dropdown for service type
            var selectElement2 = driver.FindElement(By.Name("Service"));
            var select2 = new SelectElement(selectElement2);
            select2.SelectByText("Child Care"); // Select "Child Care"

            // Wait 1 second before submitting (чекає перед відправленням)
            Thread.Sleep(1000);

            // Submit the form (відправляє форму)
            driver.FindElement(By.Name("Submit")).Submit();

            // Accept alert that appears after submission
            driver.SwitchTo().Alert().Accept();
        }


        [Test]
        public void VerifyFormSubmissionResetsFields()
        {
            // Navigate to the Web Elements page
            driver.Navigate().GoToUrl("https://www.admlucid.com/home/webelements");

            // Fill in the Name field
            var nameField = driver.FindElement(By.Name("Name"));
            nameField.Clear();
            nameField.SendKeys("Test Parent");

            // Fill in the EMail field
            var emailField = driver.FindElement(By.Name("EMail"));
            emailField.Clear();
            emailField.SendKeys("testparent@admlucid.com");

            // Fill in the Telephone field
            var phoneField = driver.FindElement(By.Name("Telephone"));
            phoneField.Clear();
            phoneField.SendKeys("123-456-7890");

            // Select the second radio button (for example, "Female" option)
            var radios = driver.FindElements(By.CssSelector("input[type='radio']"));
            if (radios.Count > 1 && !radios[1].Selected)
                radios[1].Click();

            // Select age “5” from dropdown
            var ageSelect = new SelectElement(driver.FindElement(By.Name("age")));
            ageSelect.SelectByText("5");

            // Select service “After School” from dropdown
            var serviceSelect = new SelectElement(driver.FindElement(By.Name("Service")));
            serviceSelect.SelectByText("After School");

            // Wait a moment before reset
            Thread.Sleep(1000);

            // Click the Reset button (by its type)
            driver.FindElement(By.Name("Reset")).Click();

            // Wait for form to clear
            Thread.Sleep(1000);

            // Verify that text fields are cleared
            Assert.That(nameField.GetAttribute("value"), Is.EqualTo(""));
            Assert.That(emailField.GetAttribute("value"), Is.EqualTo(""));
            Assert.That(phoneField.GetAttribute("value"), Is.EqualTo(""));

            // Verify dropdowns reset to default value (e.g., "Select One")
            Assert.That(ageSelect.SelectedOption.Text, Is.EqualTo("1"));
            Assert.That(serviceSelect.SelectedOption.Text, Is.EqualTo("Select One"));
        }


        [Test]
        public void WebElementText()
        {
            // Open web elements page
            driver.Navigate().GoToUrl("https://www.admlucid.com/home/webelements");

            // Verify the main heading text (перевіряє основний заголовок)
            Assert.That(driver.FindElement(By.XPath("/html/body/div/main/h1")).Text,
                        Is.EqualTo("Web Elements and Locators"));

            // Verify secondary heading text (перевіряє підзаголовок)
            Assert.That(driver.FindElement(By.XPath("/html/body/div/main/h2[1]")).Text,
                        Is.EqualTo("CHILD CARE REGISTRATION"));
        }


        [Test]
        public void multipleWin()
        {
            // Save the original window handle (зберігає початкове вікно)
            string originalWin = driver.CurrentWindowHandle;

            // Navigate to Alberta website
            driver.Navigate().GoToUrl("https://www.alberta.ca/child-care-subsidy#jumplinks-4");

            // Wait for the page to load
            Thread.Sleep(1000);

            // Click link that opens in new window (натискає посилання)
            driver.FindElement(By.LinkText("online subsidy estimator")).Click();

            // Loop through all open windows and switch to the new one (перемикається на нове вікно)
            foreach (string window in driver.WindowHandles)
            {
                if (originalWin != window)
                {
                    driver.SwitchTo().Window(window);
                    break;
                }
            }

            // Get the text from header element (отримує текст заголовку)
            var c = driver.FindElement(By.XPath("/html/body/form/div/div[2]/div/div[2]/h1")).Text;

            // Verify that page title is correct (перевіряє текст заголовку)
            Assert.That(driver.FindElement(By.XPath("/html/body/form/div/div[2]/div/div[2]/h1")).Text,
                        Is.EqualTo("Child Care Subsidy Estimator"));
        }


        // Method that runs after each test to close browser (метод виконується після кожного тесту)

        [TearDown]
        public void TearDown()
        {
            // Quit closes all browser windows and ends WebDriver session (закриває браузер)
            driver.Quit();
        }
    }
}
