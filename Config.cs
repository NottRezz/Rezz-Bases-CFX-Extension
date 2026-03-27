using Rezz_Bases_Server.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Rezz_Bases_Server
{
    internal class Config
    {
        public List<ModuleDefinition> Modules { get; set; }
        public Dictionary<string, CoreData> Cores { get; set; }
    }
}
