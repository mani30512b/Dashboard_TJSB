namespace Dashboard_TJSB.Service
{
    public interface IAuthService
    {
        public Dictionary<string, object> ReadMessage(string TableName, int? id);
        public Dictionary<string, object> ReadMessageNULL(string TableName, int? id);
        bool UpdateMessage(UpdateRequest request);
    }
}
