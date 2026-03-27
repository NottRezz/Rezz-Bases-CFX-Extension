using Rezz_Bases_Server.BaseObjects;
using Rezz_Bases_Server.Enums;

internal class CoreModule : BaseModule
{
    public CoreModule(int id, string name, string label, string model, int grade)
    {
        ModuleId = id;
        ModuleName = name;
        ModuleLabel = label;
        ModuleModel = model;
        ModuleGrade = grade;
        ModuleType = ModuleType.Core;
        //ModuleHealth = 150;
    }

    public override void OnInteract(int playerId)
    {

    }

    protected override void OnDestroyed()
    {
        base.OnDestroyed();
    }
}