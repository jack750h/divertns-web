using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class DataRepo
    {
        private readonly DataAccess db;

        public DataRepo()
        {
            db = new DataAccess();
        }

        public bool UploadDatabase(string jsonContent)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@JsonContent", SqlDbType.NVarChar, 0, jsonContent, ParameterDirection.Input)
            };

            return db.SendData("spUploadDatabase", parms) > 0;
        }

        public int InitializeUpload(int recordCount, string deviceId)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@RecordCount", SqlDbType.Int, 0, recordCount, ParameterDirection.Input),
                new ParmStruct("@DeviceID", SqlDbType.VarChar, 0, deviceId, ParameterDirection.Input),
                new ParmStruct("@UploadID", SqlDbType.Int, 0, 0, ParameterDirection.Output)
            };

            db.SendData("spInitializeUpload", parms);

            return (int)parms.Where(x => x.Name == "@UploadID").FirstOrDefault().Value;
        }

        public bool ValidateUpload(int uploadID, int uploadedCount)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            int expectedUpload = Convert.ToInt32(db.GetValue("spValidateUpload", parms));

            return (expectedUpload == uploadedCount);
        }

        public void MarkUploadComplete(int uploadID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            db.SendData("spMarkUploadComplete", parms);
        }

        public void MarkUploadIncomplete(int uploadID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            db.SendData("spMarkUploadIncomplete", parms);
        }

        public InsertResult InsertScanline(int uploadID, Scanline info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@TagNumber", SqlDbType.VarChar, 50, info.TagNumber, ParameterDirection.Input),
                new ParmStruct("@QCTagNumber", SqlDbType.VarChar, 50, info.QCTagNumber, ParameterDirection.Input),
                new ParmStruct("@Prefix", SqlDbType.VarChar, 50, info.Prefix, ParameterDirection.Input),
                new ParmStruct("@IDCode", SqlDbType.VarChar, 50, info.IDCode, ParameterDirection.Input),
                new ParmStruct("@DriverInitials", SqlDbType.VarChar, 50, info.DriverInitials, ParameterDirection.Input),
                new ParmStruct("@TrailerNumber", SqlDbType.VarChar, 50, info.TrailerNumber, ParameterDirection.Input),
                new ParmStruct("@DepotCard", SqlDbType.VarChar, 50, info.DepotCard, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.VarChar, 50, info.ProductID, ParameterDirection.Input),
                new ParmStruct("@Quantity", SqlDbType.VarChar, 50, info.Quantity, ParameterDirection.Input),
                new ParmStruct("@Container", SqlDbType.VarChar, 50, info.Container, ParameterDirection.Input),
                new ParmStruct("@Date", SqlDbType.VarChar, 50, info.Date, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.VarChar, 50, info.Time, ParameterDirection.Input),
                new ParmStruct("@Type", SqlDbType.VarChar, 50, info.Type, ParameterDirection.Input),
                new ParmStruct("@Rejected", SqlDbType.Bit, 0, info.Rejected, ParameterDirection.Input),
                new ParmStruct("@Printed", SqlDbType.Bit, 0, info.Printed, ParameterDirection.Input),
                new ParmStruct("@IsQc", SqlDbType.Bit, 0, info.IsQC, ParameterDirection.Input),
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            try
            {
                int rowsAffected = db.SendData("spInsertScanline", parms);
                return rowsAffected > 0 ? InsertResult.Success : InsertResult.OtherFailure;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                    return InsertResult.AlreadyExists;
                else
                    return InsertResult.OtherFailure;
            }
        }

        public InsertResult InsertReceiving(int uploadID, Receiving info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@ID", SqlDbType.Int, 0, info.ID, ParameterDirection.Input),
                new ParmStruct("@TagNumber", SqlDbType.VarChar, 50, info.TagNumber, ParameterDirection.Input),
                new ParmStruct("@Prefix", SqlDbType.VarChar, 50, info.Prefix, ParameterDirection.Input),
                new ParmStruct("@IDCode", SqlDbType.VarChar, 50, info.IDCode, ParameterDirection.Input),
                new ParmStruct("@TrailerNumber", SqlDbType.VarChar, 50, info.TrailerNumber, ParameterDirection.Input),
                new ParmStruct("@Container", SqlDbType.VarChar, 50, info.Container, ParameterDirection.Input),
                new ParmStruct("@Date", SqlDbType.VarChar, 50, info.Date, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.VarChar, 50, info.Time, ParameterDirection.Input),
                new ParmStruct("@Printed", SqlDbType.Bit, 0, info.Printed, ParameterDirection.Input),
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            try
            {
                int rowsAffected = db.SendData("spInsertReceiving", parms);
                return rowsAffected > 0 ? InsertResult.Success : InsertResult.OtherFailure;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                    return InsertResult.AlreadyExists;
                else
                    return InsertResult.OtherFailure;
            }
        }

        public InsertResult InsertShipping(int uploadID, Shipping info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@ID", SqlDbType.Int, 0, info.ID, ParameterDirection.Input),
                new ParmStruct("@TagNumber", SqlDbType.VarChar, 50, info.TagNumber, ParameterDirection.Input),
                new ParmStruct("@Prefix", SqlDbType.VarChar, 50, info.Prefix, ParameterDirection.Input),
                new ParmStruct("@IDCode", SqlDbType.VarChar, 50, info.IDCode, ParameterDirection.Input),
                new ParmStruct("@LCNumber", SqlDbType.VarChar, 50, info.LCNumber, ParameterDirection.Input),
                new ParmStruct("@BOLNumber", SqlDbType.VarChar, 50, info.BOLNumber, ParameterDirection.Input),
                new ParmStruct("@TrailerNumber", SqlDbType.VarChar, 50, info.TrailerNumber, ParameterDirection.Input),
                new ParmStruct("@Container", SqlDbType.VarChar, 50, info.Container, ParameterDirection.Input),
                new ParmStruct("@Date", SqlDbType.VarChar, 50, info.Date, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.VarChar, 50, info.Time, ParameterDirection.Input),
                new ParmStruct("@Printed", SqlDbType.Bit, 0, info.Printed, ParameterDirection.Input),
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            try
            {
                int rowsAffected = db.SendData("spInsertShipping", parms);
                return rowsAffected > 0 ? InsertResult.Success : InsertResult.OtherFailure;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                    return InsertResult.AlreadyExists;
                else
                    return InsertResult.OtherFailure;
            }
        }

        public InsertResult InsertQC(int uploadID, QualityControl info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@Container", SqlDbType.VarChar, 50, info.ContainerNumber, ParameterDirection.Input),
                new ParmStruct("@TagNumber", SqlDbType.VarChar, 50, info.TagNumber, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.VarChar, 50, info.ProductID, ParameterDirection.Input),
                new ParmStruct("@DepotCard", SqlDbType.VarChar, 50, info.DepotCard, ParameterDirection.Input),
                new ParmStruct("@Date", SqlDbType.VarChar, 50, info.Date, ParameterDirection.Input),
                new ParmStruct("@QCSeal", SqlDbType.VarChar, 50, info.QCSeal, ParameterDirection.Input),
                new ParmStruct("@IDCard", SqlDbType.VarChar, 50, info.IDCard, ParameterDirection.Input),
                new ParmStruct("@Quantity", SqlDbType.VarChar, 50, info.Quantity, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.VarChar, 50, info.Time, ParameterDirection.Input),
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            try
            {
                int rowsAffected = db.SendData("spInsertQCRecord", parms);
                return rowsAffected > 0 ? InsertResult.Success : InsertResult.OtherFailure;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                    return InsertResult.AlreadyExists;
                else
                    return InsertResult.OtherFailure;
            }
        }

        public InsertResult InsertQCE(int uploadID, QCE info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@TagNumber", SqlDbType.VarChar, 50, info.TagNumber, ParameterDirection.Input),
                new ParmStruct("@Prefix", SqlDbType.VarChar, 50, info.Prefix, ParameterDirection.Input),
                new ParmStruct("@GoodCount", SqlDbType.VarChar, 50, info.GoodCount, ParameterDirection.Input),
                new ParmStruct("@WrongProduct", SqlDbType.VarChar, 50, info.WrongProduct, ParameterDirection.Input),
                new ParmStruct("@RejectCount", SqlDbType.VarChar, 50, info.RejectCount, ParameterDirection.Input),
                new ParmStruct("@Product", SqlDbType.VarChar, 50, info.Product, ParameterDirection.Input),
                new ParmStruct("@Date", SqlDbType.VarChar, 50, info.Date, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.VarChar, 50, info.Time, ParameterDirection.Input),
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            try
            {
                int rowsAffected = db.SendData("spInsertQCERecord", parms);
                return rowsAffected > 0 ? InsertResult.Success : InsertResult.OtherFailure;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                    return InsertResult.AlreadyExists;
                throw; // Rethrow other SQL exceptions
            }
        }

        public List<QualityControl> GetQCForImport()
        {
            List<QualityControl> info = new List<QualityControl>();

            DataTable dt = db.GetData("spGetQCForImport");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateQualityControlObj(row));
            }

            return info;
        }

        public List<Receiving> GetTodaysReceiving()
        {
            List<Receiving> info = new List<Receiving>();

            DataTable dt = db.GetData("spGetTodaysReceiving");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateReceivingObj(row));
            }

            return info;
        }

        public List<Receiving> GetReceivingByReceiver(string idCode)
        {
            List<Receiving> info = new List<Receiving>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@ReceiverID", SqlDbType.VarChar, 50, idCode, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetReceivingByReceiver", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateReceivingObj(row));
            }

            return info;
        }

        public List<Receiving> GetReceivingByDates(DateTime start, DateTime end)
        {
            List<Receiving> info = new List<Receiving>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@StartDate", SqlDbType.DateTime, 0, start, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.DateTime, 0, end, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetReceivingByDates", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateReceivingObj(row));
            }

            return info;
        }

        public List<Scanline> GetTodaysScanlines()
        {
            List<Scanline> info = new List<Scanline>();

            DataTable dt = db.GetData("spGetTodaysPickups");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateScanlineObj(row));
            }

            return info;
        }

        public List<Scanline> GetScanlinesByDriver(string idCard)
        {
            List<Scanline> info = new List<Scanline>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DriverID", SqlDbType.VarChar, 50, idCard, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetPickupsByDriver", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateScanlineObj(row));
            }

            return info;
        }

        public List<Scanline> GetScanlinesByDepot(string depotCard)
        {
            List<Scanline> info = new List<Scanline>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@DepotCard", SqlDbType.VarChar, 50, depotCard, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetPickupsByDepot", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateScanlineObj(row));
            }

            return info;
        }

        public List<Scanline> GetScanlinesByDates(DateTime start, DateTime end)
        {
            List<Scanline> info = new List<Scanline>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@Start", SqlDbType.DateTime, 0, start, ParameterDirection.Input),
                new ParmStruct("@End", SqlDbType.DateTime, 0, end, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetPickupsByDates", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateScanlineObj(row));
            }

            return info;
        }

        public List<Scanline> GetScanlinesByTagNumber(string tagNumber)
        {
            List<Scanline> info = new List<Scanline>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@TagNumber", SqlDbType.VarChar, 50, tagNumber, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetPickupsByTagNumber", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateScanlineObj(row));
            }

            return info;
        }

        public List<Scanline> GetRejectedRecords()
        {
            List<Scanline> info = new List<Scanline>();

            DataTable dt = db.GetData("spGetRejectedRecords");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateScanlineObj(row));
            }

            return info;
        }

        public List<LC> GetCompactionLCs()
        {
            List<LC> info = new List<LC>();

            DataTable dt = db.GetData("spGetCompactionLCs");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(new LC { LCNumber = row["LC"].ToString() });
            }

            return info;
        }

        public int DoesLCExist(string lcNumber)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LC", SqlDbType.VarChar, 50, lcNumber, ParameterDirection.Input)
            };

            return Convert.ToInt32(db.GetValue("spDoesLCExist", parms));
        }

        public bool AddLC(string lcNumber)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LC", SqlDbType.VarChar, 50, lcNumber, ParameterDirection.Input)
            };

            return db.SendData("spAddCompactionLC", parms) > 0;
        }

        public bool DeleteLC(string lcNumber)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LC", SqlDbType.VarChar, 50, lcNumber, ParameterDirection.Input)
            };

            return db.SendData("spDeleteCompactionLC", parms) > 0;
        }

        private static Scanline PopulateScanlineObj(DataRow row)
        {
            return new Scanline
            {
                TagNumber = row["TagNumber"].ToString(),
                QCTagNumber = row["QCTagNumber"].ToString(),
                Prefix = row["Prefix"].ToString(),
                IDCode = row["IDCode"].ToString(),
                DriverInitials = row["DriverInitials"].ToString(),
                TrailerNumber = row["TrailerNumber"].ToString(),
                DepotCard = row["DepotCard"].ToString(),
                ProductID = row["ProductID"].ToString(),
                Quantity = row["Quantity"].ToString(),
                Container = row["Container"].ToString(),
                Date = row["Date"].ToString(),
                Time = row["Time"].ToString(),
                Type = row["Type"].ToString(),
                Rejected = Convert.ToBoolean(row["Rejected"]),
                Printed = Convert.ToBoolean(row["Printed"]),
                IsQC = Convert.ToBoolean(row["IsQC"])
            };
        }

        private static QualityControl PopulateQualityControlObj(DataRow row)
        {
            return new QualityControl
            {
                ContainerNumber = row["Container"].ToString(),
                TagNumber = row["TagNumber"].ToString(),
                ProductID = row["ProductID"].ToString(),
                DepotCard = row["DepotCard"].ToString(),
                Date = row["Date"].ToString(),
                QCSeal = row["QCSeal"].ToString(),
                IDCard = row["IDCard"].ToString(),
                Quantity = row["Quantity"].ToString(),
                Time = row["Time"].ToString()
            };
        }

        private static Receiving PopulateReceivingObj(DataRow row)
        {
            return new Receiving
            {
                ID = Convert.ToInt32(row["ID"]),
                TagNumber = row["TagNumber"].ToString(),
                Prefix = row["Prefix"].ToString(),
                IDCode = row["IDCode"].ToString(),
                TrailerNumber = row["TrailerNumber"].ToString(),
                Container = row["Container"].ToString(),
                Date = row["Date"].ToString(),
                Time = row["Time"].ToString()
            };
        }
    }
}
