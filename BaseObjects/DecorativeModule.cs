using Rezz_Bases_Server.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Rezz_Bases_Server.BaseObjects
{
    internal class DecorativeModule : BaseModule
    {
        public DecorativeModule(int id, string name, string label, string model, int grade)
        {
            ModuleId = id;
            ModuleName = name;
            ModuleLabel = label;
            ModuleModel = model;
            ModuleGrade = grade;
            ModuleType = ModuleType.Decorative;
            //ModuleHealth = 50;
        }

        public override void OnInteract(int playerId)
        {
            // no interaction
        }
    }
}