using CrystalDecisions.CrystalReports.Engine;
using SAP_Crystal_Report.Services;
using System.Collections.Generic;
using System.Web;
using System.Data;

namespace SAP_Crystal_Report.DataAccess
{
    public class GenrateReportPDF
    {

        public byte[] TestReport(string reportName, string CardCode, string GstNo, string CardType, string FromDate, string ToDate)
        {
            CrystalReportService CRS = new CrystalReportService();
            SQL_DB SQL = new SQL_DB(); 

            string reportPath = HttpContext.Current.Server.MapPath($"~/Report/{reportName}.rpt");

            ReportDocument report = new ReportDocument();
            report.Load(reportPath);

            var parameters = new Dictionary<string, object>
            {
                { "@BPCODE",CardCode},
                { "@GSTIN",GstNo},
                { "@FDATE",FromDate},
                { "@TODATE",ToDate},
                { "@CARDTYP",CardType}
            };

            DataSet ds = SQL.SapExecuteProcDataset(
                parameters,
                "CALL \"**DB**\".\"Get_BPLedgerData_mainreport\"(?, ?, ?, ?, ?)"
            );

            report.Database.Tables[0].SetDataSource(ds.Tables[0]);
            report.Database.Tables[1].SetDataSource(ds.Tables[1]);

            byte[] pdf = CRS.GeneratePdf(report);
            return pdf;
        }

        public byte[] BP_Ledger(string CardCode, string GstNo, string CardType, string FromDate, string ToDate)
        {

            CrystalReportService CRS = new CrystalReportService();
            SQL_DB SQL = new SQL_DB();

            string reportPath = HttpContext.Current.Server.MapPath($"~/Report/BP_Ledger.rpt");

            ReportDocument report = new ReportDocument();
            report.Load(reportPath);

            var parameters = new Dictionary<string, object>
            {
                { "@BPCODE",CardCode},
                { "@GSTIN",GstNo == null ? ""  : GstNo},
                { "@FDATE",FromDate},
                { "@TODATE",ToDate},
                { "@CARDTYP",CardType}
            };

            DataSet ds = SQL.SapExecuteProcDataset(
                parameters,
                "CALL \"**DB**\".\"Get_BPLedgerData_mainreport\"(?, ?, ?, ?, ?)"
            );

            report.Database.Tables[0].SetDataSource(ds.Tables[0]);
            report.Subreports[0].Database.Tables[0].SetDataSource(ds.Tables[1]);

            byte[] pdf = CRS.GeneratePdf(report);
            return pdf;
        }
    }
}
