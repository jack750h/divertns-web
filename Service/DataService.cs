using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class DataService
    {
        private readonly DataRepo repo;

        public DataService()
        {
            repo = new DataRepo();
        }

        public bool UploadDatabase(string jsonContent)
        {
            return repo.UploadDatabase(jsonContent);
        }

        public bool InsertScanline(Scanline info)
        {
            return repo.InsertScanline(info);
        }

        public bool InsertQC(QualityControl info)
        {
            return repo.InsertQC(info);
        }

        public bool InsertQCE(QCE info)
        {
            return repo.InsertQCE(info);
        }

        public bool InsertReceiving(Receiving info)
        {
            return repo.InsertReceiving(info);
        }

        public bool InsertShipping(Shipping info)
        {
            return repo.InsertShipping(info);
        }

        public List<QualityControl> GetQCForImport()
        {
            return repo.GetQCForImport();
        }

        public List<Receiving> GetTodaysReceiving()
        {
            return repo.GetTodaysReceiving();
        }

        public List<Receiving> GetReceivingByReceiver(string idCode)
        {
            return repo.GetReceivingByReceiver(idCode);
        }

        public List<Receiving> GetReceivingByDates(DateTime start, DateTime end)
        {
            return repo.GetReceivingByDates(start, end);
        }

        public List<Scanline> GetTodaysScanlines()
        {
            return repo.GetTodaysScanlines();
        }

        public List<Scanline> GetScanlinesByDriver(string idCard)
        {
            return repo.GetScanlinesByDriver(idCard);
        }

        public List<Scanline> GetScanlinesByDepot(string depotCard)
        {
            return repo.GetScanlinesByDepot(depotCard);
        }

        public List<Scanline> GetScanlinesByDates(DateTime start, DateTime end)
        {
            return repo.GetScanlinesByDates(start, end);
        }

        public List<Scanline> GetScanlinesByTagNumber(string tagNumber)
        {
            return repo.GetScanlinesByTagNumber(tagNumber);
        }

        public List<Scanline> GetRejectedRecords()
        {
            return repo.GetRejectedRecords();
        }

        public List<LC> GetCompactionLCs()
        {
            return repo.GetCompactionLCs();
        }

        public int DoesLCExist(string lcNumber)
        {
            return repo.DoesLCExist(lcNumber);
        }

        public bool AddLC(string lcNumber)
        {
            return repo.AddLC(lcNumber);
        }

        public bool DeleteLC(string lcNumber)
        {
            return repo.DeleteLC(lcNumber);
        }
    }
}
