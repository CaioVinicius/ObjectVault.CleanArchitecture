namespace ObjectVault.CleanArchitecture.Application.UseCases.SearchObject.Dtos
{
    using ObjectModel = ObjectVault.CleanArchitecture.Application.UseCases.SearchObject.Dtos.Object;
    public record SearchObjectResponse
    {
        public List<ObjectModel> Items { get; set; }
        public int TotalCount { get; set; }
    }
}
