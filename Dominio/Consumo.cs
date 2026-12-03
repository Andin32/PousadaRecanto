using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PousadaRecanto.Dominio
{
    internal class Consumo{
        public string Descricao { get; private set; }
        public decimal ValorUnitario { get; private set; }
        public int Quantidade { get; private set; }

        public decimal Subtotal => Quantidade * ValorUnitario;
        public Consumo(string _descricao, decimal _valorUnitario, int _quantidade){
            if (string.IsNullOrWhiteSpace(_descricao))
                throw new ArgumentException("A descrição do consumo é obtigatória.");
            if (_valorUnitario <= 0)
                throw new ArgumentException("O valor unitário deve ser maior que zero.");
            if (_quantidade < 1)
                throw new ArgumentException("A quantidade deve ser de pelo menos 1.");

            Descricao = _descricao.Trim();
            ValorUnitario = _valorUnitario;
            Quantidade = _quantidade;

        }
        /// <summary>
        /// Só utilizar essa função quando o item incorreto for registrado!
        /// </summary>
        /// <param name="_descricaoCorrogida"></param>
        
        public void AlterarDescricao(string _descricaoCorrigida){
            Descricao = _descricaoCorrigida;
        }
    }
}
