using System.Collections.Generic;
using Steamworks;

namespace WebfishingUtils
{
    public class Lobby(CSteamID lobbyId)
    {
        public CSteamID LobbyId { get; private set; } = lobbyId;
        public string LobbyName { get { return SteamMatchmaking.GetLobbyData(LobbyId, "lobby_name");  } }
        public string Name { get { return SteamMatchmaking.GetLobbyData(LobbyId, "name"); } }
        public string Ref { get { return SteamMatchmaking.GetLobbyData(LobbyId, "ref"); } }
        public string Version { get { return SteamMatchmaking.GetLobbyData(LobbyId, "version"); } }
        public string Code { get { return SteamMatchmaking.GetLobbyData(LobbyId, "code"); } }
        public string Type { get { return SteamMatchmaking.GetLobbyData(LobbyId, "type"); } }
        public string AgeLimit { get { return SteamMatchmaking.GetLobbyData(LobbyId, "age_limit"); } }
        public string Public { get { return SteamMatchmaking.GetLobbyData(LobbyId, "public"); } }
        public string Cap { get { return SteamMatchmaking.GetLobbyData(LobbyId, "cap"); } }
        public string BannedPlayers { get { return SteamMatchmaking.GetLobbyData(LobbyId, "banned_players"); } }
        public string ServerBrowserValue { get { return SteamMatchmaking.GetLobbyData(LobbyId, "server_browser_value"); } }
        public int NumMembers { get { return SteamMatchmaking.GetNumLobbyMembers(LobbyId); } }

        public Dictionary<string, string> GetLobbyData()
        {
            Dictionary<string, string> data = [];

            for (int i = 0; i < SteamMatchmaking.GetLobbyDataCount(LobbyId); i++)
            {
                if (!SteamMatchmaking.GetLobbyDataByIndex(LobbyId, i, out string key, 1024, out string value, 1024))
                {
                    continue;
                }

                data.Add(key, value);
            }
          
            return data;
        }

        public List<User> GetUsers()
        {
            List<User> users = [];
               
            for (int i = 0; i < SteamMatchmaking.GetNumLobbyMembers(LobbyId); i++)
            {
                users.Add(new User(SteamMatchmaking.GetLobbyMemberByIndex(LobbyId, i)));
            }

            return users;
        }

        public override int GetHashCode()
        {
            return LobbyId.m_SteamID.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return LobbyId.m_SteamID.Equals((obj as Lobby)?.LobbyId.m_SteamID);
        }

        public override string ToString()
        {
            return $"{LobbyId} ({Code} | {LobbyName} | {Name})";
        }
    }
}
