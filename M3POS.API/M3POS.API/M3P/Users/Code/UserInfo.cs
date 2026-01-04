using M3.Dal.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace M3.API.M3P.Users
{
    public class UserInfo
    {
        public const int ValidTime_Mins = 20;

        public int Key { get; set; } = DalConst.KEY_UNDEFINED;
        public string Token { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool IsContactNumberVerified { get; set; }
        public DateTime LastUpdatedTime { get; set; } = DateTime.Now;

        public bool IsTokenValid(string token)
        {
            DateTime validTime = LastUpdatedTime.AddMinutes(ValidTime_Mins);
            return token == Token && validTime.CompareTo(DateTime.Now) >= 0;
        }
    }
}
