using System;
using Bogus;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Reflection;
using OpenQA.Selenium.Support.Extensions;
using System.Net;
using System.Drawing;
using System.Media;

namespace Checker_Olimpus.Gods
{
    public partial class Athena : Component
    {
        private static IWebDriver athena;
        public List<string> CardsList { get; set; }
        public string Url { get; set; }
        private Faker faker;

        public Thread VerifyCardsThread;
        public Thread StateCardsThread;
        public Thread ReduceCardsThread;
        public Thread RefreshProgressThread;

        public delegate void VerifyCardsCompleteHandler();
        public delegate void StateCardsCompleteHandler(string card);
        public delegate void ReduceCardsCompleteHandler(string cards);
        public delegate void RefreshProgressCompleteHandler(int percent, string message, string typeMessage);

        public event VerifyCardsCompleteHandler VerifyCardsComplete;
        public event StateCardsCompleteHandler LiveCardComplete;
        public event StateCardsCompleteHandler DieCardComplete;
        public event ReduceCardsCompleteHandler ReduceCardsComplete;
        public event RefreshProgressCompleteHandler RefreshProgressComplete;

        private string FullName { get; set; }
        private string FirstName { get; set; }
        private string LastName { get; set; }
        private string Address { get; set; }
        private string Address2 { get; set; }
        private string City { get; set; }
        private string State { get; set; }
        private string StateAbbr { get; set; }
        private string Zip { get; set; }
        private string Phone { get; set; }
        private string UserName { get; set; }
        private string Email { get; set; }
        private string Password { get; set; }
        private string Company { get; set; }

        private string ImageCaptchaResolve { get; set; }

        private readonly Random _random = new Random();
        private string opt;
        private string producto;
        ResolveCaptcha Captcha = new ResolveCaptcha();
        public Athena()
        {
            InitializeComponent();
            faker = new Faker();
        }

        public Athena(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }

        public void VerifyCards()
        {

            if (CardsList.Count > 0)
            {

                FullName = faker.Name.FullName();
                FirstName = faker.Name.FirstName();
                UserName = faker.Internet.UserName();
                LastName = faker.Name.LastName();
                Password = faker.Internet.Password();
                Email = faker.Internet.Email();
                Company = ((Math.Round(new Random().NextDouble()) == 0.0) ? "" : faker.Company.CompanyName());
                Address = faker.Address.StreetAddress();
                Address2 = ((Math.Round(new Random().NextDouble()) == 0.0) ? "" : faker.Address.SecondaryAddress());
                City = faker.Address.City();
                State = faker.Address.State();
                StateAbbr = faker.Address.StateAbbr();
                Zip = faker.Address.ZipCode("#####");
                Phone = faker.Phone.PhoneNumber("###########");
                Load();
                athena.Kill();
                this.VerifyCardsComplete();
            }
        }

        public int RandomNumber(int min, int max)
        {
            return _random.Next(min, max);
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
                        if (athena.FindElement(by).Displayed == true)
                        {
                            elemento = "ok";
                        }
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
            }
            else
            {
                return false;
            }
        }

        private void Restart()
        {
            athena.Kill();
            if (CardsList.Count() > 0)
            {
                VerifyCards();
            }

        }

        private bool deleteBanner(By by)
        {
            Thread.Sleep(3000);
            try
            {
                athena.FindElement(by);
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;

            }
        }



        private void Load()
        {
            try
            {
                ExecuteRefreshProgressThread(5, "Cargando ATENEA...", "Success");
                athena = Driver.ChromeNoimagen();
                athena.GoUrl(Url);
                Thread.Sleep(1000);
            }
            catch (NoSuchElementException) { /*throw;*/ }
            catch (StaleElementReferenceException) { /*throw;*/ }
            catch (WebDriverException) { /*throw;*/ }
            catch (NullReferenceException) { /*throw;*/ }


            if (deleteBanner(By.Id("esw-no-thanks")))
            {
                Thread.Sleep(3000);
                athena.FindElement(By.Id("esw-no-thanks")).Click();
            }



            if (tiempoElemento(By.Id("siteContainer")))
            {
                ExecuteRefreshProgressThread(10, "Ordenando productos...", "Success");
                Thread.Sleep(1000);
                athena.FindElement(By.XPath("/html/body/div[12]/div[1]/div[2]/form/div/div[2]/div[1]")).Click();

                Thread.Sleep(1500);
                //athena.FindElement(By.Id("sortBy")).Click();
                //Thread.Sleep(800);
                athena.FindElement(By.XPath("/html/body/div[12]/div[1]/div[2]/form/div/div[2]/div[2]/div/div[2]")).Click();
                //Thread.Sleep(1000);
            }

            else
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #1, Reiniciando proceso...", "Success");
                Restart();
            }

            int producto = RandomNumber(1, 20);

            if(tiempoElemento(By.XPath("/html/body/div[12]/div[1]/div[2]/div[3]/ul/li[" + producto + "]/div/a")))
            {
                athena.FindElement(By.XPath("/html/body/div[12]/div[1]/div[2]/div[3]/ul/li[" + producto + "]/div/a")).Click();

            }
            

            if (tiempoElemento(By.XPath("//*[@id='sizeList']/div")))
            {
                selectProduct();

            }
            else
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #2, Reiniciando proceso...", "Success");
                Restart();
            }
        }
        private void selectProduct()
        {
            ExecuteRefreshProgressThread(20, "Seleccionando el producto...", "Success");

            Thread.Sleep(2000);
            if (IsElementPresent(By.XPath("//*[@id='sizeList']/div")))
            {
                ExecuteRefreshProgressThread(25, "Seleccionando tamaño...", "Success");
                athena.FindElement(By.XPath("//*[@id='sizeList']/div")).Click();
                Thread.Sleep(1000);
            }

            if (IsElementPresent(By.XPath("//*[@id='sizeList']/div[1]")))
            {
                ExecuteRefreshProgressThread(25, "Seleccionando tamaño...", "Success");
                athena.FindElement(By.XPath("//*[@id='sizeList']/div[1]")).Click();
                Thread.Sleep(1000);
            }


            //add to car
            if (tiempoElemento(By.XPath("/html[1]/body[1]/div[12]/div[1]/div[1]/div[1]/div[1]/div[1]/div[1]/div[3]/div[3]/button[1]/span[1]")))
            {
                ExecuteRefreshProgressThread(30, "Agregando al carrito...", "Success");
                Thread.Sleep(1000);
                athena.FindElement(By.XPath("/html[1]/body[1]/div[12]/div[1]/div[1]/div[1]/div[1]/div[1]/div[1]/div[3]/div[3]/button[1]/span[1]")).Click();
            }
            else
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #3, Reiniciando proceso...", "Success");
                Restart();
            }
            Thread.Sleep(3000);
            //checkout
            if (tiempoElemento(By.XPath("//button[@class='pdp-button  '][contains(.,'Checkout')]")))
            {
                ExecuteRefreshProgressThread(35, "Checkout...", "Success");
                athena.FindElement(By.XPath("//button[@class='pdp-button  '][contains(.,'Checkout')]")).Click();
            }
            else
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #4, Reiniciando proceso...", "Success");
                Restart();
            }
            Thread.Sleep(2000);
            //pagar
            if (tiempoElemento(By.XPath("//a[@id='checkoutButtonPrimary']")))
            {
                ExecuteRefreshProgressThread(35, "Revisar pedido...", "Success");
                athena.FindElement(By.XPath("//a[@id='checkoutButtonPrimary']")).Click();
                Thread.Sleep(3000);
            }
            else
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #5, Reiniciando proceso...", "Success");
                Restart();
            }

            if (tiempoElemento(By.Id("createAccountSubmit")))
            {
                ExecuteRefreshProgressThread(40, "Crear Cuenta...", "Success");
                athena.FindElement(By.Id("createAccountSubmit")).Click();
            }

            GetEmail();

            if (tiempoElemento(By.Id("ap_customer_name")))
            {
                datosUsurio();
            }
            else
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #6, Reiniciando proceso...", "Success");
                Restart();
            }
        }

        private void datosUsurio()
        {
            ExecuteRefreshProgressThread(45, "Crear Cuenta...", "Success");
            athena.FindElement(By.Id("ap_customer_name")).SendKeys(FullName);
            Thread.Sleep(2000);
            athena.FindElement(By.Id("ap_email")).SendKeys(Email);
            Thread.Sleep(2000);
            athena.FindElement(By.Id("ap_password")).SendKeys("Ke." + Password);
            Thread.Sleep(2000);
            athena.FindElement(By.Id("ap_password_check")).SendKeys("Ke." + Password);
            Thread.Sleep(3000);


            athena.FindElement(By.Id("continue")).Submit();
            Thread.Sleep(3000);

            //if recaptche

            if (IsElementPresent(By.XPath("//*[@id='cvf-page-content']/div/div/div/div[2]/div/img")))
            {
                ExecuteRefreshProgressThread(20, "Resolviendo Recaptche...", "Success");
                IWebElement imgRecaptche = athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/div[2]/div/img"));
                 
                //MessageBox.Show(imgRecaptche.GetAttribute("src"));

                ImageCaptchaResolve = Captcha.Image(imgRecaptche.GetAttribute("src"));
                ExecuteRefreshProgressThread(25, "Ingresando Captche resuelto...", "Success");
                if (ImageCaptchaResolve is null)
                {
                    athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/form/div[2]/input")).SendKeys("");

                }
                else
                {
                    athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/form/div[2]/input")).SendKeys(ImageCaptchaResolve);

                }
                Thread.Sleep(1000);
                athena.FindElement(By.Name("cvf_captcha_captcha_action")).Submit();
                Thread.Sleep(1000);
                //var a = "";
                //PlaySound("sound4");
                //InputBox(imgRecaptche.GetAttribute("src"),ref a);


                //    Thread.Sleep(1000);
                //    athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/form/div[2]/input")).SendKeys(CompartirDatos.captche_manual);
                //    Thread.Sleep(1000);
                //    athena.FindElement(By.Name("cvf_captcha_captcha_action")).Submit();
                //    Thread.Sleep(1000);


            }

            if (IsElementPresent(By.XPath("//*[@id='cvf-page-content']/div/div/div/div[2]/div/img")))
            {
                ExecuteRefreshProgressThread(20, "Resolviendo Recaptche...", "Success");
                IWebElement imgRecaptche = athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/div[2]/div/img"));
                ImageCaptchaResolve = Captcha.Image(imgRecaptche.GetAttribute("src"));
                ExecuteRefreshProgressThread(25, "Ingresando Captche resuelto...", "Success");
                if (ImageCaptchaResolve is null)
                {
                    athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/form/div[2]/input")).SendKeys("");

                }
                else
                {
                    athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/form/div[2]/input")).SendKeys(ImageCaptchaResolve);

                }
                Thread.Sleep(1000);
                athena.FindElement(By.Name("cvf_captcha_captcha_action")).Submit();
                Thread.Sleep(1000);
            }
            ////*[@id="cvf-page-content"]/div/div/div/div[2]/div/img
            if (IsElementPresent(By.XPath("//*[@id='cvf-page-content']/div/div/div/div[2]/div/img")))
            {
                ExecuteRefreshProgressThread(20, "Resolviendo Recaptche...", "Success");
                IWebElement imgRecaptche = athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/div[2]/div/img"));
                ImageCaptchaResolve = Captcha.Image(imgRecaptche.GetAttribute("src"));
                ExecuteRefreshProgressThread(25, "Ingresando Captche resuelto...", "Success");
                if (ImageCaptchaResolve is null)
                {////*[@id="cvf-page-content"]/div/div/div/form/div[2]/input
                    athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/form/div[2]/input")).SendKeys("");

                }
                else
                {
                    athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/form/div[2]/input")).SendKeys(ImageCaptchaResolve);

                }
                Thread.Sleep(1000);
                athena.FindElement(By.Name("cvf_captcha_captcha_action")).Submit();
                Thread.Sleep(1000);
            }

            if (IsElementPresent(By.XPath("//*[@id='cvf-page-content']/div/div/div/div[2]/div/img")))
            {
                ExecuteRefreshProgressThread(20, "Resolviendo Recaptche...", "Success");
                IWebElement imgRecaptche = athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/div[2]/div/img"));
                ImageCaptchaResolve = Captcha.Image(imgRecaptche.GetAttribute("src"));
                ExecuteRefreshProgressThread(25, "Ingresando Captche resuelto...", "Success");
                if (ImageCaptchaResolve is null)
                {////*[@id="cvf-page-content"]/div/div/div/form/div[2]/input
                    athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/form/div[2]/input")).SendKeys("");

                }
                else
                {
                    athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/form/div[2]/input")).SendKeys(ImageCaptchaResolve);

                }
                Thread.Sleep(1000);
                athena.FindElement(By.Name("cvf_captcha_captcha_action")).Submit();
                Thread.Sleep(1000);
            }





            //if puzzle reiniciar

            if (IsElementPresent(By.XPath("//*[@id='cvf-page-content']/div/div/div/div[1]/span")))
            {
                IWebElement verificarPuzzle = athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div/div[1]/span"));
                if (verificarPuzzle.Text.Trim() == "Resuelve este puzle para que sepamos que eres una persona real")
                {
                    ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #7, Reiniciando proceso...", "Success");
                    Restart();
                }
            }



            //if codigo web

            if (IsElementPresent(By.XPath("//*[@id='cvf-page-content']/div/div/div[1]/form/div[1]/div[1]/h1")))
            {
                IWebElement veridicarCorreo = athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div[1]/form/div[1]/div[1]/h1"));
                if (veridicarCorreo.Text.Trim() == "Verificar dirección de correo electrónico")
                {
                    ExecuteRefreshProgressThread(30, "Obteniendo OPT...", "Success");
                    Thread.Sleep(3000);
                    athena.SwitchTo().Window(athena.WindowHandles[1]);
                    Thread.Sleep(500);

                    if (tiempoElemento(By.XPath("//*[@id='refresh']")))
                    {
                        athena.FindElement(By.XPath("//*[@id='refresh']")).Click();
                        Thread.Sleep(1000);

                        if (tiempoElemento(By.XPath("//*[@id='inbox']/table/tbody/tr")))
                        {
                            athena.FindElement(By.XPath("//*[@id='inbox']/table/tbody/tr")).Click();
                            Thread.Sleep(1000);
                            //opt
                            if (tiempoElemento(By.XPath("//*[@id='message-frame']")))
                            {
                                athena.SwitchTo().Frame(athena.FindElement(By.XPath("//*[@id='message-frame']")));
                                Thread.Sleep(1000);
                                if (IsElementPresent(By.XPath("//*[@id='verificationMsg']/p[2]")))
                                {
                                    opt = athena.FindElement(By.XPath("//*[@id='verificationMsg']/p[2]")).Text;
                                    Thread.Sleep(2000);
                                    //pegar opt
                                    athena.SwitchTo().Window(athena.WindowHandles.First());
                                    Thread.Sleep(1000);
                                    athena.SwitchTo().ParentFrame();
                                    Thread.Sleep(500);
                                    ExecuteRefreshProgressThread(35, "Ingresando OPT...", "Success");
                                    athena.FindElement(By.XPath("//*[@id='cvf-page-content']/div/div/div[1]/form/div[2]/input")).SendKeys(opt);
                                    athena.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div/div/div/div[1]/form/div[4]/span/span/input")).Submit();
                                    Thread.Sleep(1000);
                                    ////todo bien
                                }
                                else
                                {
                                    ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #8, Reiniciando proceso...", "Success");
                                    Restart();
                                }
                            }
                            else
                            {
                                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #8, Reiniciando proceso...", "Success");
                                Restart();
                            }
                        }
                        else
                        {
                            ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #8, Reiniciando proceso...", "Success");
                            Restart();
                        }

                    }
                    else
                    {
                        ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #8, Reiniciando proceso...", "Success");
                        Restart();
                    }



                   

                }
            }

            if (IsElementPresent(By.XPath("//*[@id='auth-error-message-box']/div/h4")))
            {

            }

            Thread.Sleep(1000);

            if (tiempoElemento(By.Id("select-birthday-month")))
            {
                edad();
            }
            else
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #9, Reiniciando proceso...", "Success");
                Restart();
            }

        }
        private void GetEmail()
        {
            ExecuteRefreshProgressThread(10, "Obteniendo email...", "Success");

            //###--obtener email--#####
            ((IJavaScriptExecutor)athena).ExecuteScript("window.open();");
            athena.SwitchTo().Window(athena.WindowHandles.Last());
            Thread.Sleep(300);
            athena.Url = "https://www.abandonmail.com/es";
            Thread.Sleep(5000);

            if (tiempoElemento(By.XPath("//*[@id='randombtn']")))
            {
                athena.FindElement(By.XPath("//*[@id='randombtn']")).Click();
                Thread.Sleep(1000);
            }
            else
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #13, Reiniciando proceso...", "Success");
                Restart();
            }

            if (tiempoElemento(By.XPath("//*[@id='emailtouse']")))
            {
                Email = athena.FindElement(By.XPath("//*[@id='emailtouse']")).GetAttribute("value");
                Thread.Sleep(1000);
            }
            else
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #13, Reiniciando proceso...", "Success");
                Restart();
            }

            Thread.Sleep(3000);

            athena.SwitchTo().Window(athena.WindowHandles.First());



        }


        private void edad()
        {
 
            ExecuteRefreshProgressThread(40, "Zona vip...", "Success");
            var fmes = new SelectElement(athena.FindElement(By.Id("select-birthday-month")));
            fmes.SelectByValue(RandomNumber(1, 10).ToString());
            Thread.Sleep(800);
            var fdia = new SelectElement(athena.FindElement(By.Id("select-birthday-date")));
            fdia.SelectByText(RandomNumber(1, 20).ToString());
            Thread.Sleep(2000);

            if (IsElementPresent(By.Id("post-reg-submit")))
            {
                Thread.Sleep(2000);
                athena.FindElement(By.Id("post-reg-submit")).Click();
            }
            else
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #13, Reiniciando proceso...", "Success");
                Restart();
            }

            if (tiempoElemento(By.Id("lastName")))
            {
                datosFake();

            }
        }

        private void datosFake()
        {
            ExecuteRefreshProgressThread(80, "Direccion de envio...", "Success");

            athena.FindElement(By.Id("lastName")).SendKeys(FirstName);
            Thread.Sleep(2000);
            athena.FindElement(By.Id("addressLine1")).SendKeys(Address);
            Thread.Sleep(2000);
            var country = new SelectElement(athena.FindElement(By.Id("addressCountryCode")));
            Thread.Sleep(2000);
            country.SelectByValue("US");
            Thread.Sleep(2000);
            athena.FindElement(By.Id("city")).SendKeys("NEW YORK");
            Thread.Sleep(2000);
            var estado = new SelectElement(athena.FindElement(By.Id("addressState")));
            estado.SelectByValue("NY");
            Thread.Sleep(1000);
            athena.FindElement(By.Id("postalCode")).SendKeys("10001");
            athena.FindElement(By.Id("phoneNumber")).SendKeys(Phone);
            Thread.Sleep(1000);
            athena.FindElement(By.Id("indDefault")).Click();
            Thread.Sleep(1000);
            athena.FindElement(By.Id("save")).Submit();

            Thread.Sleep(3000);
            if (tiempoElemento(By.XPath("//input[contains(@data-at,'continueToPaymentOptions')]")))
            {
                athena.FindElement(By.XPath("//input[contains(@data-at,'continueToPaymentOptions')]")).Click();
            }
            else
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #14, Reiniciando proceso...", "Success");
                Restart();
            }
            Thread.Sleep(2000);

            if (tiempoElemento(By.Id("ccnumber")))
            {
                LastProccess();
            }
            else
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #15, Reiniciando proceso...", "Success");
                Restart();
            }
        }


        private void LastProccess()
        {
            try
            {
                int limitDie = 1;
                int num = 0;
                while (num < CardsList.Count() )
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

                    Pay(list[0], list[1], list[2]);

                    if (Confirmation())
                    {
                        ExecuteReduceCardsThread(cards);
                        ExecuteLiveCardThread(text);
                        CardsList.Remove(CardsList[num]);

                        Thread.Sleep(800);
                        if (CardsList.Count() > 0)
                        {
                            GoToBag();
                        }

                    }
                    else
                    {
                        ExecuteReduceCardsThread(cards);
                        ExecuteDieCardThread(text);
                        CardsList.Remove(CardsList[num]);
                        Thread.Sleep(800);
                        if (limitDie < 3)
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
            catch (ArgumentOutOfRangeException) { }
            //catch (Exception)
            //{

            //    ExecuteRefreshProgressThread(1, "ERROR Athenea #99, Reiniciando proceso...", "Success");
            //    Restart();

            //}
        }

        private void Pay(string number, string month, string year)
        {

            ExecuteRefreshProgressThread(90, "Añadiendo tarjeta: " + number, "Success");


            athena.FindElement(By.Id("ccnumber")).SendKeys(number);

            Thread.Sleep(1000);
            var mes = new SelectElement(athena.FindElement(By.Name("creditCardViewBean.expirationMonth")));
            //MessageBox.Show(Int16.Parse(month).ToString());
            Thread.Sleep(2000);
            mes.SelectByText(Int16.Parse(month).ToString());
            Thread.Sleep(2000);
            var anio = new SelectElement(athena.FindElement(By.Name("creditCardViewBean.expirationYear")));
            anio.SelectByText(year);
            Thread.Sleep(2000);
            athena.FindElement(By.Id("continue")).Click();
            Thread.Sleep(3000);
            if (tiempoElemento(By.Id("finalizeOrder")))
            {
                athena.FindElement(By.Id("finalizeOrder")).Click();
            }
            else
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA  #16, Reiniciando proceso...", "Success");
                Restart();
            }



            Thread.Sleep(1000);



        }





        private bool IsElementPresent(By by)
        {
            try
            {
                //BAJAR EL TIEMPO DEL GATE
                Thread.Sleep(1000);
                athena.FindElement(by);
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private bool Confirmation()
        {
            string estado = "";
            bool resp = false;
            int tiempo = 30;
            while (estado == "")
            {
                if (tiempo > 0)
                {
                    if (IsElementPresent(By.XPath("//*[@id='confirm']/div[2]/div[1]")))
                    {

                        estado = "dead";
                    }

                    if (IsElementPresent(By.CssSelector("#content > div.page-order-confirmation.margin-top")))
                    {
                        IWebElement element = athena.ElementVisible(By.CssSelector("#content > div.page-order-confirmation.margin-top"), "Live");
                        if (element.IsNotNull())
                        {
                            estado = "live";
                        }
                    }
                }
                else
                {
                    estado = "error";
                }
                tiempo--;

            }

            if (estado == "error")
            {
                ExecuteRefreshProgressThread(1, "ERROR ATHENEA #18, Reiniciando proceso...", "Success");
                Thread.Sleep(1000);
                Restart();
                return false;
            }

            if (estado.Trim() == "dead")
            {
                Thread.Sleep(1000);
                athena.FindElement(By.XPath("//*[@id='submitOrderForm']/div[1]/div/div[2]/div[1]/a")).Click();
                Thread.Sleep(2000);
                if (tiempoElemento(By.Id("addCreditCardButton")))
                {
                    athena.FindElement(By.Id("addCreditCardButton")).Click();
                }
                else
                {
                    ExecuteRefreshProgressThread(1, "ERROR ATHENEA #17, Reiniciando proceso...", "Success");
                    Thread.Sleep(1000);
                    Restart();
                    return false;
                }
                Thread.Sleep(1000);
                if (tiempoElemento(By.Id("ccnumber")))
                {
                    ExecuteRefreshProgressThread(100, "DIE...", "Success");
                    Thread.Sleep(1000);
                    return false;
                }
                else
                {
                    ExecuteRefreshProgressThread(1, "ERROR ATHENEA #18, Reiniciando proceso...", "Success");
                    Thread.Sleep(1000);
                    Restart();
                    return false;
                }
            }



            if (estado == "live")
            {
                ExecuteRefreshProgressThread(100, "LIVE...", "Success");
                Thread.Sleep(1000);
                return true;
            }

            return false;

        }


        private void PreparedForNewCard(IWebElement webElement)
        {
            try
            {
                webElement.Click();
            }
            catch (NoSuchElementException) { /*throw;*/ }
            catch (StaleElementReferenceException) { /*throw;*/ }
            catch (WebDriverException) { /*throw;*/ }
            catch (NullReferenceException) { /*throw;*/ }

            IWebElement _webElement = athena.ElementVisible(By.Id("addCreditCardButton"));
            if (_webElement.IsNotNull())
            {
                AddNewCard(_webElement);
            }
        }


        private void AddNewCard(IWebElement webElement)
        {
            try
            {
                webElement.Click();
            }
            catch (NoSuchElementException) { /*throw;*/ }
            catch (StaleElementReferenceException) { /*throw;*/ }
            catch (WebDriverException) { /*throw;*/ }
            catch (NullReferenceException) { /*throw;*/ }
        }

        private void GoToBag()
        {
            athena.Kill();
            VerifyCards();
        }

        public void ExecuteThread()
        {
            VerifyCardsThread = new Thread(VerifyCards);
            VerifyCardsThread.Start();
        }

        private void ExecuteRefreshProgressThread(int percent, string message, string typeMessage)
        {
            RefreshProgressThread = new Thread((ThreadStart)delegate
            {
                RefreshProgress(percent, message, typeMessage);
            });
            RefreshProgressThread.Start();
        }

        public void KillThread()
        {
            try
            {
                ExecuteRefreshProgressThread(0, "", "Success");
                VerifyCardsThread.Abort();
                VerifyCardsThread.Join();
                athena.Kill();
            }
            catch (NullReferenceException)
            {
            }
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
            catch (Exception ex)
            {

                Console.WriteLine(ex);
            }

        }

        public void KillLiveCardThread()
        {
            try
            {
                StateCardsThread.Abort();
                StateCardsThread.Join();
            }
            catch (NullReferenceException)
            {
            }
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
            catch (NullReferenceException)
            {
            }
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
            catch (Exception ex)
            {

                Console.WriteLine(ex);
            }

        }

        public void KillReduceCardsThread()
        {
            try
            {
                ReduceCardsThread.Abort();
                ReduceCardsThread.Join();
            }
            catch (NullReferenceException) { }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
        private void RefreshProgress(int percent, string message, string typeMessage)
        {
            try
            {
                this.RefreshProgressComplete(percent, message, typeMessage);
            }
            catch (NullReferenceException) {/*throw;*/ }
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

       
    }
}