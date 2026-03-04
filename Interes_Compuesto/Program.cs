namespace Interes_Compuesto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Variables para el cálculo del interés compuesto
            decimal m; //Capital inicial depositado
            decimal X; // Tasa de interes anual en porcentaje
            int n; // Número de años que se mantendrá el dinero depositado

            Console.WriteLine("Ingrese el valor del capital inicial"); //Validando el capital inicial
            while (!decimal.TryParse(Console.ReadLine(), out m))
            {
                Console.WriteLine("Ingrese un valor decimal válido para el valor del capital inicial.");
            }

            Console.WriteLine("Ingrese el valor de la tasa de interes anual en %");  //Validando tasa de interes anual en 
            while (!decimal.TryParse(Console.ReadLine(), out X))
            {
                Console.WriteLine("Ingrese un valor decimal valido para la tasa de interes anual");
            }

            Console.WriteLine("Ingrese los años que se mantendra el capital"); //Validando los años que se mantendra el capital.
            while (!int.TryParse(Console.ReadLine(), out n))
            {
                Console.WriteLine("Ingrese un valor entero positivo para los años de vida útil del activo ");
            }
            if (n < 0) //Validando que los años no sean negativos.
            {
                Console.WriteLine("Los años de vida útil no pueden ser negativos. Por favor, ingrese un valor entero positivo.");
                return;
            }

            Console.WriteLine($"El monto total es: ${CalcularMontoTotal(m,X,n):F2}");
        }
        public static decimal CalcularMontoTotal(decimal m, decimal X, int n)
        {
            if(n == 0) 
            {
                return m;
            }
            decimal i = X/ 100; // Convertir la tasa de interés a decimal
            return CalcularMontoTotal(m, i, n - 1) * (1 + i);
        }


    }
}
