using PousadaRecanto.Aplicacao;
using PousadaRecanto.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PousadaRecanto.Apresentacao
{
    internal class MenuConsole {
        private GerenciadorPousada Gerenciador;
        public MenuConsole(GerenciadorPousada _gerenciador) {
            Gerenciador = _gerenciador;
        }
        public void Execultar(){
            string opcao;
            do { 

                ExibirMenu();
                Console.WriteLine("Digite uma opção:");
                opcao = Console.ReadLine();
                try
                {
                    ExecularOpcao(opcao);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.WriteLine();
            } while (opcao != "0");
        }

        private void ExibirMenu()
        {
            Console.WriteLine("====== POUSADA RECANTO DA SERRA ======");
            Console.WriteLine("1 - Listar Quartos");
            Console.WriteLine("2 - Buscar quartos disponível");
            Console.WriteLine("3 - Simular orçamento");
            Console.WriteLine("4 - Realizar o check-in");
            Console.WriteLine("5 - Registrar consumo");
            Console.WriteLine("6 - Realizar o check-out");
            Console.WriteLine("7 - Concluir limpeza do quarto");
            Console.WriteLine("8 - Listar hospedagens ativas");
            Console.WriteLine("9 - Consultar faturamento");
            Console.WriteLine("0 - Sair");
        }
        private void ExecularOpcao(string OpcaoSelecionada)
        {
            switch (OpcaoSelecionada)
            {
                case "1":
                    ListarQuartos();
                    break;
                case "2":
                    BuscarDisponiveis();
                    break;
                case "3":
                    SimularOrcamento();
                    break;
                case "4":
                    RealizarCheckIn();
                    break;
                case "5":
                    RegistrarConsumo();
                    break;
                case "6":
                    RealizarCheckOut();
                    break;
                case "7":
                    ConcluirLimpeza();
                    break;
                case "8":
                    ListarHospedagemAtivas();
                    break;
                case "9":
                    ConsultarFaturamento();
                    break;
                case "0":
                    Console.WriteLine("Até Logo!");
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
        private void ExibirQuartos(List<Quarto> Quartos){
            Console.WriteLine("N° Tipo Cap. Diária Status");
            foreach(Quarto q in Quartos){
                Console.WriteLine($"{q.Numero} {q.Tipo} {q.CapacidadeMaxima} {q.Status}");
            }
        }
        private void ListarQuartos(){
            ExibirQuartos(Gerenciador.ListarQuartos());

        }
        private void BuscarDisponiveis(){
            int hospedes = LerInteiro("Quantidade de hóspede:");

            List<Quarto> disponiveis = Gerenciador.listarQuartosDisponiveis(hospedes);

            if (disponiveis.Count == 0)
                Console.WriteLine("Nenhum quarto disponível:");
            else
                ExibirQuartos(disponiveis);
        }
        private void SimularOrcamento(){
            int numero = LerInteiro("Número do quarto: ");
            int hospedes = LerInteiro("Quantidade de hóspedes: ");
            int noites = LerInteiro("Quantidade de noites: ");

            decimal valorEstimado = Gerenciador.SimularValor(numero, hospedes, noites);
            Console.WriteLine($"Valor estimado da hospedagem: {valorEstimado:C}");
        }
        private void RealizarCheckIn(){
            int numero = LerInteiro("Número do quarto: ");
            string nome = LerTexto("Nome  do Hóspede responsável: ");
            string cpf = LerTexto("CPF (somene números: ");
            string telefone = LerTexto("Telefone: ");
            int qtsPessoas = LerInteiro("Quantidade de hóspedes: ");
            int noites = LerInteiro("Quantidade de noites: ");

            Hospede hospede = new Hospede(nome, cpf, telefone);
            Hospedagem hospedagem = Gerenciador.RealizarCheckIn(numero, hospede, qtsPessoas, noites);

            decimal diarias = hospedagem.CalcularValorDiarias();
            Console.WriteLine($"\nCheck-in realizado para {hospede.Nome}");
            Console.WriteLine($"Valor previsto das diárias: {diarias:C}");
        }
        private void RegistrarConsumo(){
            int numero = LerInteiro("Numero do quarto: ");
            string descricao = LerTexto("Descrição do item: ");
            decimal valor = LerDecimal("Valor unitário: ");
            int quantidade = LerInteiro("Quantidade: ");

            Gerenciador.RegistrarConsumo(numero, descricao, valor, quantidade);
            Console.WriteLine("\nConsumo registrado com sucesso. ");
        }
        private void ExibirExtrato(Hospedagem h){
            Console.WriteLine($"\n=== EXTRATO QUARTO {h.Quarto.Numero} ===\n");
            Console.WriteLine($"Cliente: {h.Hospede.Nome} (CPF {h.Hospede.CPF})");
            Console.WriteLine($"Hóspedes: {h.QuantidadeHospedes} | Noites: {h.Noites}");
            Console.WriteLine($"Diáris: {h.CalcularValorDiarias():C}");
            
            Console.WriteLine("Consumo:");
            if (h.Consumos.Count == 0)
                Console.WriteLine(" (nenhum");

            foreach (Consumo c in h.Consumos) 
                Console.WriteLine($"{c.Quantidade} x {c.Descricao} ({c.ValorUnitario:C}) = ({c.Subtotal:C}");


            Console.WriteLine($"Total de consumos: {h.CalcularValorConsumo():C}");
            Console.WriteLine($"TOTAL GERAL: {h.CalcularValorTotal():C}");
            }
        private void RealizarCheckOut() {
            int numero = LerInteiro("Número do quarto: ");
            Hospedagem hospedagem = Gerenciador.RealizarCheckOut(numero);
            ExibirExtrato(hospedagem);

        }
        private void ConcluirLimpeza(){
            int numero = LerInteiro("Número do quarto: ");
            Gerenciador.ConcluirLimpeza(numero);
            Console.WriteLine($"Quarto {numero} Liberado e disponível. ");

        }
        private void ListarHospedagemAtivas(){
            List<Hospedagem> ativas = Gerenciador.ListarHospedagensAtivas();

            if (ativas.Count == 0)
            {
                Console.WriteLine("Nenhum hospedagem ativa no momento.");
                return;
            }
                foreach (Hospedagem h in ativas){
                    Console.WriteLine($"Quarto {h.Quarto.Numero} | {h.Hospede.Nome} | {h.Noites} noites | Parcial: {h.CalcularValorTotal():C}");

                }            
        }
        private void ConsultarFaturamento(){
            decimal faturamento = Gerenciador.CalcularFaturamento();
            Console.WriteLine($"FATURAMENTO TOTAL: {faturamento:C}");
        }

        private string LerTexto(string rotulo){
            Console.Write(rotulo);
            string texto = Console.ReadLine();
            return texto == null ? "" : texto.Trim();
        }
        private int LerInteiro(string rotulo){
            while (true){
                if (int.TryParse(LerTexto(rotulo), out int valor))
                    return valor;

                Console.WriteLine("Digite um número inteiro válido.");
            }
        }
        private decimal LerDecimal(string rotulo) { 
            while (true){
                if (decimal.TryParse(LerTexto(rotulo), out decimal valor))
                    return valor;

                Console.WriteLine("Digite um número válido (ex: 5,90).");
            }
        }
    }
}
