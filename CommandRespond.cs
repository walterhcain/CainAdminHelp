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
using System.Text;

namespace walterhcain.AdminHelp
{
    public class CommandRespond : IRocketCommand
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
                return "Sends a private message to a player";
            }
        }

        public string Name
        {
            get
            {
                return "respond";
            }
        }

        public List<string> Permissions
        {
            get
            {
                return new List<string>()
                {
                    "respond"
                };
            }
        }

        public string Syntax
        {
            get
            {
                return "respond (PlayerName) (Message)";
            }
        }

        public void Execute(IRocketPlayer caller, string[] command)
        {
            if(caller is UnturnedPlayer)
            {
                if(command.Length > 0)
                {
                    UnturnedPlayer toPlayer;
                    UnturnedPlayer player = (UnturnedPlayer)caller;
                    string message = string.Join(" ", command, 1, command.Length - 1);

                    if (CheckAdmin(player.CSteamID))
                    {
                        bool sent = false;
                        toPlayer = UnturnedPlayer.FromName(command[0]);

                        if (toPlayer != null)
                        {
                            UnturnedChat.Say(player, message);
                            UnturnedChat.Say(toPlayer, message, UnityEngine.Color.cyan);
                            Logger.Log(player.CharacterName + " " + toPlayer.CharacterName + " " + message);
                            sent = true;

                        }
                        if (!sent)
                        {
                            UnturnedChat.Say(player, "No player with that name found", UnityEngine.Color.yellow);
                        }
                    }
                    else
                    {
                        UnturnedChat.Say(player, "This command can only be used by an admin", UnityEngine.Color.red);
                    }
                }
                else
                {
                    UnturnedChat.Say(caller, "Input must be player name and message");
                }
                
            }
            else
            {
                Logger.Log("This command can only be used by a player");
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
