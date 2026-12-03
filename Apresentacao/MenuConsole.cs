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
                    // TODO: Buscar quartos disponível
                    break;
                case "3":
                    // TODO: Simular orçamento 
                    break;
                case "4":
                    // TODO: Realizar o check-in
                    break;
                case "5":
                    // TODO: Registrar consumo
                    break;
                case "6":
                    // TODO: Realizar o check-out
                    break;
                case "7":
                    // TODO: Concluir limpeza do quarto
                    break;
                case "8":
                    // TODO: Listar hospedagens ativas
                    break;
                case "9":
                    // TODO: Consultar faturamento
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
    }
}
