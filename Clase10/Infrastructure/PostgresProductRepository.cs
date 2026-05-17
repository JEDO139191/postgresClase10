using Dapper;
using Npgsql;

namespace Clase10.Infrastructure;

public class PostgresProductRepository : IProductRepository
{
    private readonly string _connectionString;

    public PostgresProductRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("PostgresConnection");
    }

    public async Task<List<ProductDto>> GetAll()
    {
        using var connection = new NpgsqlConnection(_connectionString);

        var sql = """
                  SELECT 
                        id,
                        name,
                        description,
                        price,
                        stock
                  FROM productos
                  """;

        var products = await connection.QueryAsync<ProductDto>(sql);

        return products.ToList();
    }

    public async Task<ProductDto> Get(string id)
    {
        using var connection = new NpgsqlConnection(_connectionString);

        var sql = """
                  SELECT 
                        id,
                        name,
                        description,
                        price,
                        stock
                  FROM productos
                  WHERE id = @Id
                  """;

        return await connection.QueryFirstOrDefaultAsync<ProductDto>(
            sql,
            new { Id = id }
        );
    }

    public async Task Save(SaveProductDto productDto)
    {
        using var connection = new NpgsqlConnection(_connectionString);

        var exists = await connection.QueryFirstOrDefaultAsync<ProductDto>(
            "SELECT * FROM productos WHERE id = @Id",
            new { Id = productDto.Id }
        );

        if (exists == null)
        {
            var insertSql = """
                            INSERT INTO productos
                            (id, name, description, price, stock)
                            VALUES
                            (@Id, @Name, @Description, @Price, 0)
                            """;

            await connection.ExecuteAsync(insertSql, productDto);
        }
        else
        {
            var updateSql = """
                            UPDATE productos
                            SET
                                name = @Name,
                                description = @Description,
                                price = @Price
                            WHERE id = @Id
                            """;

            await connection.ExecuteAsync(updateSql, productDto);
        }
    }
}