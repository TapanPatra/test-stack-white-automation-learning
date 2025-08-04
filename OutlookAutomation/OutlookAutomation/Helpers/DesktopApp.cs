using OutlookAutomation.Reports;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TestStack.White;
using TestStack.White.Configuration;
using TestStack.White.UIItems.WindowItems;
using TestStack.White.Utility;

namespace OutlookAutomation.Helpers
{
    public class DesktopApp : Application
    {
        public static Application StartOutlook(string path)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo(path);
            var application = AttachOrLaunch(startInfo);
            Thread.Sleep(3000);
            return application;
        }

        public static Window GetOutlookMainWindow(Application application)
        {
            return Retry.For(() =>
                application.GetWindows().First(w => w.Title.Contains("Outlook")),
                TimeSpan.FromSeconds(10));
        }

        public static void TestStackConfig()
        {
            CoreAppXmlConfiguration.Instance.WaitBasedOnHourGlass = true;
            CoreAppXmlConfiguration.Instance.BusyTimeout = 50000;
            ReportConfig.ConfigureBddfyReporters();
        }

    }
}
