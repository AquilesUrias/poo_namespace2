using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using veiculoSenai;
using motoSenai;
using carroSenai;

namespace poo_namespace2
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Carro carro = new Carro();
            carro.ano = 2020;
            carro.marca = "Ford";
            carro.preco = 80000;
            carro.ExibirCarro();

            Veiculo veiculo1 = new Veiculo();
            veiculo1.qtdepneu = 4;
            veiculo1.potencia = 150;
            veiculo1.ExibirVeiculo();

            Moto moto = new Moto();
            moto.ano = 2022;
            moto.marca = "Honda";
            moto.preco = 15000;
            moto.ExibirMoto();

            Veiculo veiculo2 = new Veiculo();
            veiculo2.qtdepneu = 2;
            veiculo2.potencia = 150;
            veiculo2.ExibirVeiculo();

        }
    }
}
