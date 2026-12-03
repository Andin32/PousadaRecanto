using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PousadaRecanto.Dominio;

namespace PousadaRecanto.Aplicacao
{
    internal class GerenciadorPousada {
        private readonly List<Quarto> _quartos = new List<Quarto>();
        private readonly List<Hospedagem> _hospedagens = new List<Hospedagem>();

        public void CadastrarQuarto(Quarto QuartoAtual) {
            if (_quartos == null)
                throw new ArgumentException("Informe o quarto.");
            foreach (Quarto existente in _quartos) {
                if (existente.Numero == QuartoAtual.Numero)
                    throw new InvalidOperationException($"Já existe um quarto com o número {QuartoAtual.Numero}");
            }
            _quartos.Add(QuartoAtual);
        }
        private Quarto BuscarQuarto(int _numero) {
            foreach (Quarto QuartoNaLista in _quartos) {
                if (QuartoNaLista.Numero == _numero)
                    return QuartoNaLista;
            }
            throw new InvalidOperationException($"Quarto {_numero} não encontrado.");
        }
        private bool CpfPossuiHospedagemAtiva(string CPFBuscado) {
            foreach (Hospedagem HospedagemNaLista in _hospedagens)
                if (HospedagemNaLista.Ativa && HospedagemNaLista.Hospede.CPF == CPFBuscado)
                    return true;

            return false;
        }
        private Hospedagem BuscarHospedagemAtiva(int NumeroQuarto) {
            BuscarQuarto(NumeroQuarto);

            foreach (Hospedagem HospedagemNaLista in _hospedagens)
                if (HospedagemNaLista.Ativa && HospedagemNaLista.Quarto.Numero == NumeroQuarto)
                    return HospedagemNaLista;

            throw new InvalidOperationException($"O quarto {NumeroQuarto} não possui hospedagem ativa"); 
        }
        public List<Quarto> ListarQuartos(){
            return new List<Quarto>(_quartos);        
        }
        public List<Hospedagem> ListarHospedagensAtivas(){
            List<Hospedagem> SomenteAtivas = new List<Hospedagem>();

            foreach (Hospedagem HospedagemNaLista in _hospedagens)
                if (HospedagemNaLista.Ativa)
                    SomenteAtivas.Add(HospedagemNaLista);

            return SomenteAtivas;
        } 
        public List<Quarto> listarQuartosDisponiveis(int quantidadeHospedes) {
            List<Quarto> _disponiveis = new List<Quarto>();
            
            foreach (Quarto quartoDaLista in _quartos){
                bool quartoVago = quartoDaLista.Status == StatusQuarto.Disponivel;
            
                if (quartoVago && quartoDaLista.ComportaHospedes(quantidadeHospedes))
                    _disponiveis.Add(quartoDaLista);
            }
            return _disponiveis;
        }
        public decimal SimularValor(int NumeroQuarto, int QuantidadeHospedes, int Noite){
            Quarto quarto = BuscarQuarto(NumeroQuarto);
            return quarto.CalcularValorHospedagem(Noite, QuantidadeHospedes);
        }
        public Hospedagem RealizarCheckIn(int NumeroQuarto, Hospede Hospede, int QuantidadeHospedes, int Noites){
            Quarto quarto = BuscarQuarto(NumeroQuarto);

            Hospedagem hospedagem = new Hospedagem(Hospede, quarto, QuantidadeHospedes, Noites);

            if (CpfPossuiHospedagemAtiva(Hospede.CPF)) {
                throw new InvalidOperationException($"O CPF {Hospede.CPF} já possui uma hospedagem ativa.");
            }
            quarto.Ocupar();
            _hospedagens.Add(hospedagem);
            return hospedagem;          
        }
        public void RegistrarConsumo(int NumeroQuarto, string Descricao, decimal ValorUnidade, int Quantidade){
            Hospedagem hospedagem = BuscarHospedagemAtiva(NumeroQuarto);
            Consumo consumoDaVez = new Consumo(Descricao, ValorUnidade, Quantidade);
            hospedagem.AdicionarConsumo(consumoDaVez);
        }
        public Hospedagem RealizarCheckOut(int NumeroQuarto){
            Hospedagem hospedagem = BuscarHospedagemAtiva(NumeroQuarto);
            hospedagem.Encerrar();
            hospedagem.Quarto.Liberar();

            return hospedagem;
        }
        public void ConcluirLimpeza(int NumeroQuarto){
            Quarto quarto = BuscarQuarto(NumeroQuarto);
            quarto.ConcluirLimpeza();
        }
        public decimal CalcularFaturamento(){
            decimal total = 0;

            foreach (Hospedagem hospedagem in _hospedagens)
                if (!hospedagem.Ativa)
                    total = total + hospedagem.CalcularValorTotal();

            return total;
        }
    }   
}
