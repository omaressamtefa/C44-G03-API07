namespace DomainLibrary.Contracts
{
    public interface IDataSeeding
    {
        Task DataSeedAysnc();
        Task IdentityDataSeedAsync();

    }
}