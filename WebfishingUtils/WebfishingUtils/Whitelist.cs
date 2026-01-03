using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Steamworks;

namespace WebfishingUtils
{
    public class Whitelist
    {
        private Dictionary<ulong, ulong> whitelistedUsers = [];
        private readonly string whitelistPath;

        public void UpdateWhitelist()
        {
            if (!File.Exists(whitelistPath))
            {
                return;
            }

            whitelistedUsers = JsonConvert.DeserializeObject<Dictionary<ulong, ulong>>(File.ReadAllText(whitelistPath));
            Console.WriteLine($"Whitelist updated with {whitelistedUsers.Count} entries");
        }

        public bool IsSteamWhitelisted(CSteamID userId)
        {
            return userId != Webfishing.SteamID && (SteamFriends.HasFriend(userId, EFriendFlags.k_EFriendFlagImmediate) || whitelistedUsers.ContainsKey(userId.m_SteamID));
        }

        public bool IsDiscordWhitelisted(ulong userId)
        {
            return whitelistedUsers.ContainsValue(userId);
        }

        public ulong? GetDiscord(CSteamID cSteamID)
        {
            return whitelistedUsers.TryGetValue(cSteamID.m_SteamID, out ulong discordId) ? discordId : null;
        }

        public Whitelist(string path)
        {
            whitelistPath = path;
            UpdateWhitelist();
        }

        public Whitelist()
        {
            whitelistPath = "";
        }
    }
}
