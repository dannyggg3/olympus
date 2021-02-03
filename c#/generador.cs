using OpenQA.Selenium;
using OpenQA.Selenium.Support.Extensions;
using OpenQA.Selenium.Support.UI;
using System;
using System.ComponentModel;
using System.Threading;
using System.Windows.Forms;

namespace Checker_Olimpus.Heroes
{
    public partial class Prometheus : Component
    {
        private IWebDriver prometheus;

        private const string URL = "http://olympusgenerador.tech/";
        public string bin;
        public string month;
        public string year;
        public string cvv;
        public string quantity;
        private string Result { get; set; }

        public Thread GenerateCardsThread;
        public event GenerateCardsCompleteHandler GenerateCardsComplete;
        public delegate void GenerateCardsCompleteHandler(string CreditCards);

        public Prometheus()
        {
            InitializeComponent();
        }

        public Prometheus(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }


        public void GenerateCards()
        {
            Load();
            prometheus.Kill();
            this.GenerateCardsComplete(Result.Trim());
        }

        private bool IsElementPresent(By by)
        {
            try
            {
                //BAJAR EL TIEMPO DEL GATE
                Thread.Sleep(500);
                prometheus.FindElement(by);
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }


        private bool tiempoElemento(By by)
        {
            string elemento = "";
            int tiempo = 0;

            while (elemento == "")
            {
                if (tiempo <= 30)
                {
                    if (IsElementPresent(by))
                    {
                        elemento = "ok";
                    }

                }
                else
                {
                    elemento = "Error";
                }
                tiempo++;
            }

            if (elemento != "Error")
            {
                return true;
                //DetailProduct();
            }
            else
            {
                return false;
            }
        }

        private void Load()
        {
            try
            {
                prometheus = Driver.Chrome();
                prometheus.GoUrl(URL);
            }
            catch (NoSuchElementException) { }
            catch (StaleElementReferenceException) { }
            catch (WebDriverException) { }
            catch (NullReferenceException) { }

            if (tiempoElemento(By.XPath("//*[@id='gerar']")))
            {
                FillForm();
            }
            else
            {

                Restart();
            }

        }

        private void FillForm()
        {
            try
            {
                Thread.Sleep(500);
                prometheus.FindElement(By.Id("ccpN")).SendKeys(bin);
                if (month != "Random")
                {
                    new SelectElement(prometheus.FindElement(By.Name("emeses"))).SelectByValue(month);
                }
                Thread.Sleep(100);
                if (year != "Random")
                {
                    new SelectElement(prometheus.FindElement(By.Name("eyear"))).SelectByValue(year);
                }
                Thread.Sleep(200);
                if (cvv != "Random" && cvv != "rnd")
                {
                    prometheus.FindElement(By.Id("eccv")).Clear();
                    prometheus.FindElement(By.Id("eccv")).SendKeys(cvv);
                }
                Thread.Sleep(100);
                prometheus.FindElement(By.Name("ccghm")).Clear();
                Thread.Sleep(100);
                prometheus.FindElement(By.Name("ccghm")).SendKeys(quantity);
                Thread.Sleep(100);
                prometheus.FindElement(By.XPath("/html/body/div[1]/div/div[1]/form/table/tbody/tr/td[1]/a")).Click();
                Thread.Sleep(1000);
            }

            catch (NoSuchElementException) { }
            catch (StaleElementReferenceException) { }
            catch (WebDriverException) { }
            catch (NullReferenceException) { }

            if (tiempoElemento(By.XPath("//*[@id='output2']")))
            {
                GetResult();
            }
            else
            {

                Restart();
            }

            //if ()
            //{
            //    Restart();
            //}
            //else
            //{
            //    GetResult();
            //}
        }

        private void GetResult()
        {
            try
            {
                Result = prometheus.FindElement(By.Id("output2")).GetAttribute("value");
            }
            catch (NoSuchElementException) { }
            catch (StaleElementReferenceException) { }
            catch (WebDriverException) { }
            catch (NullReferenceException) { }

            if (Result.Length <= 0)
            {
                Restart();
            }
        }

        private void Restart()
        {
            prometheus.Kill();
            GenerateCards();
        }

        public void ExecuteThread()
        {
            GenerateCardsThread = new Thread(GenerateCards);
            GenerateCardsThread.Start();
        }

        public void KillThread()
        {
            try
            {
                GenerateCardsThread.Abort();
                GenerateCardsThread.Join();
                prometheus.Kill();
            }
            catch (NoSuchElementException) { }
            catch (StaleElementReferenceException) { }
            catch (WebDriverException) { }
            catch (NullReferenceException) { }
        }
    }
}