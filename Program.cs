using Azure;
using Microsoft.WindowsAzure.Storage.Table;

namespace CloudIceTask2
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            DefaultAzureCredential credential = new();

            TableServiceClient serviceClient = new(
                endpoint: new Uri("<azure-cosmos-db-table-account-endpoint>"),
                credential
            );

            TableClient client = serviceClient.GetTableClient(
            tableName: "<azure-cosmos-db-table-name>"
            );
            Product entity = new()
            {
                RowKey = "aaaaaaaa-0000-1111-2222-bbbbbbbbbbbb",
                PartitionKey = "gear-surf-surfboards",
                Name = "Surfboard",
                Quantity = 10,
                Price = 300.00m,
                Clearance = true
            };

            Response response = await client.UpsertEntityAsync<Product>(
                entity: entity,
                mode: TableUpdateMode.Replace
            );
            Response<Product> responses = await client.GetEntityAsync<Product>(
            rowKey: "aaaaaaaa-0000-1111-2222-bbbbbbbbbbbb",
            partitionKey: "gear-surf-surfboards"
            );
            string category = "gear-surf-surfboards";

            AsyncPageable<Product> results = client.QueryAsync<Product>(
                product => product.PartitionKey == category
            );
            List<Product> entities = new();
            await foreach (Product product in results)
            {
                entities.Add(product);
            }
        }
        public record Product : ITableEntity
        {
            public required string RowKey { get; set; }

            public required string PartitionKey { get; set; }

            public required string Name { get; set; }

            public required int Quantity { get; set; }

            public required decimal Price { get; set; }

            public required bool Clearance { get; set; }

            public ETag ETag { get; set; } = ETag.All;

            public DateTimeOffset? Timestamp { get; set; }
        };

    }
}
