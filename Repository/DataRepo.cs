using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

        public bool InsertScanline(Scanline info)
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
                new ParmStruct("@IsQc", SqlDbType.Bit, 0, info.IsQC, ParameterDirection.Input)
            };

            return db.SendData("spInsertScanline", parms) > 0;
        }

        public bool InsertQC(QualityControl info)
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
                new ParmStruct("@Time", SqlDbType.VarChar, 50, info.Time, ParameterDirection.Input)
            };

            return db.SendData("spInsertQCRecord", parms) > 0;
        }
    }
}
