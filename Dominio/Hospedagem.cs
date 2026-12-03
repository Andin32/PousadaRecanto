using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PousadaRecanto.Dominio
{
    internal class Hospedagem{
        public readonly List<Consumo> _consumos = new List<Consumo>();
        public IReadOnlyList<Consumo> Consumos => _consumos.AsReadOnly();

        public Hospede Hospede { get; private set; }
        public Quarto Quarto { get; private set; }
        public int QuantidadeHospedes { get; private set; }
        public int Noites { get; private set; }
        public bool Ativa { get; private set; }

        public Hospedagem(Hospede _hospede, Quarto _quarto, int _quantidadeHospedes, int _noites){
            if (_hospede == null)
                throw new ArgumentException("Informe o Hóspede responsável.");
            if (_quarto == null)
                throw new ArgumentException("Informe o quarto.");

            _quarto.ValidarHospedagem(_noites, _quantidadeHospedes);

            Ativa = true;
            Hospede = _hospede;
            Quarto = _quarto;
            QuantidadeHospedes = _quantidadeHospedes;
            Noites = _noites;

        }
        public void AdicionarConsumo(Consumo ConsumoAtual){
            if (!Ativa)
                throw new InvalidOperationException("A hospedagem já foi encerrada.");
            if (ConsumoAtual == null)
                throw new ArgumentException("Informe o consumo");

            _consumos.Add(ConsumoAtual);                

        }
        public void Encerrar(){
            if (!Ativa)
                throw new InvalidOperationException("A hospedagem já foi encerrada.");

            Ativa = false;
        }
        public decimal CalcularValorDiarias(){
            return Quarto.CalcularValorHospedagem(Noites, QuantidadeHospedes);
        }
        public decimal CalcularValorConsumo(){
            decimal total = 0m;

            foreach(Consumo consumo in _consumos){
                total = total + consumo.Subtotal;
            }
            return total;
        }
        public decimal CalcularValorTotal(){
            return CalcularValorDiarias() + CalcularValorConsumo();
        }
    }
}
