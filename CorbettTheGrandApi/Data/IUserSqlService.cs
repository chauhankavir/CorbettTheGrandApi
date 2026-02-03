namespace CorbettTheGrandApi.Data
{
    public interface IUserSqlService
    {
        Task<IEnumerable<string>> GetUserNamesAsync();
    }
}
