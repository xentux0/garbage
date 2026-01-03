using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Steamworks;

namespace WebfishingUtils
{
    public class LobbyJoiner
    {
        private readonly Whitelist whitelist = new();
        private readonly LobbyScanner scanner = new();

        private readonly HashSet<CSteamID> whitelistedLobbies = [];
        
        private Callback<LobbyEnter_t> onLobbyJoin;
        private Callback<LobbyChatUpdate_t> onLobbyChatUpdate;

        private void OnLobbyJoin(LobbyEnter_t result)
        {
            Lobby lobby = new((CSteamID)result.m_ulSteamIDLobby);
            if (lobby.NumMembers <= 1)
            {
                SteamMatchmaking.LeaveLobby(lobby.LobbyId);
                return;
            }

            foreach (User user in lobby.GetUsers())
            {
                if (whitelist.IsSteamWhitelisted(user.UserID))
                {
                    Console.WriteLine($"Whitelisted user ({user.UserID}) {user.Name} joined {lobby}");
                    whitelistedLobbies.Add(lobby.LobbyId);
                    break;
                }
            }
        }

        private void OnChatUpdate(LobbyChatUpdate_t result)
        {
            Lobby lobby = new((CSteamID)result.m_ulSteamIDLobby);

            // User has left the lobby, see if we're the last ones left 
            if (result.m_rgfChatMemberStateChange == 2 && lobby.NumMembers <= 1)
            {
                Console.WriteLine($"Last user left {lobby}");
                SteamMatchmaking.LeaveLobby(lobby.LobbyId);
            }
        }

        public async Task JoinLobbies()
        {
            whitelist.UpdateWhitelist();

            foreach (Lobby lobby in await scanner.GetLobbiesAsync())
            {
                if (whitelistedLobbies.Contains(lobby.LobbyId))
                {
                    Console.WriteLine($"Already whitelisted {lobby}");
                    SteamMatchmaking.LeaveLobby(lobby.LobbyId);

                    continue;
                }

                SteamMatchmaking.JoinLobby(lobby.LobbyId);
            }
        }

       public LobbyJoiner(string whitelistPath)
        {
            whitelist = new(whitelistPath);
            onLobbyJoin = Callback<LobbyEnter_t>.Create(OnLobbyJoin);
            onLobbyChatUpdate = Callback<LobbyChatUpdate_t>.Create(OnChatUpdate);
        }

        public LobbyJoiner()
        {
            onLobbyJoin = Callback<LobbyEnter_t>.Create(OnLobbyJoin);
            onLobbyChatUpdate = Callback<LobbyChatUpdate_t>.Create(OnChatUpdate);
        }
    }
}
