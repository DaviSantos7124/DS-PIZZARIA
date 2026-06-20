using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS___Pizzaria
{
    class Pizza : Produto
    {
        public string Sabor { get; set; }
        public string Tamanho { get; set; }

        public override void Mostrar()
        {
            Console.WriteLine(
                Nome +
                " | Sabor: " + Sabor +
                " | Tamanho: " + Tamanho +
                " | " + Descricao +
                " | R$ " + Preco.ToString("F2"));
        }
    }
}
