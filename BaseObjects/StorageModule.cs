using Rezz_Bases_Server.BaseObjects;
using Rezz_Bases_Server.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

internal class StorageModule : BaseModule
{
    public StorageModule(int id, string name, string label, string model, int grade)
    {
        ModuleId = id;
        ModuleName = name;
        ModuleLabel = label;
        ModuleModel = model;
        ModuleGrade = grade;
        ModuleType = ModuleType.Storage;
        //ModuleHealth = 150;
    }

    public override void OnInteract(int playerId)
    {
        // Open storage UI / inventory
        Console.WriteLine($"Player {playerId} opened storage {ModuleId}");
    }

    protected override void OnDestroyed()
    {
        // Drop stored items
        Console.WriteLine($"Storage {ModuleId} destroyed, dropping loot");

        base.OnDestroyed();
    }
}