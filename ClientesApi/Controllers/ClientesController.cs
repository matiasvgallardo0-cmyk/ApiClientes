using ClientesApi.Data;
using ClientesApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ClientesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ClientesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("sp")]
    public async Task<ActionResult<PagedResult<ClienteDto>>> GetClientesByStoredProcedure([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 200) pageSize = 10;

        var items = new List<ClienteDto>();
        int totalCount = 0;

        var conn = _db.Database.GetDbConnection();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "dbo.sp_GetClientesPaged";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.Add(new SqlParameter("@Page", SqlDbType.Int) { Value = page });
        cmd.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = pageSize });

        if (conn.State != ConnectionState.Open)
            await conn.OpenAsync();

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var id = reader.GetInt32(0);
            var nombre = reader.GetString(1);
            var telefono = reader.GetString(2);
            var pais = reader.GetString(3);
            items.Add(new ClienteDto(id, nombre, telefono, pais));
        }

        if (await reader.NextResultAsync())
        {
            if (await reader.ReadAsync())
            {
                totalCount = reader.GetInt32(0);
            }
        }

        return Ok(new PagedResult<ClienteDto>(items, page, pageSize, totalCount));
    }

    [HttpGet("linq")]
    public async Task<ActionResult<PagedResult<ClienteDto>>> GetClientesByLinq([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 200) pageSize = 10;

        var query = _db.Clientes
                       .AsNoTracking()
                       .Include(c => c.Pais)
                       .OrderBy(c => c.Id);

        var total = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new ClienteDto(
                c.Id,
                c.Nombre,
                c.Telefono,
                c.Pais != null ? c.Pais.Nombre : string.Empty))
            .ToListAsync();

        return Ok(new PagedResult<ClienteDto>(items, page, pageSize, total));
    }
}