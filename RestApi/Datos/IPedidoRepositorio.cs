namespace RestApi.Datos;
using RestApi.Entidades;

public interface IPedidoRepositorio
{
    public Task<List<Pedido>> ObtenerTodasAsync();
    public Task<Pedido?> ObtenerPorIdAsync(int id);
    public Task<List<Pedido>> ObtenerPorMesaAsync(int mesaId);
    public Task<int> AgregarAsync(Pedido p);
    public Task<bool> ActualizarAsync(Pedido p);
    public Task<bool> EliminarAsync(int id);
}
