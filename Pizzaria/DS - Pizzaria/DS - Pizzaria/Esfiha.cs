using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS___Pizzaria
{
    class Esfiha : Produto
    {
        public string Sabor { get; set; }

        public override void Mostrar()
        {
            Console.WriteLine(
                Nome +
                " | Sabor: " + Sabor +
                " | " + Descricao +
                " | R$ " + Preco.ToString("F2"));
        }
    }
}
