using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Steamworks;

namespace WebfishingUtils
{
    public class LobbyData
    {
        public string Code { get; set; }
        public string HostName { get; set; }
        public string LobbyName { get; set; }

        public string Type = "public";
        public int Cap = 12;
        public bool Public = true;
        public int Page = 0;
        public string Version = Webfishing.Version;
    }

    public class LobbyCreator
    {
        private const int MaxPage = 21;

        private List<Dictionary<string, string>> lobbyQueue = [];
        private HashSet<CSteamID> lobbies = [];

        private CallResult<LobbyCreated_t> onLobbyCreated;
        private TaskCompletionSource<Lobby> lobbyCreationTask;

        private int currentPage = 0;

        public async Task<Lobby> CreateLobby(LobbyData data)
        {
            onLobbyCreated = CallResult<LobbyCreated_t>.Create(OnLobbyCreated);
            lobbyCreationTask = new TaskCompletionSource<Lobby>();

            lobbyQueue.Add(new Dictionary<string, string>
            {
                { "code", data.Code },
                { "name", data.HostName },
                { "lobby_name", data.LobbyName },
                { "type", data.Type },
                { "cap", data.Cap.ToString() },
                { "public", data.Public ? "true" : "false" },
                { "version", data.Version },
                { "server_browser_value", (currentPage % MaxPage).ToString() },
                { "ref", "webfishing_gamelobby" },
                { "banned_players", "" },
                { "age_limit", "false" }
            });

            onLobbyCreated.Set(SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypePublic, data.Cap));
            return await lobbyCreationTask.Task;
        }

        public LobbyCreator()
        {
            onLobbyCreated = CallResult<LobbyCreated_t>.Create(OnLobbyCreated);
            lobbyCreationTask = new TaskCompletionSource<Lobby>();
        }

        private void OnLobbyCreated(LobbyCreated_t callback, bool bIOFailure)
        {
            if (bIOFailure)
            {
                lobbyCreationTask.TrySetException(new Exception("Failed to create lobby"));
                return;
            }

            if (lobbyQueue.Count == 0)
            {
                lobbyCreationTask.TrySetException(new Exception("No lobby data"));
                return;
            }

            Dictionary<string, string> lobbyData = lobbyQueue.First();
            lobbyQueue.RemoveAt(0);

            CSteamID lobbyID = (CSteamID)callback.m_ulSteamIDLobby;

            foreach (KeyValuePair<string, string> kvp in lobbyData)
            {
                SteamMatchmaking.SetLobbyData(lobbyID, kvp.Key, kvp.Value);
            }

            lobbies.Add(lobbyID);
            lobbyCreationTask.TrySetResult(new Lobby(lobbyID));
        }
    }
}
