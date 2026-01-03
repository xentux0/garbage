using System;
using System.Threading.Tasks;
using Steamworks;

namespace WebfishingUtils
{
    public class UserFinder
    {
        private readonly User target;
        private readonly LobbyScanner scanner = new();
        private readonly Callback<LobbyEnter_t> onLobbyJoin;
        private readonly TaskCompletionSource<Lobby> lobbyCreationTask;

        public async Task GetLobbies()
        {            
            foreach (Lobby lobby in await scanner.GetLobbiesAsync())
            {
                SteamMatchmaking.JoinLobby(lobby.LobbyId);
            }
        }

        private void OnLobbyJoin(LobbyEnter_t result)
        {
            Lobby lobby = new((CSteamID)result.m_ulSteamIDLobby);
            foreach (User user in lobby.GetUsers())
            {
                if (user == target)
                {
                    Console.WriteLine($"Found user {user.Name} in {lobby}");
                    break;
                }
            }

            SteamMatchmaking.LeaveLobby(lobby.LobbyId);
        }

        public UserFinder(User target)
        {
            this.target = target;
            onLobbyJoin = Callback<LobbyEnter_t>.Create(OnLobbyJoin);
            lobbyCreationTask = new();
        }
    }
}
