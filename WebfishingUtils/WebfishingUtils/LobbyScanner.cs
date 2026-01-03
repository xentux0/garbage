using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Steamworks;

namespace WebfishingUtils
{
    public class LobbyScanner
    {
        private CallResult<LobbyMatchList_t> onLobbyRequest;
        private TaskCompletionSource<HashSet<Lobby>> onLobbyResponse;

        public async Task<HashSet<Lobby>> GetLobbiesAsync()
        {
            HashSet<Lobby> lobbies = await GetModdedLobbiesAsync();

            List<(ulong, ulong)> ranges = [(0, Permutations.TotalCombos - 1)];

            while (ranges.Count > 0)
            {
                (ulong start, ulong end) = ranges.First();
                ranges.RemoveAt(0);

                string startCode = Permutations.GetPermutation(start);
                string endCode = Permutations.GetPermutation(end);

                Console.WriteLine($"Scanning codes from {startCode} to {endCode}");
                
                HashSet<Lobby> newLobbies = await RequestLobbies(startCode, endCode);
                lobbies.UnionWith(newLobbies);

                if (newLobbies.Count >= 50 && startCode != endCode && endCode != Permutations.GetPermutation(start + 1))
                {
                    ulong middleIndex = (end + start) / 2;

                    ranges.Add((start, middleIndex));
                    ranges.Add((middleIndex + 1, end));
                }
            }

            return lobbies;
        }

        public async Task SaveLobbiesAsync()
        {
            WriteLobbiesToFile(await GetLobbiesAsync(), "lobbies.json");
        }

        public static void WriteLobbiesToFile(HashSet<Lobby> lobbies, string filePath)
        {
            Dictionary<string, Dictionary<string, string>> lobbyMap = [];

            foreach (Lobby lobby in lobbies)
            {
                lobbyMap[lobby.LobbyId.ToString()] = lobby.GetLobbyData();
            }

            File.WriteAllText(filePath, JsonConvert.SerializeObject(lobbyMap, Formatting.Indented));
        }

        public async Task<HashSet<Lobby>> GetModdedLobbiesAsync()
        {
            HashSet<Lobby> lobbies = [];

            // Lobbies with codes below "000000"
            SteamMatchmaking.AddRequestLobbyListStringFilter("code", "000000", ELobbyComparison.k_ELobbyComparisonLessThan);
            lobbies.UnionWith(await GetLobbies());

            // Lobbies with codes above "ZZZZZZ"
            SteamMatchmaking.AddRequestLobbyListStringFilter("code", "ZZZZZZ", ELobbyComparison.k_ELobbyComparisonGreaterThan);
            lobbies.UnionWith(await GetLobbies());

            // Lobbies with version not equal to Webfishing.Version
            SteamMatchmaking.AddRequestLobbyListStringFilter("version", Webfishing.Version, ELobbyComparison.k_ELobbyComparisonNotEqual);
            lobbies.UnionWith(await GetLobbies());

            // Lobbies with empty codes
            SteamMatchmaking.AddRequestLobbyListStringFilter("code", "", ELobbyComparison.k_ELobbyComparisonEqual);
            lobbies.UnionWith(await GetLobbies());

            return lobbies;
        }

        private async Task<HashSet<Lobby>> RequestLobbies(string start, string end)
        {
            SteamMatchmaking.AddRequestLobbyListStringFilter("code", start, ELobbyComparison.k_ELobbyComparisonEqualToOrGreaterThan);
            SteamMatchmaking.AddRequestLobbyListStringFilter("code", end, ELobbyComparison.k_ELobbyComparisonEqualToOrLessThan);

            return await GetLobbies();
        }

        private async Task<HashSet<Lobby>> GetLobbies()
        {
            onLobbyResponse = new TaskCompletionSource<HashSet<Lobby>>();
            onLobbyRequest = CallResult<LobbyMatchList_t>.Create(OnLobbyRequest);

            SteamMatchmaking.AddRequestLobbyListDistanceFilter(ELobbyDistanceFilter.k_ELobbyDistanceFilterWorldwide);

            onLobbyRequest.Set(SteamMatchmaking.RequestLobbyList());
            return await onLobbyResponse.Task;
        }


        private void OnLobbyRequest(LobbyMatchList_t callback, bool bIOFailure)
        {
            if (bIOFailure)
            {
                onLobbyResponse.TrySetException(new Exception("Failed to request lobbies"));
                return;
            }

            HashSet<Lobby> lobbies = [];
            for (int i = 0; i < callback.m_nLobbiesMatching; i++)
            {
                CSteamID lobbyId = SteamMatchmaking.GetLobbyByIndex(i);
                lobbies.Add(new Lobby(lobbyId));
            }

            onLobbyResponse.TrySetResult(lobbies);
        }

        public LobbyScanner()
        {
            onLobbyRequest = CallResult<LobbyMatchList_t>.Create(OnLobbyRequest);
            onLobbyResponse = new TaskCompletionSource<HashSet<Lobby>>();
        }
    }
}
