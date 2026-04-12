using QLKS1.DAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKS1.PUS
{
    public class HoaDonBUS
    {
        public static DataTable LayTatCa()
        {
            return HoaDonDao.LayDanhSach();
        }
    }
}
