using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;

namespace KeyAuth
{
    public class Parser
    {
        public (List<Dictionary<string, string>> all, List<Dictionary<string, string>> filtered) ScrapeData()
        {
            var allData = new List<Dictionary<string, string>>();
            var filteredData = new List<Dictionary<string, string>>();

            var options = new FirefoxOptions();

            using (IWebDriver driver = new FirefoxDriver(options))
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("Object.defineProperty(navigator, 'webdriver', {get: () => undefined})");

                Console.WriteLine("Открываем сайт в Firefox...");
                driver.Navigate().GoToUrl("https://gge-tracker.com/dungeons");
                Console.WriteLine("Пожалуйста, настройте сайт (у вас 40 секунд)...");
                Thread.Sleep(40000);

                try
                {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
                    wait.Until(d => d.FindElements(By.TagName("tbody")).Count > 0);

                    int rowIndex = 1;
                    int emptyRowsCount = 0;

                    while (rowIndex <= 250 && emptyRowsCount < 3)
                    {
                        try
                        {
                            var rowWait = new DefaultWait<IWebDriver>(driver);
                            rowWait.Timeout = TimeSpan.FromSeconds(2);
                            var row = rowWait.Until(d => d.FindElement(By.XPath("//tbody/tr[" + rowIndex + "]")));

                            string number = row.FindElement(By.XPath(".//td[1]")).Text.Trim();
                            string coords = null;

                            foreach (var cell in row.FindElements(By.TagName("td")))
                            {
                                string text = cell.Text.Trim();
                                if (Regex.IsMatch(text, @"\[\d+,\s*\d+\]"))
                                {
                                    coords = text;
                                    break;
                                }
                            }

                            if (coords != null)
                            {
                                var item = new Dictionary<string, string>
                                {
                                    { "number", number },
                                    { "coordinates", coords }
                                };
                                allData.Add(item);
                                emptyRowsCount = 0;

                                if (number.Length <= 13)
                                {
                                    filteredData.Add(item);
                                    Console.WriteLine("✓ Строка " + rowIndex + ": №" + number + " - " + coords);
                                }
                            }
                            else
                            {
                                emptyRowsCount++;
                            }
                        }
                        catch
                        {
                            emptyRowsCount++;
                        }
                        rowIndex++;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка парсинга: " + ex.Message);
                }
            }

            return (allData, filteredData);
        }
    }
}

