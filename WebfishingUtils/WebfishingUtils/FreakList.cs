using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WebfishingUtils
{
    public class FreakList
    {
        private readonly HashSet<string> BadWords = ["meth", "heroin", "cocaine", "benzos", "groom", "bussy", "stink", "buttplug", "vibrat", "cheese pizza", "peg", "munt", "jelq", "strap", "chastity", "booty", "gooch", "balls", "jerking", "jorking", "pawjob", "handjob", "frot", "dick", "cock", "penis", "brap", "loli", "hitler", "knot", "femboy", "zoop", "freak", "puppygirl", "boob", "sex", "romance", "dating", "goon", "boyfriend", "girlfriend", "yaoi", "yuri", "nigg", "pedo", "rape", "kink", "nazi", "edge", "edging", "ddlg", "vore", "fagg", "kissing", "creampie", "polyamory", "boner", "butt", "daddy", "mommy", "breeding", "dong", "fap", "4chan", "pee", "figger", "naggot", "tits", "titties", "tiddies", "butts", "fuzzbutt"];

        public bool IsFiltered(string text)
        {
            return BadWords.Any(x => text.ToLower().Contains(x));
        }

        public Dictionary<string, string> GetFilters(Dictionary<string, string> filters)
        {
            Dictionary<string, string> badPairs = [];

            foreach (KeyValuePair<string, string> pair in filters)
            {
                if (IsFiltered(pair.Key) || IsFiltered(pair.Value))
                {
                    badPairs.Add(pair.Key, pair.Value);
                }
            }

            return badPairs;
        }

        public HashSet<Lobby> GetFreakLobbies(HashSet<Lobby> lobbies)
        {
            HashSet<Lobby> badPairs = [];

            foreach (Lobby lobby in lobbies)
            {
                if (IsLobbyFreak(lobby))
                {
                    badPairs.Add(lobby);
                }
            }

            return badPairs;
        }

        public bool IsLobbyFreak(Lobby lobby)
        {
            return GetFilters(lobby.GetLobbyData()).Count > 0;
        }

        public FreakList()
        {
        }

        public FreakList(string filePath)
        {
            if (!File.Exists(filePath)) return;

            int initialLength = BadWords.Count;
            foreach (string line in File.ReadLines(filePath))
            {
                if (line.StartsWith("#") || line.Length == 0) continue;

                BadWords.Add(line.ToLower());
            }

            Console.WriteLine($"{BadWords.Count - initialLength} bad words loaded from {filePath}");
        }
    }
}
