using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Steamworks;

namespace WebfishingUtils
{
    public class LobbyFucker
    {
        private readonly LobbyScanner scanner = new();
        private readonly List<Dictionary<string, string>> lobbyData = [];
        private readonly Dictionary<string, string> replacementValues = [];

        private CallResult<LobbyCreated_t> onLobbyCreated;
        private TaskCompletionSource<Lobby> lobbyCreationTask;

        private readonly Random random = new();
        private int lobbyIndex = 0;

        public LobbyFucker(Dictionary<string, string> lobbyData)
        {
            replacementValues = lobbyData;

            onLobbyCreated = CallResult<LobbyCreated_t>.Create(OnLobbyCreated);
            lobbyCreationTask = new TaskCompletionSource<Lobby>();
        }

        public async Task<Lobby> GenerateLobby() 
        {
            onLobbyCreated = CallResult<LobbyCreated_t>.Create(OnLobbyCreated);
            lobbyCreationTask = new TaskCompletionSource<Lobby>();

            if (lobbyData.Count == 0)
            {
                foreach (Lobby lobby in await scanner.GetLobbiesAsync())
                {
                    lobbyData.Add(lobby.GetLobbyData());
                }
            }

            lobbyIndex = random.Next(0, lobbyData.Count);

            onLobbyCreated.Set(SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypePublic, 1000));
            return await lobbyCreationTask.Task;
        }

        private void OnLobbyCreated(LobbyCreated_t callback, bool bIOFailure)
        {
            if (bIOFailure)
            {
                lobbyCreationTask.SetException(new Exception("IO Failure"));
                return;
            }

            Dictionary<string, string> data = lobbyData[lobbyIndex];
            lobbyData.RemoveAt(lobbyIndex);

            foreach (KeyValuePair<string, string> pair in replacementValues)
            {
                data[pair.Key] = pair.Value;
            }

            CSteamID lobbyID = (CSteamID)callback.m_ulSteamIDLobby;

            foreach (KeyValuePair<string, string> pair in data)
            {
                SteamMatchmaking.SetLobbyData(lobbyID, pair.Key, pair.Value);
            }

            Lobby lobby = new(lobbyID);
            Console.WriteLine($"Generated lobby {lobby}");

            lobbyCreationTask.SetResult(lobby);
        }
    }
}
