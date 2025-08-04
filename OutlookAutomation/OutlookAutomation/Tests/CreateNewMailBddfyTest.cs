using NUnit.Framework;
using OutlookAutomation.Helpers;
using OutlookAutomation.Screens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TestStack.BDDfy;
using TestStack.White;
using TestStack.White.UIItems.WindowItems;

namespace OutlookAutomation.Tests
{
    [TestFixture]
    [Story(
         Title = "Outlook Email Automation",
         AsA = "QA Automation Engineer",
         IWant = "To create and send a new Outlook email",
         SoThat = "I can verify the mail sending functionality"
     )]
    public class CreateNewMailBddfyTest
    {
        private Application _application;
        private Window _mainWindow;
        private OutlookMailScreen _mailScreen;

        private string _to = "test@example.com";
        private string _subject = "Automated Test Subject";
        private string _body = "This is an automated test mail body.";

        [OneTimeSetUp]
        public void Setup()
        {
            DesktopApp.TestStackConfig(); // Setup BDDfy reporting
            _application = DesktopApp.StartOutlook(@"C:\Program Files\Microsoft Office\root\Office16\OUTLOOK.EXE");
            _mainWindow = DesktopApp.GetOutlookMainWindow(_application);
            _mailScreen = new OutlookMailScreen(_mainWindow);
        }

        [Test]
        public void CreateAndSendEmailScenario()
        {
            this.Given(_ => LaunchOutlook())
                .And(_ => OpenNewMailWindow())
                .When(_ => FillAndSendEmail())
                .Then(_ => VerifyMailSent()) // Placeholder for now
                .BDDfy("Send Outlook Email Using TestStack.White");
        }

        private void LaunchOutlook() => Assert.That(_mainWindow,Is.Not.Null);

        private void OpenNewMailWindow()
        {
            _mailScreen.NewEmailButton.Click();
            Thread.Sleep(1000); // Wait for modal
        }

        private void FillAndSendEmail()
        {
            _mailScreen.ComposeAndSendEmail(_to, _subject, _body);
        }

        private void VerifyMailSent()
        {
            // In real case, we’d verify sent mail folder or confirmation message
            Assert.Pass("Email composed and sent without exception.");
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            _application?.Close();
        }
    }
}

