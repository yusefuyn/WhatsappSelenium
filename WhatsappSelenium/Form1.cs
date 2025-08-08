using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System.CodeDom.Compiler;
using System.Reflection.Emit;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.Design.AxImporter;

namespace WhatsappSelenium
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        IWebDriver driver;
        List<Message> messages = new List<Message>();
        CancellationTokenSource _cts = new CancellationTokenSource();

        void UpdateMessageCountLabel()
        {
            if (messages.Count == 0)
                label3.Text = "Beklemede !";

            myLabel.Text = $"Mesaj sayýsý: {messages.Count}";
        }
        //wcf ?
        void AddNewMessage(Message message)
        {
            lock (messages)
            {
                messages.Add(message);
                UpdateMessageCountLabel();
            }
        }

        private void Navigate(string uri) { 
            driver.Navigate().GoToUrl(uri);
            label3.Text = $"Yönleniyor ! -> {uri}";
        }


        private async void Form1_Load(object sender, EventArgs e)
        {
            var options = new ChromeOptions();
            options.AddArgument("--user-data-dir=C:\\ChromeProfiles\\WhatsAppProfile");
            driver = new ChromeDriver(options);
            Navigate("https://web.whatsapp.com/");
            await WaitForPageToLoadAsync(driver);

            _ = StartMessageLoopAsync(_cts.Token); 
        }
        private async Task StartMessageLoopAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                if (messages.Count > 0)
                {
                    Message item = null;

                    lock (messages)
                    {
                        item = messages[0];
                    }

                    try
                    {
                        if (item.Type == MessageEnum.File)
                        {
                            Navigate($"https://web.whatsapp.com/send?phone={item.Number}");
                            await WaitForPageToLoadAsyncAndLoadAndSendFile(driver, item.Text);

                        }
                        if (item.Type == MessageEnum.Text)
                        {
                            Navigate($"https://web.whatsapp.com/send?phone={item.Number}" +
                                  $"&text={Uri.EscapeDataString(item.Text)}");
                            await WaitForPageToLoadAsyncAndSend(driver);
                        }

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Gönderim hatasý: {ex.Message}");
                    }
                }

                await Task.Delay(3000); 
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var number = textBox1.Text.Trim();
            var text = textBox2.Text.Trim();
            var ss = comboBox1.SelectedItem?.ToString();
            MessageEnum type = (MessageEnum)Enum.Parse(typeof(MessageEnum), ss);
            if (!string.IsNullOrWhiteSpace(number) && !string.IsNullOrWhiteSpace(text))
            {
                lock (messages)
                {
                    AddNewMessage(new Message { Number = number, Text = text, Type = type });
                }
            }
        }

        public async Task WaitForPageToLoadAsync(IWebDriver driver, int timeoutSeconds = 30)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));

            wait.Until(d =>
            {
                try
                {
                    var element = d.FindElement(By.XPath("//*[@id=\"unread-filter\"]/div/div"));
                    return element.Displayed;
                }
                catch (NoSuchElementException)
                {
                    return false;
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
        }

        public async Task WaitForPageToLoadAsyncAndLoadAndSendFile(IWebDriver driver, string Path, int timeoutSeconds = 30)
        {
            var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
            var token = cancellationTokenSource.Token;

            try
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        var readyState = ((IJavaScriptExecutor)driver)
                            .ExecuteScript("return document.readyState")
                            .ToString();

                        if (readyState.Equals("complete", StringComparison.OrdinalIgnoreCase))
                        {
                            await Task.Delay(3000);
                            Clipboard.SetFileDropList(new System.Collections.Specialized.StringCollection() { Path });
                            label3.Text = $"Dosya hafýzaya alýndý ! -> {Path}";
                            await Task.Delay(2000);


                            Actions actions = new Actions(driver);

                            driver.FindElement(By.XPath("//*[@id=\"main\"]/footer/div[1]/div/span/div/div[2]/div/div[3]/div[1]")).Click();
                            driver.SwitchTo().Window(driver.CurrentWindowHandle);
                            Thread.Sleep(500);
                            label3.Text = $"Dosya tarayýcýya yüklendi ! -> {Path}";
                            actions
                                .KeyDown(OpenQA.Selenium.Keys.Control)
                                .SendKeys("v")
                                .KeyUp(OpenQA.Selenium.Keys.Control)
                                .Perform();

                            await Task.Delay(2000);

                            actions
                                .KeyDown(OpenQA.Selenium.Keys.Enter)
                                .KeyUp(OpenQA.Selenium.Keys.Enter)
                                .Perform();
                            label3.Text = $"Dosya gönderiliyor ! -> {Path}";
                            await Task.Delay(1000);

                            lock (messages)
                            {
                                messages.RemoveAt(0);
                                UpdateMessageCountLabel();
                                break;
                            }
                        }

                    }
                    catch
                    {
                        // DOM hazýr deðilse burada patlayabilir, bekleyip devam edeceðiz
                    }

                    await Task.Delay(250, token);
                }
            }
            catch (TaskCanceledException)
            {
                throw new TimeoutException("Sayfa yükleme süresi aþýldý.");
            }
        }


        public async Task WaitForPageToLoadAsyncAndSend(IWebDriver driver, int timeoutSeconds = 30)
        {
            var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
            var token = cancellationTokenSource.Token;

            try
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        var readyState = ((IJavaScriptExecutor)driver)
                            .ExecuteScript("return document.readyState")
                            .ToString();

                        if (readyState.Equals("complete", StringComparison.OrdinalIgnoreCase))
                        {
                            await Task.Delay(3000);
                            var sendButton = driver.FindElement(By.XPath("//*[@id=\"main\"]/footer/div[1]/div/span/div/div[2]/div/div[4]/button"));
                            await Task.Delay(1000);
                            label3.Text = $"Mesaj gönderiliyor !";
                            sendButton.Click();
                            await Task.Delay(1000);

                            lock (messages)
                            {
                                messages.RemoveAt(0);
                                UpdateMessageCountLabel();

                                break;
                            }
                        }

                    }
                    catch
                    {
                        
                    }

                    await Task.Delay(250, token); 
                }
            }
            catch (TaskCanceledException)
            {
                throw new TimeoutException("Sayfa yükleme süresi aþýldý.");
            }
        }
    }

    public class Message
    {
        public string Number { get; set; }
        public string Text { get; set; }
        public MessageEnum Type { get; set; }
    }

    public enum MessageEnum
    {
        File,
        Text
    }
}
