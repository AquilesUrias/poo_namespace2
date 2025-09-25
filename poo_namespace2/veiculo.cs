using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace veiculoSenai
{
    public class Veiculo
    {
        public int qtdepneu;
        public int potencia;

        public void ExibirVeiculo()
        {
            Console.WriteLine($"Quantidade de pneus: {qtdepneu}, Potência: {potencia}");
        }
    }
}
