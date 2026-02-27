
using System;
using ProjetoPOO.Entities;
namespace ProjetoPOO
{
    class Program
    {
        static void Main(string[] args)
        {
            Funcionario f = new Funcionario();
            System.Console.WriteLine("Ïnsira os dados do funcionario: ");

            System.Console.Write("Name: ");
            f.Name = Console.ReadLine();
            System.Console.WriteLine();
            System.Console.Write("Salario Bruto: ");
            f.SalarioBruto = Double.Parse(Console.ReadLine());
            System.Console.WriteLine();
            System.Console.Write("Imposto: ");
            f.Imposto = int.Parse(Console.ReadLine());
            
            System.Console.WriteLine("Funcionário:  " 
            + f.Name 
            + " "
             + "R$" 
             + f.SalarioLiquido());
           System.Console.WriteLine("Digite a porcentagem para aumentar o salário: ");
           double porcentagem = double.Parse(Console.ReadLine());
           f.AumentarSalario(porcentagem);
           System.Console.WriteLine();
           System.Console.WriteLine("Dados atualizados: "
            + f.Name + ", R$" + f.SalarioLiquido());
        }
    }
}