using NUnit.Framework;
using OutlookAutomation.Helpers;
using OutlookAutomation.Screens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestStack.BDDfy;
using TestStack.White;
using TestStack.White.UIItems.WindowItems;

namespace OutlookAutomation.Tests
{
    [TestFixture]
    [Story(Title = "Create and Send Email in Outlook")]
    public class CreateNewMailTest
    {
        private Application _application;
        private Window _mainWindow;
        private OutlookMailScreen _mailScreen;

        [OneTimeSetUp]
        public void Setup()
        {
            _application = DesktopApp.StartOutlook(@"C:\Program Files\Microsoft Office\root\Office16\OUTLOOK.EXE");
            _mainWindow = DesktopApp.GetOutlookMainWindow(_application);
            _mailScreen = new OutlookMailScreen(_mainWindow);
        }

        [Test]
        public void Should_Create_And_Send_Mail()
        {
            _mailScreen.ComposeAndSendEmail("tapankpatro@gmail.com", "Automated Subject", "This is an automated message.");
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            _application?.Close();
        }
    }

}
