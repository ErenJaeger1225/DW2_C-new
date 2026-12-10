using Microsoft.EntityFrameworkCore;
using RestApi.Entidades;

namespace RestApi.Datos;

public class PedidoRepositorio(RestauranteContext db)
 : IPedidoRepositorio
{
    public Task<List<Pedido>> ObtenerTodasAsync() =>
        db.Pedidos.AsNoTracking()
          .OrderByDescending(p => p.Fecha).ToListAsync();

    public Task<Pedido?> ObtenerPorIdAsync(int id) =>
        db.Pedidos.Include(p => p.Detalles)
                  .FirstOrDefaultAsync(p => p.Id == id);

    public Task<List<Pedido>> ObtenerPorMesaAsync(int mesaId) =>
        db.Pedidos.AsNoTracking()
                  .Where(p => p.MesaId == mesaId)
                  .OrderByDescending(p => p.Fecha)
                  .ToListAsync();

    public async Task<int> AgregarAsync(Pedido p)
    {
        p.Id = 0;
        db.Pedidos.Add(p);
        await db.SaveChangesAsync();
        return p.Id;
    }

    public async Task<bool> ActualizarAsync(Pedido p)
    {
        var actual = await db.Pedidos.FindAsync(p.Id);
        if (actual is null) return false;
        actual.Estado = p.Estado;
        actual.Fecha = p.Fecha;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var pedido = await db.Pedidos.FindAsync(id);
        if (pedido is null) return false;
        db.Pedidos.Remove(pedido);
        await db.SaveChangesAsync();
        return true;
    }
}
