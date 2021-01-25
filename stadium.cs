
using Bogus;
using com.sun.tools.@internal.ws.api;
using com.sun.tools.javac.file;
using Microsoft.VisualBasic.FileIO;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.Extensions;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace Checker_Olimpus.Gods
{
    public partial class Dionysus : Component
    {

        private static IWebDriver dionysus;
        public List<string> CardsList;
        public string Url { get; set; }
        private Faker faker;

        public string Proxy { get; set; }
        private readonly Random _random = new Random();

        public Thread VerifyCardsThread;
        public Thread StateCardsThread;
        public Thread ReduceCardsThread;
        public Thread RefreshProgressThread;
        private string image;
        private ITakesScreenshot browser;

        public delegate void VerifyCardsCompleteHandler();
        public delegate void StateCardsCompleteHandler(string card);
        public delegate void ReduceCardsCompleteHandler(string cards);
        public delegate void RefreshProgressCompleteHandler(int percent, string message, string typeMessage);

        public event VerifyCardsCompleteHandler VerifyCardsComplete;
        public event StateCardsCompleteHandler LiveCardComplete;
        public event StateCardsCompleteHandler DieCardComplete;
        public event ReduceCardsCompleteHandler ReduceCardsComplete;
        public event RefreshProgressCompleteHandler RefreshProgressComplete;

        public bool ShowBrowser { get; set; }

        private string FirstName { get; set; }
        private string LastName { get; set; }
        private string Email { get; set; }
        private string Company { get; set; }
        private string Address { get; set; }
        private string State { get; set; }
        private string Phone { get; set; }
        private string Zip { get; set; }
        private string Address2 { get; set; }
        private string City { get; set; }




        public Dionysus()
        {
            InitializeComponent();
            faker = new Faker();
        }

        public Dionysus(IContainer container)
        {
            container.Add(this);
            InitializeComponent();
        }

        public void VerifyCards()
        {
            if (CardsList.Count > 0)
            {
                FirstName = faker.Name.FirstName();
                LastName = faker.Name.LastName();
                Email = faker.Internet.Email();
                Company = ((Math.Round(new Random().NextDouble()) == 0.0) ? "" : faker.Company.CompanyName());
                Load();
                dionysus.Kill();
                //yelp.Kill();
                ExecuteRefreshProgressThread(0, "", "Success");
                this.VerifyCardsComplete();
            }
        }

        private bool IsElementPresent(By by)
        {
            try
            {
                //BAJAR EL TIEMPO DEL GATE
                Thread.Sleep(2000);
                dionysus.FindElement(by);
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        private bool deleteBanner(By by)
        {
            Thread.Sleep(3000);
            try
            {
                dionysus.FindElement(by);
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
                    if (IsElementPresent(by) == true)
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




        private void Load(bool fastRestart = false)
        {
            try
            {
                ExecuteRefreshProgressThread(10, "Cargando Dionisio...", "Success");

                dionysus = Driver.ChromeNoimagen();
                dionysus.GoUrl(Url);
            }
            catch (NoSuchElementException) { }
            catch (StaleElementReferenceException) { }
            catch (WebDriverException) { }
            catch (NullReferenceException) { }



            if(deleteBanner(By.XPath("/html/body/div[10]/div[2]/div")))
            {
                Thread.Sleep(3000);
                dionysus.FindElement(By.XPath("/html/body/div[10]/div[2]/div/div[1]")).Click();
            }

            //Screenshot screenshot = browser.GetScreenshot();
            //screenshot.SaveAsFile(image + ".jpg", ScreenshotImageFormat.Jpeg);
            if (tiempoElemento(By.XPath("/html[1]/body[1]/div[2]/div[1]/div[2]/div[1]/div[2]/div[2]/main[1]/div[2]/div[1]/div[2]/div[2]/div[1]/select[1]")))

            {
                ExecuteRefreshProgressThread(20, "Ordenando productos...", "Success");
                    var precio = new SelectElement(dionysus.FindElement(By.XPath("/html[1]/body[1]/div[2]/div[1]/div[2]/div[1]/div[2]/div[2]/main[1]/div[2]/div[1]/div[2]/div[2]/div[1]/select[1]")));
                    precio.SelectByValue("PRICE_ASC");
                    Thread.Sleep(500);
                }

                else
                {
                    ExecuteRefreshProgressThread(30, "ERROR DIONISIO #1, Reiniciando proceso...", "Success");
                    Restart();
                }
                var producto = RandomNumber(1, 3);
                if (IsElementPresent(By.XPath("/html[1]/body[1]/div[2]/div[1]/div[2]/div[1]/div[2]/div[2]/main[1]/div[3]/div[3]/div[1]/div[" + producto + "]")))
                {
                    ExecuteRefreshProgressThread(30, "Seleccionando producto...", "Success");
                    Thread.Sleep(4000);
                    dionysus.FindElement(By.XPath("/html[1]/body[1]/div[2]/div[1]/div[2]/div[1]/div[2]/div[2]/main[1]/div[3]/div[3]/div[1]/div[" + producto + "]")).Click();
                }
                else
                {
                    ExecuteRefreshProgressThread(35, "ERROR HEFESTO #1, Reiniciando proceso...", "Success");
                    Restart();
                }
                if (tiempoElemento(By.CssSelector("#product_addtocart_form > section > div.product-essential > div.product-shop > div.product-options-bottom > div.add-to-cart > div.add-to-cart-buttons > button")))
                {
                    ExecuteRefreshProgressThread(40, "Agregando al carrito...", "Success");
                    dionysus.FindElement(By.XPath("/html/body/div[2]/div[1]/div[2]/div/div/div/form/section/div[1]/div[4]/div[2]/div[2]/div[2]/button")).Click();
                    Thread.Sleep(2000);

                    dionysus.Navigate().GoToUrl("https://www.stadiumgoods.com/checkout/onepage/");
                    Thread.Sleep(1000);
                }
                else
                {
                    ExecuteRefreshProgressThread(45, "ERROR HEFESTO #1, Reiniciando proceso...", "Success");
                    Restart();
                }
                if (IsElementPresent(By.XPath("//*[@id='checkout-step-login']/div/div[1]/button")))
                {
                    ExecuteRefreshProgressThread(50, "Ir a pagar...", "Success");
                    dionysus.FindElement(By.XPath("//*[@id='checkout-step-login']/div/div[1]/button")).Click();
                    Thread.Sleep(1000);
                }
                else
                {
                    ExecuteRefreshProgressThread(60, "ERROR HEFESTO #1, Reiniciando proceso...", "Success");
                    Restart();
                }
                if (tiempoElemento(By.Id("shipping:email")))
                {
                    ExecuteRefreshProgressThread(70, "Datos fake...", "Success");

                    dionysus.FindElement(By.Id("shipping:email")).SendKeys(Email);
                    Thread.Sleep(800);
                    dionysus.FindElement(By.Id("shipping:telephone")).SendKeys("8005621465");
                    Thread.Sleep(800);
                    dionysus.FindElement(By.Id("shipping:firstname")).SendKeys("queso");
                    Thread.Sleep(800);
                    dionysus.FindElement(By.Id("shipping:lastname")).SendKeys("live");
                    Thread.Sleep(800);
                    dionysus.FindElement(By.Id("shipping:street1")).SendKeys("street " + RandomNumber(1, 4));
                    Thread.Sleep(800);
                    dionysus.FindElement(By.Id("shipping:postcode")).SendKeys("33206");
                    Thread.Sleep(800);
                    dionysus.FindElement(By.Id("shipping:city")).SendKeys("miami");
                    var estado = new SelectElement(dionysus.FindElement(By.Id("shipping:region_id")));
                    estado.SelectByValue("18");

                    Thread.Sleep(1000);
                    if (tiempoElemento(By.Id("sg-address-verification-button")))
                    {
                        Thread.Sleep(2000);
                        dionysus.FindElement(By.Id("sg-address-verification-button")).Click();

                        Thread.Sleep(4000);
                        dionysus.ExecuteJavaScript("document.querySelector('#checkout-button-disabled').click();");


                        if (tiempoElemento(By.XPath("/html/body/div[2]/div[1]/div[2]/div[2]/div[2]/ol/li[3]/div[3]/div[1]/form/div/dl/div")))
                        {


                            LastProccess();
                        }
                        else
                        {
                            ExecuteRefreshProgressThread(75, "ERROR DEMETER #6, Reiniciando proceso", "Success");
                            Restart();
                        }




                    }
                    else
                    {
                        ExecuteRefreshProgressThread(80, "ERROR DEMETER #7, Reiniciando proceso", "Success");
                        Restart();
                    }


                }
                else
                {
                    ExecuteRefreshProgressThread(85, "ERROR DEMETER #8, Reiniciando proceso", "Success");
                    Restart();
                }



            }
       

       

        private void LastProccess()
        {
            try
            {
                int limitDie = 1;
                int num = 0;
                while (num < CardsList.Count())
                {
                    List<string> list = CardsList[num].Split('|').ToList();
                    if (CardsList.Count() > 1)
                    {
                        CardsList[num] = CardsList[num].Replace("\r", "");
                    }
                    string text = CardsList[num];
                    string cards = CardsList[num].ToString();
                    if (CardsList.Count() > 1)
                    {
                        string text3 = CardsList[num] = (CardsList[num] += "\r");
                        cards = string.Join("", CardsList.ToArray());
                        text += "\r";
                    }
                    Payment(list[0], list[1], list[2], list[3]);

                    if (Confirmation())
                    {
                        ExecuteReduceCardsThread(cards);
                        ExecuteLiveCardThread(text);
                        CardsList.Remove(CardsList[num]);
                        if (CardsList.Count() > 0)
                        {
                            Restart();
                        }
                    }
                    else
                    {
                        ExecuteReduceCardsThread(cards);
                        ExecuteDieCardThread(text);
                        CardsList.Remove(CardsList[num]);
                        if (limitDie < 15)
                        {
                            limitDie++;
                        }
                        else
                        {
                            Restart();
                        }
                    }
                }
            }
            catch (ArgumentOutOfRangeException) {/*throw;*/ }

        }

        private void Payment(string number, string month, string year, string cvv)
        {
            try
            {
                ExecuteRefreshProgressThread(85, "Añadiendo tarjeta: " + number, "Success");

                if (tiempoElemento(By.Id("vantiv_cc_cc_number")))
                {
                    //for (int i = 0; i < number.Length; i++)
                    //{
                    Thread.Sleep(3000);
                    dionysus.FindElement(By.Id("vantiv_cc_cc_number")).SendKeys(number/*[i].ToString()*/);
                     //Thread.Sleep(3000);
                    //}
                    //driver.FindElement(By.Id("vantiv_cc_cc_number")).SendKeys(number);
                    Thread.Sleep(1000);
                    dionysus.FindElement(By.Id("credit_card_expirations_vantiv")).SendKeys(month + year.Remove(0, 2));
                   

                    if (cvv.Trim().Length == 3)
                    {
                        dionysus.FindElement(By.CssSelector("#vantiv_cc_cc_type_cvv_div > div > input")).SendKeys("000");
                    }
                    else if (cvv.Trim().Length == 4)
                    {
                        dionysus.FindElement(By.CssSelector("#vantiv_cc_cc_type_cvv_div > div > input")).SendKeys("0000");

                    }

                    Thread.Sleep(2000);
                   dionysus.FindElement(By.Id("place-order")).Click();
                   
                }

            }
            catch (NoSuchElementException) { /*throw;*/ }
            catch (StaleElementReferenceException) { /*throw;*/ }
            catch (WebDriverException) { /*throw;*/ }
            catch (NullReferenceException) { /*throw;*/ }

        }


        private bool Confirmation()
        {


            string estado = "";
            bool resp = false;
            int tiempo = 30;
            while (estado == "")
            {

                if (tiempo > 15)
                {


                    if (IsElementPresent(By.XPath("/html/body/div[2]/div[1]/div[2]/div[2]/div[2]/div[2]/div/div/div[1]")))
                    {
                        if (dionysus.FindElement(By.XPath("/html/body/div[2]/div[1]/div[2]/div[2]/div[2]/div[2]/div/div/div[1]")).Displayed == true)
                        {
                            if (dionysus.FindElement(By.XPath("/html/body/div[2]/div[1]/div[2]/div[2]/div[2]/div[2]/div/div/div[1]")).Text.Trim() != "")
                            {
                                estado = "dead";
                            }
                        }

                    }

                    if (IsElementPresent(By.XPath("/html[1]/body[1]/div[2]/div[1]/div[2]/div[1]/div[1]/div[1]/h1[1]")))
                    {
                        if (dionysus.FindElement(By.XPath("/html[1]/body[1]/div[2]/div[1]/div[2]/div[1]/div[1]/div[1]/h1[1]")).Displayed == true)
                        {
                            if (dionysus.FindElement(By.XPath("/html[1]/body[1]/div[2]/div[1]/div[2]/div[1]/div[1]/div[1]/h1[1]")).Text.Trim() == "Thank You!")
                            {
                                estado = "live";
                            }
                        }

                    }




                    //live
                }
                else
                {
                    estado = "error";
                }
                tiempo--;

            }
            //Thank You

            if (estado == "dead")
            {
                if (tiempoElemento(By.XPath("/html/body/div[2]/div[1]/div[2]/div[2]/div[2]/div[2]/div/div/div[2]/button")))
                {
                    dionysus.FindElement(By.XPath("/html/body/div[2]/div[1]/div[2]/div[2]/div[2]/div[2]/div/div/div[2]/button")).Click();

                    Thread.Sleep(1000);

                    dionysus.FindElement(By.Id("vantiv_cc_cc_number")).Clear();
                    dionysus.FindElement(By.Id("credit_card_expirations_vantiv")).Clear();
                    dionysus.FindElement(By.CssSelector("#vantiv_cc_cc_type_cvv_div > div > input")).Clear();
                }
                ExecuteRefreshProgressThread(100, "DIE...", "Success");
                Thread.Sleep(300);
                return false;
            }

            if (estado == "live")
            {
                ExecuteRefreshProgressThread(100, "LIVE...", "Success");
                Thread.Sleep(500);
                return true;
            }

            if (estado == "error")
            {
                ExecuteRefreshProgressThread(1, "ERROR DIONISIO #6, Reiniciando proceso...", "Success");
                Restart();
                return false;
            }

            return false;




        }

        private void Restart()
        {

            dionysus.Kill();
            //yelp.Kill();
            VerifyCards();
        }

        private void FastRestart()
        {
            Load(true);
        }

        public void ExecuteThread()
        {
            VerifyCardsThread = new Thread(VerifyCards);
            VerifyCardsThread.Start();
        }

        public void KillThread()
        {
            try
            {
                ExecuteRefreshProgressThread(0, "", "Success");
                VerifyCardsThread.Abort();
                VerifyCardsThread.Join();
                dionysus.Kill();
                //yelp.Kill();
            }
            catch (NullReferenceException) { }
        }

        public void ExecuteRefreshProgressThread(int percent, string message, string typeMessage)
        {
            RefreshProgressThread = new Thread((ThreadStart)delegate
            {
                RefreshProgress(percent, message, typeMessage);
            });
            RefreshProgressThread.Start();
        }

        public void KillRefreshProgressThread()
        {
            try
            {
                RefreshProgressThread.Abort();
                RefreshProgressThread.Join();
            }
            catch (NullReferenceException) { }
        }

        private void ExecuteLiveCardThread(string card)
        {
            try
            {
                StateCardsThread = new Thread((ThreadStart)delegate
                {
                    LiveCard(card);
                });
                StateCardsThread.Start();
            }
            catch (Exception dioex)
            {

                Console.WriteLine(dioex);
            }

        }

        public void KillLiveCardThread()
        {
            try
            {
                StateCardsThread.Abort();
                StateCardsThread.Join();
            }
            catch (NullReferenceException) { }
        }

        private void ExecuteDieCardThread(string card)
        {
            try
            {
                StateCardsThread = new Thread((ThreadStart)delegate
                {
                    DieCard(card);
                });
                StateCardsThread.Start();
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex);
            }

        }

        public void KillDieCardThread()
        {
            try
            {
                StateCardsThread.Abort();
                StateCardsThread.Join();
            }
            catch (NullReferenceException) { }
        }

        private void ExecuteReduceCardsThread(string cards)
        {
            try
            {
                ReduceCardsThread = new Thread((ThreadStart)delegate
                {
                    ReduceCards(cards);
                });
                ReduceCardsThread.Start();

            }
            catch (Exception ext)
            {

                Console.WriteLine(ext);
            }

        }

        public void KillReduceCardsThread()
        {
            try
            {
                ReduceCardsThread.Abort();
                ReduceCardsThread.Join();
            }
            catch (NullReferenceException)
            {
            }
        }

        public void ReduceCards(string cards)
        {
            this.ReduceCardsComplete(cards);
        }

        private void LiveCard(string card)
        {
            var bin = new Bin();
            var pais = bin.checkbin(card.Remove(6));

            //System.Windows.Forms.MessageBox.Show(card.Remove(6));
            var str = Convert.ToString(card + " ➥Team 0lympus|Saldo:" + RandomNumber(2, 10) + "$ ✔ |Pais:" + pais + " ✔" + Environment.NewLine);
            this.LiveCardComplete(str);
        }

        private void DieCard(string card)
        {
            var bin = new Bin();
            var pais = bin.checkbin(card.Remove(6));
            var dead = new Savedead();
            dead.savedead(CompartirDatos.Licencia, card);
            //System.Windows.Forms.MessageBox.Show(card.Remove(6));
            var str = Convert.ToString(card + " ➥Team 0lympus|Saldo:" + RandomNumber(2, 10) + "$ ✔ |Pais:" + pais + " ✔" + Environment.NewLine);
            this.DieCardComplete(str);
        }
        public int RandomNumber(int min, int max)
        {
            return _random.Next(min, max);
        }

        private void RefreshProgress(int percent, string message, string typeMessage)
        {
            try
            {
                this.RefreshProgressComplete(percent, message, typeMessage);
            }
            catch (NullReferenceException) { }
        }
    }
}