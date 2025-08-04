using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TestStack.White.UIItems;
using TestStack.White.UIItems.Finders;
using TestStack.White.UIItems.WindowItems;

namespace OutlookAutomation.Screens
{
    public class OutlookMailScreen : BaseScreen
    {
        public OutlookMailScreen(Window window) : base(window) { }

        public Button NewEmailButton => MainWindow.Get<Button>(SearchCriteria.ByText("New Email"));
        public TextBox ToTextBox => MainWindow.ModalWindow("Untitled - Message").Get<TextBox>(SearchCriteria.ByAutomationId("4101"));
        public TextBox SubjectTextBox => MainWindow.ModalWindow("Untitled - Message").Get<TextBox>(SearchCriteria.ByAutomationId("4103"));
        public TextBox BodyTextBox => MainWindow.ModalWindow("Untitled - Message").Get<TextBox>(SearchCriteria.ByClassName("RICHEDIT50W"));
        public Button SendButton => MainWindow.ModalWindow("Untitled - Message").Get<Button>(SearchCriteria.ByAutomationId("3794"));

        public void ComposeAndSendEmail(string to, string subject, string body)
        {
            NewEmailButton.Click();
            Thread.Sleep(1000);

            ToTextBox.BulkText = to;
            SubjectTextBox.BulkText = subject;
            BodyTextBox.BulkText = body;
            SendButton.Click();
        }
    }

}
