namespace Aula_6_Console_app
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Polimorfismo de instrumentos musicais
            List<Instrumento> instrumentos = new List<Instrumento>
            {
                new Violao(),
                new Bateria()
            };

            foreach (var instrumento in instrumentos)
            {
                instrumento.Tocar();
            }
            Console.WriteLine();

            // Sobrecarga de Cálculo de áreas
            AreaCalc areaCalc = new AreaCalc();
            Console.WriteLine($"Área do quadrado: {areaCalc.Calcular(6.0):F2}");
            Console.WriteLine($"Área do retângulo: {areaCalc.Calcular(4.5, 5.0):F2}");
            Console.WriteLine($"Área do círculo: {areaCalc.Calcular(3.3, true):F2}");
            Console.ReadLine();
        }
    }

    public class Instrumento
    {
        public virtual void Tocar()
        {
            Console.WriteLine("Som genérico de instrumento.");
        }
    }

    public class Violao : Instrumento
    {
        public override void Tocar()
        {
            Console.WriteLine("Som de violão.");
        }
    }

    public class Bateria : Instrumento
    {
        public override void Tocar()
        {
            Console.WriteLine("Som de Bateria.");
        }
    }


    public class AreaCalc
    {
        public double Calcular(double lado)
        {
            return Math.Pow(lado, 2);
        }

        public double Calcular(double largura, double altura)
        {
            return largura * altura;
        }

        public double Calcular(double raio, bool circulo)
        {
            if (circulo == true)
            {
                return Math.PI * Math.Pow(raio, 2);
            }
            return 0;
        }
    }
}
