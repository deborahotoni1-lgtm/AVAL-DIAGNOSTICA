namespace AV._DIAG__QUESTÃO_2
{
   class Intervalo_num
  {
        static void Main() {
            Console.Write("Digite o número inicial: ");
            int inicio = int.Parse(Console.ReadLine()!);

            Console.Write("Digite o número final: ");
            int fim = int.Parse(Console.ReadLine()!);

            if (inicio < fim) {
                for (int i = inicio; i <= fim; i++){
                Console.WriteLine(i);
                }
            }
            else
            {
              Console.WriteLine("O número inicial é maior que o número final");
            }
        }
    }
}