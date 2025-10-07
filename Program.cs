using System;
namespace Atividade
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Informe um Nome:");
            string var_nome = Console.ReadLine();
            Console.WriteLine("Informe o Endereço");
            string var_endereco = Console.ReadLine();
            Console.WriteLine("O Cliente é pessoa Fisica (f) ou Pessoa Juridica (j)?");
            string var_tipo = Console.ReadLine();
            if (var_tipo == "f")
            {
                Pessoa_Fisica pf = new Pessoa_Fisica();
                pf.nome = var_nome;
                pf.endereco = var_endereco;
                Console.WriteLine("Digite o CPF:");
                pf.cpf = Console.ReadLine();
                Console.WriteLine("Digite o RG:");
                pf.rg = Console.ReadLine();
                Console.WriteLine("Informe o valor da compra:");
                float val_pag = float.Parse(Console.ReadLine());
                pf.Pagar_Imposto(val_pag);
                Console.WriteLine($"Nome:{pf.nome}, Total a pagar: {pf.total}");
            } else if (var_tipo == "j") {
                Pessoa_Juridica pj = new Pessoa_Juridica();
                pj.nome = var_nome;
                pj.endereco = var_endereco;
                Console.WriteLine("Digite o CNPJ:");
                pj.cnpj = Console.ReadLine();
                Console.WriteLine("Digite o IE:");
                pj.ie = Console.ReadLine();
                Console.WriteLine("Informe o valor da compra:");
                float val_pag = float.Parse(Console.ReadLine());
                pj.Pagar_Imposto(val_pag);
                Console.WriteLine($"Nome:{pj.nome}, Total a pagar: {pj.total}");

            }
        }
    }
}