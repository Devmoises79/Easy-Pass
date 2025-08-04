using System;
using System.Linq;
using System.Text.RegularExpressions;

class EasyPass
{
    static void Main()
    {
        bool continuar = true;

        while (continuar)
        {
            Console.Clear();
            Console.WriteLine("====== Bem-vindo ao EasyPass - Sua jornada começa aqui! ======");

            // Validação do nome completo (somente letras e pelo menos dois nomes)
            string nome;
            do
            {
                Console.Write("Digite seu nome completo: ");
                nome = Console.ReadLine().Trim();

                if (!ValidarNome(nome))
                    Console.WriteLine("Nome inválido. Digite seu nome completo, usando apenas letras e ao menos um sobrenome.");
            } while (!ValidarNome(nome));

            Console.WriteLine($"\n===== EasyPass =======");
            Console.WriteLine($"Bem-vindo, {nome.Split()[0]}!");

            // Escolha do pacote
            int pacote = ObterOpcao("Escolha um pacote de viagem:\n1 - Família (3 ou mais pessoas)\n2 - Casal\n3 - Individual", 1, 3);

            int quantidade = 1;
            if (pacote == 1)
            {
                do
                {
                    Console.Write("Quantas pessoas irão viajar? (mínimo 3): ");
                    int.TryParse(Console.ReadLine(), out quantidade);
                } while (quantidade < 3);
            }
            else if (pacote == 2)
            {
                quantidade = 2;
            }

            // Obter idades dos passageiros e validar emancipação se necessário
            int[] idades = new int[quantidade];
            int maioresDeIdade = 0;

            for (int i = 0; i < quantidade; i++)
            {
                Console.WriteLine($"\nPassageiro {i + 1}:");
                idades[i] = ObterIdade();

                if (idades[i] >= 18)
                    maioresDeIdade++;
            }

            // Regra especial para pacote família:
            // Se não houver maior de idade no grupo, bloqueia a compra
            if (pacote == 1 && maioresDeIdade == 0)
            {
                Console.WriteLine("Compra não permitida: menores desacompanhados em pacote família.");
                Console.WriteLine("Deve haver pelo menos um maior de idade no grupo.");
                Console.WriteLine("Pressione ENTER para sair.");
                Console.ReadLine();
                return;
            }

            // Para pacotes Individual e Casal: validar emancipação para menores
            if (pacote != 1)
            {
                for (int i = 0; i < quantidade; i++)
                {
                    if (idades[i] < 18)
                    {
                        Console.Write("É emancipado(a)? (s/n): ");
                        string resposta = LerRespostaSimNao();
                        if (resposta != "s")
                        {
                            Console.WriteLine("Passageiro menor de idade não emancipado. Compra não permitida.");
                            Console.WriteLine("Pressione ENTER para sair.");
                            Console.ReadLine();
                            return;
                        }
                    }
                }
            }

            // Destinos e preços base
            string[] destinos = { "Rio de Janeiro", "São Paulo", "Salvador" };
            decimal[] precosBase = { 150m, 120m, 180m };

            int destino = ObterOpcaoComPreco("Escolha seu destino:", destinos, precosBase);

            // Classes e acréscimos
            string[] classes = { "Convencional", "Executiva", "Leito" };
            decimal[] acrescimos = { 0m, 30m, 50m };

            int classe = ObterOpcaoComPreco("Escolha a classe:", classes, acrescimos);

            // Pergunta sobre PCD ou idosos
            Console.Write("Há pessoas no grupo que são PCDs ou têm 60 anos ou mais? (s/n): ");
            string temBeneficiados = LerRespostaSimNao();

            int qtdBeneficiados = 0;
            if (temBeneficiados == "s")
            {
                int maxBeneficiados = quantidade;
                do
                {
                    Console.Write($"Digite o número de pessoas com direito a desconto (máximo {maxBeneficiados}): ");
                    int.TryParse(Console.ReadLine(), out qtdBeneficiados);
                } while (qtdBeneficiados < 1 || qtdBeneficiados > maxBeneficiados);
            }

            // Calcular valores
            decimal valorUnitario = precosBase[destino] + acrescimos[classe];
            decimal valorSemDesconto = valorUnitario * quantidade;

            // Calcular desconto conforme regra
            decimal desconto = 0m;
            if (qtdBeneficiados == 1)
                desconto = 20m;
            else if (qtdBeneficiados > 1)
                desconto = 30m;

            decimal valorComDesconto = valorSemDesconto - desconto;

            // Escolher forma de pagamento
            string[] formasPagamento = { "PIX", "Boleto", "Cartão de Crédito" };
            int formaPagamento = ObterOpcao("Escolha a forma de pagamento:\n1 - PIX (10% de desconto)\n2 - Boleto (5% de desconto)\n3 - Cartão de Crédito (10% de juros)", 1, 3);

            int parcelas = 1;

            // Aplicar desconto/juros e perguntar parcelas se cartão crédito
            switch (formaPagamento)
            {
                case 1:
                    valorComDesconto *= 0.90m; // 10% de desconto PIX
                    break;
                case 2:
                    valorComDesconto *= 0.95m; // 5% de desconto boleto
                    break;
                case 3:
                    Console.Write("Deseja parcelar em quantas vezes (1 a 12)? ");
                    parcelas = ObterParcelas(12);
                    valorComDesconto *= 1.10m; // 10% de juros crédito
                    break;
            }

            // Resumo
            Console.WriteLine("\n--- RESUMO DA COMPRA ---");
            Console.WriteLine($"Nome: {nome}");
            Console.WriteLine($"Idade do comprador: {idades[0]}");
            Console.WriteLine($"Pacote Família: {(pacote == 1 ? "Sim" : "Não")}");
            Console.WriteLine($"Quantidade de passageiros: {quantidade}");
            Console.WriteLine($"Destino: {destinos[destino]}");
            Console.WriteLine($"Classe: {classes[classe]}");
            Console.WriteLine($"PCDs/Idosos no grupo: {qtdBeneficiados}");
            Console.WriteLine($"Valor sem desconto: R$ {valorSemDesconto:F2}");
            Console.WriteLine($"Desconto aplicado: R$ {desconto:F2}");
            Console.WriteLine($"Valor com desconto antes do pagamento: R$ {valorComDesconto / ((formaPagamento == 3) ? 1.10m : (formaPagamento == 1 ? 0.90m : 0.95m)):F2}");

            if (formaPagamento == 3)
            {
                Console.WriteLine($"Forma de pagamento: {formasPagamento[formaPagamento - 1]}");
                Console.WriteLine($"Valor final com juros: R$ {valorComDesconto:F2}");
                Console.WriteLine($"Parcelado em {parcelas}x de R$ {(valorComDesconto / parcelas):F2}");
            }
            else
            {
                Console.WriteLine($"Forma de pagamento: {formasPagamento[formaPagamento - 1]}");
                Console.WriteLine($"Valor final: R$ {valorComDesconto:F2}");
            }

            // Avaliação
            Console.Write("\nDeseja avaliar nosso serviço? (s/n): ");
            string avaliar = LerRespostaSimNao();

            if (avaliar == "s")
            {
                int nota;
                do
                {
                    Console.Write("De 1 a 5, qual sua nota? ");
                } while (!int.TryParse(Console.ReadLine(), out nota) || nota < 1 || nota > 5);

                Console.Write("Deseja deixar um comentário? (s/n): ");
                string comentar = LerRespostaSimNao();

                if (comentar == "s")
                {
                    string comentario;
                    do
                    {
                        Console.Write("Digite seu comentário (sem números ou símbolos): ");
                        comentario = Console.ReadLine();
                    } while (!ValidarComentario(comentario));
                    Console.WriteLine("Obrigado por sua avaliação e comentário!");
                }
                else
                {
                    Console.WriteLine("Obrigado por sua avaliação!");
                }
            }

            // Perguntar se quer nova compra
            Console.Write("\nDeseja realizar outra compra? (s/n): ");
            string novaCompra = LerRespostaSimNao();
            continuar = novaCompra == "s";

            if (!continuar)
            {
                Console.WriteLine("\nVocê saiu do sistema. Obrigado por usar o EasyPass!");
                Console.WriteLine("EasyPass - Sua jornada começa aqui!");
            }
        }
    }

    static bool ValidarNome(string nome)
    {
        // Permite somente letras e espaços, e pelo menos 2 palavras
        if (string.IsNullOrWhiteSpace(nome)) return false;

        var nomes = nome.Split(' ');
        if (nomes.Length < 2) return false;

        foreach (var parte in nomes)
        {
            if (!Regex.IsMatch(parte, @"^[A-Za-zÀ-ÖØ-öø-ÿ]+$"))
                return false;
        }
        return true;
    }

    static int ObterOpcao(string mensagem, int min, int max)
    {
        int opcao;
        do
        {
            Console.WriteLine(mensagem);
            string input = Console.ReadLine().Trim();
            if (!int.TryParse(input, out opcao) || opcao < min || opcao > max)
                Console.WriteLine($"Opção inválida. Digite um número entre {min} e {max}.");
            else
                break;
        } while (true);
        return opcao;
    }

    static int ObterOpcaoComPreco(string mensagem, string[] opcoes, decimal[] precos)
    {
        int opcao;
        do
        {
            Console.WriteLine(mensagem);
            for (int i = 0; i < opcoes.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {opcoes[i]} (R$ {precos[i]:F2})");
            }
            string input = Console.ReadLine().Trim();
            if (!int.TryParse(input, out opcao) || opcao < 1 || opcao > opcoes.Length)
                Console.WriteLine("Opção inválida. Escolha um número listado.");
            else
                break;
        } while (true);
        return opcao - 1;
    }

    static int ObterIdade()
    {
        int idade;
        do
        {
            Console.Write("Digite a idade: ");
            string input = Console.ReadLine().Trim();
            if (!int.TryParse(input, out idade) || idade <= 0)
                Console.WriteLine("Idade inválida. Digite um número inteiro positivo.");
            else
                break;
        } while (true);
        return idade;
    }

    static string LerRespostaSimNao()
    {
        while (true)
        {
            string resposta = Console.ReadLine().Trim().ToLower();
            if (resposta == "s" || resposta == "sim")
                return "s";
            else if (resposta == "n" || resposta == "não" || resposta == "nao")
                return "n";
            else
                Console.Write("Resposta inválida. Digite 's' para sim ou 'n' para não: ");
        }
    }

    static int ObterParcelas(int maxParcelas)
    {
        int parcelas;
        do
        {
            string input = Console.ReadLine().Trim();
            if (!int.TryParse(input, out parcelas) || parcelas < 1 || parcelas > maxParcelas)
                Console.Write($"Número de parcelas inválido. Digite entre 1 e {maxParcelas}: ");
            else
                break;
        } while (true);
        return parcelas;
    }

    static bool ValidarComentario(string comentario)
    {
        if (string.IsNullOrWhiteSpace(comentario)) return false;
        // Apenas letras, espaços e sinais básicos de pontuação simples
        return Regex.IsMatch(comentario, @"^[A-Za-zÀ-ÖØ-öø-ÿ\s,.!?]+$");
    }
}
