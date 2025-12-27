using System.Web.Mvc;
using SAP_Crystal_Report.DataAccess;
//using System.Web.Http.Cors;

namespace SAP_Crystal_Report.Controllers
{
    public class ReportsController : Controller
    {
        GenrateReportPDF GenPDF = new GenrateReportPDF();
        // GET: Reports
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetPDF(string reportName, string CardCode, string GstNo, string CardType, string FromDate, string ToDate)
        {
            var Pdf = GenPDF.TestReport(reportName, CardCode, GstNo, CardType, FromDate, ToDate);
            return File(Pdf, "application/pdf");
        }

        [HttpPost]
        public ActionResult BP_Ledger(string CardCode, string GstNo, string CardType, string FromDate, string ToDate)
        {
            var Pdf = GenPDF.BP_Ledger(CardCode, GstNo, CardType, FromDate, ToDate);
            return File(Pdf, "application/pdf");
        }
    }
}