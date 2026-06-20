using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS___Pizzaria
{
    class Bebida : Produto
    {
        public string Marca { get; set; }
        public string Tamanho { get; set; }

        public override void Mostrar()
        {
            Console.WriteLine(
                Nome +
                " | " + Descricao +
                " | R$ " + Preco.ToString("F2"));
        }
    }
}
