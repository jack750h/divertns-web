using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class QCService
    {
        private readonly QCRepo repo;

        public QCService()
        {
            repo = new QCRepo();
        }

        public List<QualityControl> GetQualityControlRecords()
        {
            return repo.GetQualityControlRecords();
        }
    }
}
