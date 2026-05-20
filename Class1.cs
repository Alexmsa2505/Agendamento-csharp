using System.ComponentModel.Design;
using System.Globalization;
using System.Reflection.Metadata;
using System.Runtime.InteropServices.Java;

namespace TesteNot
{
    internal class Program
    {
        class Funcionario
        {
            private string nome;
            private double salario;

            public string Nome
            {
                get
                {
                    return nome;
                }
            }
            public double Salario
            {
                get
                {
                    return salario;
                }
            }

            public void ExibirDados()
            {
                Console.WriteLine($"Nome: {Nome}\n" +
                    $"Salario: {Salario}");
            }
        }
    }
}