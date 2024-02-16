using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class QCRepo
    {
        private readonly DataAccess db;

        public QCRepo()
        {
            db = new DataAccess();
        }

        public List<QualityControl> GetQualityControlRecords()
        {
            List<QualityControl> info = new List<QualityControl>();

            DataTable dt = db.GetData("spGetQCRecords");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateQualityControlObj(row));
            }

            return info;
        }

        private static QualityControl PopulateQualityControlObj(DataRow row)
        {
            return new QualityControl
            {
                ContainerNumber = row["ContainerNumber"].ToString(),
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
    }
}
