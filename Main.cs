using CitizenFX.Core;
using CitizenFX.Core.Native;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Rezz_Bases_Client.Utility;

namespace Rezz_Bases_Client
{
    public class Main : BaseScript
    {
        private bool IsBusy = false;
        public Main()
        {
            EventHandlers["rezz_bases:client:PlaceModule"] += new Action<int, string>(StartModulePlacementAsync);
        }

        private async void StartModulePlacementAsync(int id, string ModuleData)
        {
            if (! IsBusy)
            {
                var NewModule = JsonConvert.DeserializeObject<ModuleDefinition>(ModuleData);
                Vector3 EntityCoords = API.GetEntityCoords(API.PlayerPedId(), true, true);
                int Entity = API.CreateObjectNoOffset((uint)API.GetHashKey(NewModule.ModuleName), EntityCoords.X, EntityCoords.Y, EntityCoords.Z, false, true, false, false);
                IsBusy = true;
                await BaseScript.Delay(300);
                if (Entity != null)
                {
                    while (true)
                    {
                        var result = RaycastUtility.DoRaycast((float)50.0, true);
                        EntityCoords = result.HitCoords;
                        API.SetEntityCoords(Entity, EntityCoords.X, EntityCoords.Y, EntityCoords.Z, false, false, false, false);
                        await BaseScript.Delay(100);
                    }
                }
            }
        }
    }
}
