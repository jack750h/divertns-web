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
    public class PickupController : Controller
    {
        private readonly DataService service = new DataService();
        public ActionResult Index()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.ReportViewer = GenerateScanlineReport(service.GetTodaysScanlines());

            return View();
        }

        public ActionResult SearchByDriver()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }

        [HttpPost]
        public ActionResult SearchByDriver(string idCard)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(idCard) || string.IsNullOrWhiteSpace(idCard))
            {
                ViewBag.ReportViewer = GenerateScanlineReport(service.GetTodaysScanlines());
                ViewBag.Msg = "Driver ID Card cannot be blank!";
                return View();
            }

            ViewBag.ReportViewer = GenerateScanlineReport(service.GetScanlinesByDriver(idCard));

            return View("Index");
        }

        public ActionResult SearchByDepot()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }

        [HttpPost]
        public ActionResult SearchByDepot(string depotCard)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(depotCard) || string.IsNullOrWhiteSpace(depotCard))
            {
                ViewBag.ReportViewer = GenerateScanlineReport(service.GetTodaysScanlines());
                ViewBag.Msg = "Depot Card cannot be blank!";
                return View();
            }

            ViewBag.ReportViewer = GenerateScanlineReport(service.GetScanlinesByDepot(depotCard));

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

            ViewBag.ReportViewer = GenerateScanlineReport(service.GetTodaysScanlines());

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

            ViewBag.ReportViewer = GenerateScanlineReport(service.GetScanlinesByDates(start.Value, end.Value));

            return View("Index");
        }

        public ActionResult SearchByTag()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }

        [HttpPost]
        public ActionResult SearchByTag(string tagNumber)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(tagNumber) || string.IsNullOrWhiteSpace(tagNumber))
            {
                ViewBag.ReportViewer = GenerateScanlineReport(service.GetTodaysScanlines());
                ViewBag.Msg = "Tag Number cannot be blank!";
                return View();
            }

            ViewBag.ReportViewer = GenerateScanlineReport(service.GetScanlinesByTagNumber(tagNumber));

            return View("Index");
        }

        private ReportViewer GenerateScanlineReport(List<Scanline> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            ViewBag.Count = info.Count();

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ScanlineReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ScanlineInfo", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", DateTime.Now.ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(genDateTime);

            return reportViewer;
        }
    }
}