using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bloxstrap.Models.Persistable
{
    public class Profile
    {
        public string Name { get; set; } = "Untitled Profile";

        public Settings Settings { get; set; } = new();

        public Dictionary<string, object> FastFlags { get; set; } = new();

        public string? GlobalSettingsXml { get; set; } = null;
    }
}
