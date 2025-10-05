using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClinicBusinessLayer;

namespace ClinicManegmentSystem
{
    public  class UserGlobale
    {
        public static clsUser GlobalUser1;



        public static bool CheckPermission(int Permission)
        {
            if (UserGlobale.GlobalUser1.Permission == -1)
            {
                return true;
            }

            if (Permission == (UserGlobale.GlobalUser1.Permission & Permission))
            {
                return true;
            }
            else
            {
                return false;
            }

        }

    }

   
}
