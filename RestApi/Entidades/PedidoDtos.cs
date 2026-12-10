namespace RestApi.Entidades;

  
        public record ItemPedido(int PlatoId, int Cantidad);
        public record NuevoPedido(int MesaNumero,
                                  string? Observacion,
                                  List<ItemPedido> Items);

        public record PedidoDto(int Id, int Mesa,
                                string Estado, decimal Total);
 
