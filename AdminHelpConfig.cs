using Rocket.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace walterhcain.AdminHelp
{
    public class AdminHelpConfig : IRocketPluginConfiguration
    {
        //Make XML list called groups have one called onDuty
        [XmlArray("Groups"), XmlArrayItem(ElementName = "Group")]
        public List<string> Groups = new List<string>();
        public void LoadDefaults()
        {
            Groups = new List<string>
            {
                "onDuty"
            };

        }
    }
}
