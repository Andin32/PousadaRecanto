using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PousadaRecanto.Dominio { 
    internal class Hospede{
        public string Nome { get; private set; }
        public string CPF { get; private set; }
        public string Telefone { get; private set; }

        public Hospede(string _nome, string _CPF, string _telefone){
            if (string.IsNullOrWhiteSpace(_nome) || _nome.Trim().Length < 3)
                throw new ArgumentException("O Hóspede tem que ter um nome válido!");

            if (!CPFValido(_CPF))
                throw new ArgumentException("O CPF deve ter exatamente 11 dígitos");
            

            Nome = _nome.Trim();
            CPF = _CPF;
            Telefone = _telefone;
       
        }
        private bool CPFValido(string _cpf){
            if (_cpf == null || _cpf.Length != 11)
                return false;

            foreach (char caractere in _cpf){
                if (!char.IsDigit(caractere))
                    return false;
            }

            return true;

        }
    }
}
