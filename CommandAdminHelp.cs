using Rocket.API;
using Rocket.API.Serialisation;
using Rocket.Core;
using Rocket.Core.Logging;
using Rocket.Unturned.Chat;
using Rocket.Unturned.Player;
using SDG.Unturned;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace walterhcain.AdminHelp
{
    public class CommandAdminHelp : IRocketCommand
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
                return "Sends private message to all on duty admins";
            }
        }

        public string Name
        {
            get
            {
                return "adminhelp";
            }
        }

        public List<string> Permissions
        {
            get
            {
                return new List<string>()
                {
                    "adminhelp"
                };
            }
        }

        public string Syntax
        {
            get
            {
                return "adminhelp (Message)";
            }
        }

        public void Execute(IRocketPlayer caller, string[] command)
        {
            if(caller is UnturnedPlayer)
            {
                UnturnedPlayer player = (UnturnedPlayer)caller;
                if (player.HasPermission("adminhelp"))
                {
                    string message = string.Join(" ", command);
                    Logger.Log(player.CharacterName + " has an issue");
                    Logger.Log("Steam64ID: " + player.CSteamID);
                    Logger.Log("Issue: " + message);
                    foreach(SteamPlayer i in Provider.clients)
                    {
                        CSteamID csid = i.playerID.steamID;
                        if (CheckAdmin(csid))
                        {
                            UnturnedChat.Say(UnturnedPlayer.FromCSteamID(csid), "Player " + player.CharacterName + " is reporting something", UnityEngine.Color.cyan);
                            UnturnedChat.Say(UnturnedPlayer.FromCSteamID(csid), message, UnityEngine.Color.cyan);
                            UnturnedChat.Say(player, message, UnityEngine.Color.yellow);
                        }
                    }
                }
                else
                {
                    UnturnedChat.Say(player, "You do not have permssion to use this command", UnityEngine.Color.red);
                }
            }
            else
            {
                UnturnedChat.Say(caller, "This command can only be used by a player!");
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
                foreach(RocketPermissionsGroup group in R.Permissions.GetGroups(new RocketPlayer(cid.ToString()), true))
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
