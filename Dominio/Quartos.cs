using PousadaRecanto.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PousadaRecanto.Dominio { 

    internal abstract class Quarto{
       
        //  Public int Numero {get; private set;}
        //   private int Numero;
        // public int GetNumero() {
        // return Numero;
        //   }
        //  public void SetNumero(int _numero) {
        //Numero = _numero;
        //   }
       
     private const int MaximoNoites = 30;
     public int Numero { get; private set; }
     public decimal ValorDiario { get; private set; }
     public StatusQuarto Status { get; private set; }
     public abstract string Tipo { get; }
     public abstract int CapacidadeMaxima { get; }
     
     protected Quarto(int _numero, decimal _valorDiario) {
            if (_numero <= 0) {
                throw new ArgumentException("O número do quarto deve ser maior que 0.");
            }
            if (_valorDiario < 0) {
                throw new ArgumentException("Valor da diária deve ser 0 ou maior.");
            }

            Numero = _numero;
            ValorDiario = _valorDiario;
            Status = StatusQuarto.Disponivel;
        }
        public bool ComportaHospedes(int _qtdHospedes) {
            return _qtdHospedes >= 1 && _qtdHospedes <= CapacidadeMaxima;
         }
        public void ValidarHospedagem(int _noites, int _qtdHospedes){
            if (ComportaHospedes(_qtdHospedes) == false)
            
                throw new ArgumentException("O quarto não funciona com essa capacidade");

                if (_noites < 1 || _noites > MaximoNoites) 
                    throw new ArgumentException($"O número de noites deve ser entre 1 e {MaximoNoites}");
            }   
        public virtual decimal CalcularValorHospedagem(int _noites, int _qtdHospedes) {
            return ValorDiario * _noites;
        }
        
        
     //Essa função ainda será contruída, precisamos mudar o status do quarto
     public void Ocupar() {
            if (Status != StatusQuarto.Disponivel)
                throw new InvalidOperationException($"O quarto {Numero} não está disponível.");

            Status = StatusQuarto.Ocupado;
        }
     public void Liberar(){
            if (Status != StatusQuarto.Ocupado)
                throw new InvalidOperationException($"O quarto {Numero} não está Ocupado.");

            Status = StatusQuarto.EmLimpeza;
        }
     public void ConcluirLimpeza(){
            if (Status != StatusQuarto.EmLimpeza)
                throw new InvalidOperationException($"O quarto {Numero} não está em limpeza.");

            Status = StatusQuarto.Disponivel;        }  

    }
}
