using Microsoft.Data.SqlClient;
using PracticeTest1.DTOs;
using PracticeTest1.Exceptions;

namespace PracticeTest1.Services;

public class DbService : IDbService
{
    private readonly string _connectionString;

    public DbService(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection") ?? string.Empty;
    }

    public async Task<List<GetMakerDto>> GetMakersAsync(string? name)
    {
        var query = """
                    SELECT m.Id AS MakerId, m.Name AS MakerName,
                           p.Id AS ProductId, p.Name AS ProductName,
                           p.Description, p.StickerPrice,
                           pt.Id AS ProductTypeId, pt.Name AS ProductTypeName,
                           v.Code AS VendorCode, v.Name AS VendorName,
                           vp.Amount, vp.PricePerUnit
                    FROM Makers m
                    LEFT JOIN Products p ON p.MakerId = m.Id
                    LEFT JOIN ProductTypes pt ON pt.Id = p.ProductTypeId
                    LEFT JOIN VendorProducts vp ON vp.ProductId = p.Id
                    LEFT JOIN Vendors v ON v.Code = vp.VendorCode
                    WHERE (@Name IS NULL OR m.Name LIKE '%' + @Name + '%')
                    ORDER BY m.Id, p.Id
                    """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand();
        command.Connection = connection;
        command.CommandText = query;
        command.Parameters.AddWithValue("@Name", name is null ? DBNull.Value : name);

        await using var reader = await command.ExecuteReaderAsync();

        var ordMakerId       = reader.GetOrdinal("MakerId");
        var ordMakerName     = reader.GetOrdinal("MakerName");
        var ordProductId     = reader.GetOrdinal("ProductId");
        var ordProductName   = reader.GetOrdinal("ProductName");
        var ordDescription   = reader.GetOrdinal("Description");
        var ordStickerPrice  = reader.GetOrdinal("StickerPrice");
        var ordProductTypeId = reader.GetOrdinal("ProductTypeId");
        var ordProductTypeName = reader.GetOrdinal("ProductTypeName");
        var ordVendorCode    = reader.GetOrdinal("VendorCode");
        var ordVendorName    = reader.GetOrdinal("VendorName");
        var ordAmount        = reader.GetOrdinal("Amount");
        var ordPricePerUnit  = reader.GetOrdinal("PricePerUnit");

        var result = new List<GetMakerDto>();

        while (await reader.ReadAsync())
        {
            var makerId = reader.GetInt32(ordMakerId);
            var maker = result.FirstOrDefault(m => m.Id == makerId);

            if (maker is null)
            {
                maker = new GetMakerDto
                {
                    Id = makerId,
                    Name = reader.GetString(ordMakerName),
                    Products = []
                };
                result.Add(maker);
            }

            if (reader.IsDBNull(ordProductId)) continue;

            var productId = reader.GetInt32(ordProductId);
            var product = maker.Products.FirstOrDefault(p => p.Id == productId);

            if (product is null)
            {
                product = new GetProductDto
                {
                    Id = productId,
                    Name = reader.GetString(ordProductName),
                    Description = reader.IsDBNull(ordDescription) ? null : reader.GetString(ordDescription),
                    StrickerPrice = reader.GetDecimal(ordStickerPrice),
                    ProductType = new GetProductTypeDto
                    {
                        Id = reader.GetInt32(ordProductTypeId),
                        Name = reader.GetString(ordProductTypeName)
                    },
                    Vendors = []
                };
                maker.Products.Add(product);
            }

            if (!reader.IsDBNull(ordVendorCode))
            {
                product.Vendors.Add(new GetVendorDto
                {
                    Code = reader.GetString(ordVendorCode),
                    Name = reader.GetString(ordVendorName),
                    Amount = reader.GetInt32(ordAmount),
                    PricePerUnit = reader.GetDecimal(ordPricePerUnit)
                });
            }
        }

        return result;
    }

    public async Task<int> CreateMakerAsync(CreateMakerDto dto)
    {
        var insertMakerQuery = """
                               INSERT INTO Makers(Name) VALUES(@Name);
                               SELECT SCOPE_IDENTITY();
                               """;

        var checkProductTypeQuery = """
                                    SELECT Id FROM ProductTypes WHERE Name = @Name;
                                    """;

        var insertProductQuery = """
                                 INSERT INTO Products(Name, Description, StickerPrice, MakerId, ProductTypeId)
                                 VALUES(@Name, @Description, @StickerPrice, @MakerId, @ProductTypeId);
                                 """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        await using var command = new SqlCommand();
        command.Connection = connection;
        command.Transaction = transaction as SqlTransaction;

        try
        {
            command.CommandText = insertMakerQuery;
            command.Parameters.AddWithValue("@Name", dto.Name);
            var makerObj = await command.ExecuteScalarAsync();
            var makerId = Convert.ToInt32(makerObj);

            foreach (var product in dto.Products)
            {
                command.Parameters.Clear();
                command.CommandText = checkProductTypeQuery;
                command.Parameters.AddWithValue("@Name", product.Type);
                var typeIdObj = await command.ExecuteScalarAsync();
                if (typeIdObj is null)
                    throw new NotFoundException($"ProductType '{product.Type}' not found.");

                var productTypeId = Convert.ToInt32(typeIdObj);

                command.Parameters.Clear();
                command.CommandText = insertProductQuery;
                command.Parameters.AddWithValue("@Name", product.Name);
                command.Parameters.AddWithValue("@Description", product.Description is null ? DBNull.Value : product.Description);
                command.Parameters.AddWithValue("@StickerPrice", product.StrickerPrice);
                command.Parameters.AddWithValue("@MakerId", makerId);
                command.Parameters.AddWithValue("@ProductTypeId", productTypeId);
                await command.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
            return makerId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}