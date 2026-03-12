using System;
using System.Collections.Generic;
using Rocket.API;
using Rocket.API.Serialisation;
using Rocket.Unturned.Player;
using Rocket.Core.Logging;
using Rocket.Core;
using Steamworks;
using Rocket.Unturned.Chat;
using SDG.Unturned;

namespace walterhcain.AdminHelp
{
    public class CommandDuty : IRocketCommand
    {
        public List<string> Aliases
        {
            get
            {
                return new List<string>();
            }
        }

        public AllowedCaller AllowedCaller
        {
            get
            {
                return AllowedCaller.Player;
            }
        }

        public string Help
        {
            get
            {
                return "Become on/off duty as an admin";
            }
        }

        public string Name
        {
            get
            {
                return "duty";
            }
        }

        public List<string> Permissions
        {
            get
            {
                return new List<string>()
                {
                    "duty"
                };
            }
        }

        public string Syntax
        {
            get
            {
                return "duty (on/off)";
            }
        }

        public void Execute(IRocketPlayer caller, string[] command)
        {
            if(caller is UnturnedPlayer)
            {
                UnturnedPlayer player = (UnturnedPlayer)caller;
                if (command.Length == 1)
                {
                    if(command[0].ToLower() == "on")
                    {
                        if (player.HasPermission("duty"))
                        {
                            CSteamID cid = player.CSteamID;

                            R.Permissions.AddPlayerToGroup("onDuty", player);
                        }
                        else
                        {
                            UnturnedChat.Say(player, "You are not an admin", UnityEngine.Color.red);
                        }
       
                    }
                    else if(command[0].ToLower() == "off")
                    {
                        CSteamID cid = player.CSteamID;
                        if (CheckAdmin(cid))
                        {
                            R.Permissions.RemovePlayerFromGroup("onDuty", player);
                        }
                        else
                        {
                            UnturnedChat.Say(player, "You do not have permission to use this command", UnityEngine.Color.red);
                        }
                        
                    }
                    else
                    {
                        UnturnedChat.Say(player, "Improper input");
                    }
                    
                }
                else
                {
                    UnturnedChat.Say(player, "Invalid Parameters");
                }
                
            }
            else
            {
                Logger.Log("This command is player only!");
            }
            
        }

        private bool CheckAdmin(CSteamID cid)
        {
            if (SteamAdminlist.checkAdmin(cid))
            {
                return true;
            }
            else
            {
                foreach (RocketPermissionsGroup group in R.Permissions.GetGroups(new RocketPlayer(cid.ToString()), true))
                {
                    if (AdminHelp.Instance.Configuration.Instance.Groups.Contains(group.Id))
                    {
                        return true;
                    }
                }
                return false;
            }
        }
    }
}
