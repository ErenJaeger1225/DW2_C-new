using RestApi.Entidades;

namespace RestApi.Datos;

    public interface IUsuarioRepositorio
    {
        Task<List<Usuario>> ListarAsync();
        Task<Usuario?> ObtenerPorCorreoAsync(string correo);
        Task<bool> ExisteCorreoAsync(string correo);
        Task AgregarAsync(Usuario u);
    }

