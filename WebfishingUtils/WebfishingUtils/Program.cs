using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Steamworks;

namespace WebfishingUtils
{
    public class Program
    {
        private static readonly CancellationTokenSource cancellationToken = new();

        private static string GetInput(string prompt)
        {
            Console.Write($"{prompt}: ");
            return Console.ReadLine();
        }

        private static string GetPercentage(int current, int total)
        {
            return $"{Math.Round((double)current / total * 100.0, 2)}%";
        }

        static async Task Main(string[] args)
        {
            if (!SteamAPI.Init())
            {
                Console.WriteLine("SteamAPI_Init() failed!");
                return;
            }

            Task callback = Task.Run(() =>
            {
                while (!cancellationToken.Token.IsCancellationRequested)
                {
                    SteamAPI.RunCallbacks();
                    Thread.Sleep(5);
                }
            }, cancellationToken.Token);

            LobbyScanner lobbyScanner = new();
            FreakList freakList = new("bad_words.txt");

            try
            {
                HashSet<Lobby> lobbies = await lobbyScanner.GetLobbiesAsync();
                LobbyScanner.WriteLobbiesToFile(lobbies, "lobbies.json");
               
                HashSet<Lobby> freakLobbies = freakList.GetFreakLobbies(lobbies);
                if (freakLobbies.Count > 0)
                {
                    LobbyScanner.WriteLobbiesToFile(freakLobbies, "freak_lobbies.json");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error scanning lobbies: {e}");
            }

            cancellationToken.Cancel();
            SteamAPI.Shutdown();
        }
    }
}
