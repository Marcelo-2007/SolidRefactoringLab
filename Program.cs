using System;

namespace SolidRefactoringLab
{
    // 1. INTERFACE: Defines the formatting contract
    public interface IReportFormatter
    {
        void FormatReport();
    }

    // 2. PDF FORMATTER
    public class PdfFormatter : IReportFormatter
    {
        public void FormatReport()
        {
            Console.WriteLine("Formatting report as a PDF...");
        }
    }

    // 3. WORD FORMATTER
    public class WordFormatter : IReportFormatter
    {
        public void FormatReport()
        {
            Console.WriteLine("Formatting report as a Word Document...");
        }
    }

    // 4. PLAIN TEXT FORMATTER
    public class PlainTextFormatter : IReportFormatter
    {
        public void FormatReport()
        {
            Console.WriteLine("Formatting report as plain text...");
        }
    }

    // 5. REPORT MANAGER: Handles report formatting only
    public class ReportManager
    {
        private readonly IReportFormatter _formatter;

        public ReportManager(IReportFormatter formatter)
        {
            _formatter = formatter;
        }

        public void GenerateReport()
        {
            _formatter.FormatReport();
        }
    }

    // 6. REPORT SAVER: Handles file saving only
    public class ReportSaver
    {
        public void SaveToFile(string filename)
        {
            Console.WriteLine($"Saving report data to {filename}...");
        }
    }

    // 7. MAIN PROGRAM
    class Program
    {
        static void Main(string[] args)
        {
            IReportFormatter formatter = new PdfFormatter();

            ReportManager manager = new ReportManager(formatter);
            ReportSaver saver = new ReportSaver();

            manager.GenerateReport();
            saver.SaveToFile("Q1_Report.pdf");
        }
    }
}
