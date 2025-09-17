namespace PropertyManagement.API.Configuration
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string PropertiesCollectionName { get; set; } = "Properties";
        public string OwnersCollectionName { get; set; } = "Owners";
    }
}