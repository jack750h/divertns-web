using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;
using static Repository.DataRepo;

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

        public int InitializeUpload(int recordCount, string deviceId)
        {
            return repo.InitializeUpload(recordCount, deviceId);
        }

        public bool ValidateUpload(int uploadID, int uploadedCount)
        {
            return repo.ValidateUpload(uploadID, uploadedCount);
        }

        public void MarkUploadComplete(int uploadID)
        {
            repo.MarkUploadComplete(uploadID);
        }

        public void MarkUploadIncomplete(int uploadID)
        {
            repo.MarkUploadIncomplete(uploadID);
        }

        public InsertResult InsertScanline(int uploadID, Scanline info)
        {
            return repo.InsertScanline(uploadID, info);
        }

        public InsertResult InsertQC(int uploadID, QualityControl info)
        {
            return repo.InsertQC(uploadID, info);
        }

        public InsertResult InsertQCE(int uploadID, QCE info)
        {
            return repo.InsertQCE(uploadID, info);
        }

        public InsertResult InsertReceiving(int uploadID, Receiving info)
        {
            return repo.InsertReceiving(uploadID, info);
        }

        public InsertResult InsertShipping(int uploadID, Shipping info)
        {
            return repo.InsertShipping(uploadID, info);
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
