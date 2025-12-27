using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.IO;

namespace SAP_Crystal_Report.Services
{
    public class CrystalReportService
    {
        public byte[] GeneratePdf(ReportDocument report)
        {
            try
            { 
                using (Stream stream = report.ExportToStream(ExportFormatType.PortableDocFormat))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        stream.CopyTo(ms);
                        return ms.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                 throw new ApplicationException("Error generating Crystal Report PDF.", ex);
            }
            finally
            {
                report.Close();
                report.Dispose();
            }
        }
    }
}
