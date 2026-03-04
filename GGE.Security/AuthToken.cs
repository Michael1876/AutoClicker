namespace GGE.Security
{
    public class AuthToken
    {
        public string SessionId { get; private set; }
        public string Hwid { get; private set; }

        internal AuthToken(string sessionId, string hwid)
        {
            SessionId = sessionId;
            Hwid = hwid;
        }
    }
}
