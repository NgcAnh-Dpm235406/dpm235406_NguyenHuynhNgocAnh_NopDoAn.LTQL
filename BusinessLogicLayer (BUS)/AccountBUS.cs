using QLKS1.DAO;
using QLKS1.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKS1.PUS
{
    internal class AccountBUS
    {
        public AccountDTO CheckLogin(string user, string pass)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                return null;
            }
            return AccountDAO.Instance.Login(user, pass);
        }
    }
}
