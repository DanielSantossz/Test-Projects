namespace ProjetoPOO.Entities
{
    class Funcionario
    {
        public string Name;
        public double SalarioBruto;
        public int Imposto;

        public Funcionario()
        {
        }

        public Funcionario(string name, double salarioBruto, int imposto)
        {
            Name = name;
            SalarioBruto = salarioBruto;
            Imposto = imposto;
        }
        public double SalarioLiquido()
        {
            return SalarioBruto - Imposto;
        }

        public void AumentarSalario(double porcentagem)
        {
         SalarioBruto += SalarioBruto * porcentagem / 100.0;
        }
            
        
    }
}