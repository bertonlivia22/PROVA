using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PROVA
{
    public  abstract class Funcionario
    {
        public string Nome { get; set; }
        private string CPF { get; set; }
        private int Registro { get; set; }
        private float Salario { get; set; }
        
        public void BaterPonto()
        {
            Console.WriteLine(Nome + "Ponto batido");
        }
         
        public void ReceberPagamento()
        {
            Console.WriteLine(Nome + "Recebeu o pagamento");
        }

        public abstract void CalcularBonificacao();
    }
}