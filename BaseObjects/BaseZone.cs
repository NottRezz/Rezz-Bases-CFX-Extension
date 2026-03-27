using CitizenFX.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rezz_Bases_Server.BaseObjects
{
    internal class BaseZone
    {
        public int BaseId { get; set; }
        public string OwnerName { get; set; }
        public string OwnerId { get; set; }
        public Dictionary<string, BasePermissions> BaseAccess { get; set; } = new Dictionary<string, BasePermissions>();
        public string BaseName { get; set; }
        public Dictionary<int, BaseModule> Modules { get; set; } = new Dictionary<int, BaseModule>();
        public Vector3 BaseCoords {  get; set; }
        public int BaseRadius { get; set; }

        public BaseZone(int baseId, string ownerName, string baseAccess, string baseName, Vector3 baseCoords, int baseRadius)
        {
            BaseId = baseId;
            OwnerName = ownerName;
            BaseName = baseName;
            BaseCoords = baseCoords;
            BaseRadius = baseRadius;
        }

        public void AddModule(BaseModule module)
        {
            Modules[module.ModuleId] = module;
        }

        public void CheckMemberStatus()
        {
            // Checks if owner or any party members are online
        }

    }
}
