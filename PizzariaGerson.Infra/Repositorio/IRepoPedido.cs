using PizzariaGerson.Entidades;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PizzariaGerson.Infra.Repositorio
{
    public interface IRepoPedido : IRepo<Pedido>
    {
        Pedido ListPedidoByItem(Guid id);

    }
}
