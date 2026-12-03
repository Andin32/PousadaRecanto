using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PousadaRecanto.Dominio;

namespace PousadaRecanto.Aplicacao
{
    internal static class DadosIniciais{
        public static void Carregar(GerenciadorPousada gerenciador) { 
        gerenciador.CadastrarQuarto(new QuartoPadrao(101, 150m));
        gerenciador.CadastrarQuarto(new QuartoPadrao(102, 150m));

        gerenciador.CadastrarQuarto(new QuartoPadrao(201, 270m));
        gerenciador.CadastrarQuarto(new QuartoPadrao(202, 270m));

        gerenciador.CadastrarQuarto(new QuartoPadrao(301, 480m));
        }
    }
}
