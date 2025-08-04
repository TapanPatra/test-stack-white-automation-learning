using TestStack.BDDfy;
using TestStack.BDDfy.Configuration;
using TestStack.BDDfy.Reporters.Html;
using System;
using System.IO;

namespace OutlookAutomation.Reports
{
    public class ReportConfig : DefaultHtmlReportConfiguration
    {
        public override string OutputFileName => "OutlookAutomationReport.html";

        public override string OutputPath => @"\\..\AutomationReports";

        public override string ReportHeader => "Outlook Automation BDDfy Report - " + DateTime.Now;

        public override bool RunsOn(Story story) =>
            story.Metadata.Type.Namespace != null && story.Metadata.Type.Namespace.StartsWith("OutlookAutomation");

        public static void ConfigureBddfyReporters()
        {
            Configurator.BatchProcessors.Add(new HtmlReporter(new ReportConfig()));
            Configurator.Processors.ConsoleReport.Enable();
            Configurator.Processors.TestRunner.Enable();
        }
    }
}
