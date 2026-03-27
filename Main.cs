using CitizenFX.Core;
using CitizenFX.Core.Native;
using Newtonsoft.Json;
using Rezz_Bases_Server.BaseObjects;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rezz_Bases_Server
{
    public class Main : BaseScript
    {
        private Config config;
        private Dictionary<int, BaseZone> Bases = new Dictionary<int, BaseZone>();
        public dynamic Core;
        public Main()
        {
            try
            {
                string json = API.LoadResourceFile(API.GetCurrentResourceName(), "config.json");
                if (string.IsNullOrEmpty(json))
                {
                    Debug.WriteLine("[ERROR] Failed to load config.json");
                    return;
                }
                config = JsonConvert.DeserializeObject<Config>(json);
                if (config == null)
                {
                    Debug.WriteLine("[ERROR] Failed to deserialize config.json");
                    return;
                }
                Core = Exports["vorp_core"].GetCore();

                EventHandlers["vorp_inventory:Server:OnItemUse"] += new Action<dynamic>(OnItemUse);

                EventHandlers["rezz_bases:server:RegisterNewModule"] += new Action<Player, string, Vector3>(RegisterNewModule);

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] Failed to initialize Main: {ex.Message}");
            }
        }

        private void OnItemUse(dynamic data)
        {
            int source = data.source;
            string itemName = data.item.name;
            var itemMetadata = data.item.metadata;
            
            for (int i = 0; i < config.Modules.Count; i++)
            {
                if (config.Modules[i].ModuleName == itemName)
                {
                    string ModuleData = JsonConvert.SerializeObject(config.Modules[i]);
                    TriggerClientEvent("rezz_bases:client:PlaceModule", source, ModuleData); // NEED CLIENT LOGIC
                }
            }

            Debug.WriteLine($"Player {source} used item: {itemName}");
        }

        private void RegisterNewModule([FromSource]Player player, string module, Vector3 coords)
        {
            var NewModule = JsonConvert.DeserializeObject<ModuleDefinition>(module);
            var user = Core.getUser(player.Handle);
            if (!user)
            {
                return;
            }
            var character = user.getUsedCharacter;

            if (NewModule.ModuleType == "Core")
            {
                if (CheckBaseProximity(NewModule, coords))
                {
                    CreateNewBase(player, NewModule, coords);
                }
            }
            else
            {
                foreach (var entry in Bases)
                {
                    var entryKey = entry.Key;
                    var entryData = entry.Value;

                    float dist = Vector3.Distance(coords, new Vector3(entryData.BaseCoords.X, entryData.BaseCoords.Y, entryData.BaseCoords.Z));

                    if (dist < entryData.BaseRadius)
                    {
                        if (entryData.OwnerId == character.charIdentifier)// || BaseAccess ADD IN FUTURE (Consider also checking name?)
                        {
                            Debug.WriteLine("Success!");
                            CreateNewModule(NewModule, entryData);
                        }
                        else
                        {
                            Debug.WriteLine("Fail!");
                        }
                    }
                }
            }
        }


        private void CreateNewBase(Player player, ModuleDefinition module, Vector3 coords)
        {
            // Attempts to add to DB, if success then do logic
        }

        private void CreateNewModule(ModuleDefinition module, object baseData)
        {
            // Attempts to add to DB, if success then do logic
        }


        private bool CheckBaseProximity(ModuleDefinition module, Vector3 coords)
        {
            foreach (var entry in Bases)
            {
                var entryKey = entry.Key;
                var entryData = entry.Value;

                float dist = Vector3.Distance(coords, new Vector3(entryData.BaseCoords.X, entryData.BaseCoords.Y, entryData.BaseCoords.Z));

                if (dist <= module.ModuleRadius + entryData.BaseRadius)
                {
                    Debug.WriteLine($"Too Close to Base: {entryData.BaseId} | Dist: {dist}");
                    return false;
                }
            }
            Debug.WriteLine("Proximity is clear");
            return true;
        }

    }
}
