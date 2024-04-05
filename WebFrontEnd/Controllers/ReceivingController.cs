using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class ReceivingController : Controller
    {
        private readonly DataService service = new DataService();

        public ActionResult Index()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.ReportViewer = GenerateReceivingReport(service.GetTodaysReceiving(), "Receiving");

            return View();
        }

        public ActionResult SearchByReceiver()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }

        [HttpPost]
        public ActionResult SearchByReceiver(string idCard)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(idCard) || string.IsNullOrWhiteSpace(idCard))
            {
                ViewBag.ReportViewer = GenerateReceivingReport(service.GetTodaysReceiving(), "Receiving");
                ViewBag.Msg = "Receiver ID Card cannot be blank!";
                return View();
            }

            ViewBag.ReportViewer = GenerateReceivingReport(service.GetReceivingByReceiver(idCard), "Receiving by Receiver ID");

            return View("Index");
        }

        public ActionResult SearchByDates()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }

        [HttpPost]
        public ActionResult SearchByDates(DateTime? start, DateTime? end)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.ReportViewer = GenerateReceivingReport(service.GetTodaysReceiving(), "Receiving");

            if (!start.HasValue)
            {
                ViewBag.Msg = "Start Date is required!";
                return View();
            }
            if (!end.HasValue)
            {
                ViewBag.Msg = "End Date is required!";
                return View();
            }
            if (start.Value > end.Value)
            {
                ViewBag.Msg = "Start Date cannot be ahead of End Date!";
                return View();
            }

            ViewBag.ReportViewer = GenerateReceivingReport(service.GetReceivingByDates(start.Value, end.Value), "Receiving by Dates");

            return View("Index");
        }

        private ReportViewer GenerateReceivingReport(List<Receiving> info, string name)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            ViewBag.Count = info.Count();

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ReceivingReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ReceivingInfo", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", DateTime.Now.ToString("dddd, MMMM dd, yyyy"));
            ReportParameter reportName = new ReportParameter("reportName", name);
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);

            return reportViewer;
        }
    }
}