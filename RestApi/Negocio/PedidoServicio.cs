using RestApi.Datos;
using RestApi.Entidades;

namespace RestApi.Negocio;

public class PedidoServicio(IPedidoRepositorio repo)
{
    private static readonly string[] EstadosValidos = ["Pendiente", "Preparando", "Listo", "Entregado", "Cancelado"];
    private static readonly string[] EstadosActivos = ["Pendiente", "Preparando", "Listo"];

    public Task<List<Pedido>> ListarAsync() =>
        repo.ObtenerTodasAsync();

    public async Task<List<Pedido>> ObtenerActivosAsync()
    {
        var pedidos = await repo.ObtenerTodasAsync();
        return pedidos.Where(p => EstadosActivos.Contains(p.Estado)).ToList();
    }

    public async Task<Pedido> ObtenerAsync(int id) =>
        await repo.ObtenerPorIdAsync(id)
        ?? throw new KeyNotFoundException(
               $"No existe el pedido {id}.");

    public Task<List<Pedido>> ObtenerPorMesaAsync(int mesaId) =>
        repo.ObtenerPorMesaAsync(mesaId);

    public async Task<int> CrearAsync(Pedido p)
    {
        ValidarPedido(p);
        p.Fecha = DateTime.Now;
        p.Estado = "Pendiente";
        return await repo.AgregarAsync(p);
    }

    public async Task AvanzarAsync(int id)
    {
        var pedido = await ObtenerAsync(id);
        pedido.Estado = ObtenerSiguienteEstado(pedido.Estado);
        await repo.ActualizarAsync(pedido);
    }

    public async Task ActualizarAsync(Pedido p)
    {
        ValidarEstado(p.Estado);
        if (!await repo.ActualizarAsync(p))
            throw new KeyNotFoundException(
                $"No existe el pedido {p.Id}.");
    }

    public async Task EliminarAsync(int id)
    {
        if (!await repo.EliminarAsync(id))
            throw new KeyNotFoundException(
                $"No existe el pedido {id}.");
    }

    private void ValidarPedido(Pedido p)
    {
        if (p.MesaId <= 0)
            throw new ArgumentException(
                "El ID de mesa debe ser válido.");
    }

    private void ValidarEstado(string estado)
    {
        if (!EstadosValidos.Contains(estado))
            throw new ArgumentException(
                $"Estado inválido. Valores válidos: {string.Join(", ", EstadosValidos)}");
    }

    private string ObtenerSiguienteEstado(string estadoActual)
    {
        return estadoActual switch
        {
            "Pendiente" => "Preparando",
            "Preparando" => "Listo",
            "Listo" => "Entregado",
            "Entregado" => "Entregado",
            "Cancelado" => "Cancelado",
            _ => throw new ArgumentException($"Estado desconocido: {estadoActual}")
        };
    }
}
