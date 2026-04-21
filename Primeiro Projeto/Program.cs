using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Primeiro_Projeto
{

    internal class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Digite o seu nome:");
            string Nome = Console.ReadLine();
            
            Console.WriteLine("Digite a Sua Idade:");
            UInt16 Idade = Convert.ToUInt16(Console.ReadLine());

            Console.WriteLine("Digite o Número Do seu Documento:");
            string Documento = Console.ReadLine();

            Console.WriteLine("Digite o nome da sua Rua:");
            string NomeDaRua = Console.ReadLine();


            Console.WriteLine("Digite o Número da sua casa: ");
            UInt32 NumeroDaCasa = Convert.ToUInt32(Console.ReadLine());

            Console.WriteLine("Informe o seu Genero. Pressione  F para feminino e M para Masculino");
            string Genero = Console.ReadKey(true).KeyChar.ToString();

            // nesse Projeto estou inserindo dados do usuario para que o copilador possa me retorna de acorod o que estou solicitando

            Console.WriteLine("Ola " + Nome);
            Console.WriteLine("Você tem " + Idade + "Anos de idade. ");
            Console.WriteLine("O numero do Seu Documento informado é:"  + Documento);
            Console.WriteLine("O nome da sua rua é:"  + NomeDaRua);
            Console.WriteLine("O número da sua casa é:"  + NumeroDaCasa);
            Console.WriteLine("O Genero Informado é:"  + Genero);

            Console.WriteLine("Precione qualquer tecla para encerrar o Projeto!");

            Console.ReadKey();





        }
    }
}





