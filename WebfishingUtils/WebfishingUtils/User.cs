using Steamworks;

namespace WebfishingUtils
{
    public class User(CSteamID userId)
    {
        public CSteamID UserID { get; private set; } = userId;
        public string Name { get { return SteamFriends.GetFriendPersonaName(UserID); } }
    }
}
