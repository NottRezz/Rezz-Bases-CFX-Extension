using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rezz_Bases_Server.BaseObjects
{
    internal class BasePermissions
    {
        public string PlayerName { get; set; }
        public string PlayerId { get; set; }
        public string UserName { get; set; }
        public int PermissionLevel { get; set; }
    }
}
