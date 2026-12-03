using PousadaRecanto.Aplicacao;
using PousadaRecanto.Apresentacao;
using PousadaRecanto.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PousadaRecanto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* try{
                 Console.WriteLine("Digite um número");
                 int idade = int.Parse(Console.ReadLine());

                 if (idade < 0)
                     throw new InvalidOperationException("Sua idade não pode ser menor que 0");

             } catch (FormatException e) {
                 Console.WriteLine("O que você digite não era um número");
             } catch ( InvalidOperationException tanto){
                 Console.WriteLine(tanto.Message);
             }
             Console.WriteLine("Fim do programa");
         }

     }*/
            //teste
            /* QuartoPadrao quartoPadrao1 = new QuartoPadrao(101, 50m);
             QuartoPadrao quartoPadrao2 = new QuartoPadrao(102, 75m);

             QuartoLuxo quartoLuxo1 = new QuartoLuxo(201, 80m);
             QuartoLuxo quartoLuxo2 = new QuartoLuxo(202, 120m);

             QuartoPresidencial quartoPresidencial1 = new QuartoPresidencial(501, 0200m);
             QuartoPresidencial quartoPresidencial2 = new QuartoPresidencial(502, 300m);

             quartoPadrao1.Ocupar();
             quartoPadrao2.Ocupar();

             quartoLuxo1.Ocupar();

             quartoPresidencial1.Ocupar();

             Console.WriteLine("O Quarto Luxo 2 está " + quartoLuxo2.Status);*/
            GerenciadorPousada gerenciadorGeral = new GerenciadorPousada();
            DadosIniciais.Carregar(gerenciadorGeral);

            MenuConsole menuConsole = new MenuConsole(gerenciadorGeral);
            menuConsole.Execultar();
        }
        
    }

}
