using System;
using System.Collections.Generic;
using System.IO;
using Steamworks;

namespace WebfishingUtils
{
    public class BotDetector
    {
        public readonly HashSet<ulong> bots = [];

        public bool IsBot(CSteamID userID)
        {
            if (bots.Contains((ulong)userID))
            {
                return true;
            }

            return SteamNetworking.GetP2PSessionState(userID, out P2PSessionState_t state) && state.m_nRemoteIP == 0;
        }

        public BotDetector()
        {
        }

        public BotDetector(string filePath)
        {
            try
            {
                foreach (string line in File.ReadAllLines(filePath))
                {
                    if (ulong.TryParse(line, out ulong id))
                    {
                        bots.Add(id);
                    }
                }

                Console.WriteLine($"{bots.Count} bots loaded from {filePath}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Failed to load bots from {filePath}: {e.Message}");
            }
        }
    }
}
