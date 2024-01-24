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

            ViewBag.ReportViewer = GenerateScanlineReport(service.GetTodaysScanlines(), "Driver Pickup");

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
                ViewBag.ReportViewer = GenerateScanlineReport(service.GetTodaysScanlines(), "Driver Pickup");
                ViewBag.Msg = "Driver ID Card cannot be blank!";
                return View();
            }

            ViewBag.ReportViewer = GenerateScanlineReport(service.GetScanlinesByDriver(idCard), "Driver Pickup by Driver ID");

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
                ViewBag.ReportViewer = GenerateScanlineReport(service.GetTodaysScanlines(), "Driver Pickup");
                ViewBag.Msg = "Depot Card cannot be blank!";
                return View();
            }

            ViewBag.ReportViewer = GenerateScanlineReport(service.GetScanlinesByDepot(depotCard), "Driver Pickup by Depot Card");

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

            ViewBag.ReportViewer = GenerateScanlineReport(service.GetTodaysScanlines(), "Driver Pickup");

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

            ViewBag.ReportViewer = GenerateScanlineReport(service.GetScanlinesByDates(start.Value, end.Value), "Driver Pickup by Dates");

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
                ViewBag.ReportViewer = GenerateScanlineReport(service.GetTodaysScanlines(), "Driver Pickup");
                ViewBag.Msg = "Tag Number cannot be blank!";
                return View();
            }

            ViewBag.ReportViewer = GenerateScanlineReport(service.GetScanlinesByTagNumber(tagNumber), "Driver Pickup by Tag Number");

            return View("Index");
        }

        public ActionResult RejectedRecords()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");


            ViewBag.ReportViewer = GenerateScanlineReport(service.GetRejectedRecords(), "Rejected Records");

            return View("Index");
        }

        public ActionResult ManageLCs()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetCompactionLCs());
        }

        public ActionResult AddLC()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(new LC());
        }

        [HttpPost]
        public ActionResult AddLC(LC info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.LCNumber) || string.IsNullOrWhiteSpace(info.LCNumber) || info.LCNumber.Length > 8)
            {
                ViewBag.Msg = "LC Number is required!";
                return View(info);
            }
            if (service.DoesLCExist(info.LCNumber) > 0)
            {
                ViewBag.Msg = "That LC Number already exists!";
                return View(info);
            }
            if (!service.AddLC(info.LCNumber))
            {
                ViewBag.Msg = "There was a problem creating that LC, please screenshot this entire page and submit a ticket at: https://advateksupport.azurewebsites.net/Home/";
                return View(info);
            }

            return RedirectToAction("ManageLCs");
        }

        public ActionResult DeleteLC(string lcNumber)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.DeleteLC(lcNumber);

            return RedirectToAction("ManageLCs");
        }

        private ReportViewer GenerateScanlineReport(List<Scanline> info, string name)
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
            ReportParameter reportName = new ReportParameter("reportName", name);
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(reportName);

            return reportViewer;
        }
    }
}