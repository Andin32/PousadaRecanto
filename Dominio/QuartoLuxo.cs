using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PousadaRecanto.Dominio{
    internal class QuartoLuxo : Quarto
    {
        private const decimal ValorDoCafe = 30m;
        public QuartoLuxo(int _numero, decimal _valorDiaria) : base(_numero, _valorDiaria) { }
        public override string Tipo => "Luxo";
        public override int CapacidadeMaxima => 3;

        public override decimal CalcularValorHospedagem(int _qtdNoites, int _qtdHospedes)
        {
            decimal valorEstadia = base.CalcularValorHospedagem(_qtdNoites, _qtdHospedes);

            decimal valorCafe = _qtdHospedes * _qtdNoites * ValorDoCafe;

            return valorEstadia + valorCafe;
        }
      }
    }
    

