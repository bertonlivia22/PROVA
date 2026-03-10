using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PROVA
{
    public class Gerente : Funcionario
    {
        public override  void CalcularBonificacao()
        {
           Console.WriteLine(Salario + "500")
        }

        
    }
}