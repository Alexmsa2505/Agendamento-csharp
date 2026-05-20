using System.Text.Json; // Biblioteca para converter objetos C# em JSON
using System.Linq; // Necessário para usar Any() e FirstOrDefault()
using TesteNot; // Importa a classe Cliente

// Nome/caminho do arquivo JSON
string caminhoArquivo = "clientes.json";

// Lista principal que armazena os clientes
List<Cliente> clientes = new List<Cliente>();

// Verifica se o arquivo JSON já existe
if (File.Exists(caminhoArquivo))
{
    // Lê todo conteúdo do arquivo
    string jsonArquivo = File.ReadAllText(caminhoArquivo);

    // Converte o JSON novamente para List<Cliente>
    clientes =
        JsonSerializer.Deserialize<List<Cliente>>(jsonArquivo);
}

// Variável que controla o loop principal do sistema
bool continuar = true;

// Menu principal do sistema
Console.WriteLine("1 = Lista de Clientes\n" +
    "2= Cadastrar cliente \n" +
    "3= Remover cliente \n" +
    "4= Atualizar horario \n" +
    "5= Limpar\n" +
    "6= Sair");

// Método responsável por salvar os clientes no JSON
void SalvarClientes()
{
    // Converte lista de clientes para JSON
    string json =
        JsonSerializer.Serialize(clientes);

    // Salva/atualiza o arquivo JSON
    File.WriteAllText(caminhoArquivo, json);
}

// Loop principal do programa
while (continuar)
{
    Console.WriteLine("Qual opção deseja?");

    // Tenta converter o valor digitado para número
    bool deuCerto = int.TryParse(Console.ReadLine(), out int opcao);

    // Verifica se a opção é inválida
    if (!deuCerto || opcao < 1 || opcao > 6)
    {
        Console.WriteLine("Digite uma opção válida de 1 a 6");

        continue; // Volta para o início do loop
    }

    // Estrutura principal do menu
    switch (opcao)
    {
        // LISTAR CLIENTES
        case 1:

            // Percorre toda lista de clientes
            foreach (Cliente c in clientes)
            {
                Console.WriteLine($"Id : {c.Id}\n" +
                    $"Nome: {c.Nome}\n" +
                    $"Telefone: {c.Telefone}\n" +
                    $"Horario: {c.Horario}\n" +
                    $"--------------------------------------------");
            }

            break;

        // CADASTRAR CLIENTE
        case 2:

            Console.WriteLine("Digite o nome:");

            string nome = Console.ReadLine();

            Console.WriteLine("Digite o telefone:");

            string telefone = Console.ReadLine();

            Console.WriteLine("Digite o horario (HH:mm):");

            string entradaHorario = Console.ReadLine();

            // Tenta converter o horário digitado
            bool horarioValido =
                TimeOnly.TryParse(entradaHorario, out TimeOnly horario);

            // Verifica se o horário é válido
            if (!horarioValido)
            {
                Console.WriteLine("Horario invalido");

                break;
            }

            // Verifica se já existe alguém nesse horário
            bool horarioexistente =
                clientes.Any(c => c.Horario == horario);

            // Impede cadastrar dois clientes no mesmo horário
            if (horarioexistente)
            {
                Console.WriteLine("Ja existe cliente nesse horario");

                break;
            }

            // Cria novo objeto Cliente
            Cliente cliente = new Cliente()
            {
                // Gera ID automático
                Id = clientes.Count + 1,

                Nome = nome,

                Telefone = telefone,

                Horario = horario
            };

            // Adiciona cliente na lista
            clientes.Add(cliente);

            // Salva alterações no JSON
            SalvarClientes();

            Console.WriteLine("Cliente cadastrado com sucesso!\n" +
                "--------------------------------------------");

            break;

        // REMOVER CLIENTE
        case 3:

            Console.WriteLine("Digite o nome do cliente");

            string nomeRemover = Console.ReadLine();

            // Procura cliente pelo nome
            Cliente clienteRemover =
                clientes.FirstOrDefault(c => c.Nome == nomeRemover);

            // Verifica se encontrou cliente
            if (clienteRemover != null)
            {
                // Remove cliente da lista
                clientes.Remove(clienteRemover);

                // Atualiza JSON
                SalvarClientes();

                Console.WriteLine("Cliente removido!\n" +
                    "--------------------------------------------");
            }
            else
            {
                Console.WriteLine("Cliente não encontrado\n" +
                    "--------------------------------------------");
            }

            break;

        // ATUALIZAR HORÁRIO
        case 4:

            Console.WriteLine("Digite o nome do cliente");

            string nomeAtualizar = Console.ReadLine();

            // Procura cliente pelo nome
            Cliente clienteAtualizar =
                clientes.FirstOrDefault(c => c.Nome == nomeAtualizar);

            // Verifica se cliente existe
            if (clienteAtualizar != null)
            {
                Console.WriteLine("Digite o novo horário (HH:mm):");

                string atualizarHorario = Console.ReadLine();

                // Valida novo horário
                bool atualizarValido =
                    TimeOnly.TryParse(atualizarHorario, out TimeOnly novoHorario);

                // Verifica se horário é válido
                if (atualizarValido)
                {
                    // Verifica se outro cliente já possui esse horário
                    bool horarioexistente2 =
                        clientes.Any(c =>
                            c.Horario == novoHorario &&
                            c.Id != clienteAtualizar.Id);

                    // Impede conflito de horários
                    if (horarioexistente2)
                    {
                        Console.WriteLine("Ja existe cliente nesse horario");

                        break;
                    }

                    // Atualiza horário do cliente
                    clienteAtualizar.Horario = novoHorario;

                    // Salva alterações no JSON
                    SalvarClientes();

                    Console.WriteLine("Horario atualizado!\n" +
                        "--------------------------------------------");
                }
                else
                {
                    Console.WriteLine("Horario inválido\n" +
                        "--------------------------------------------");
                }
            }
            else
            {
                Console.WriteLine("Cliente não encontrado\n" +
                    "--------------------------------------------");
            }

            break;

        // LIMPA O CONSOLE
        case 5:

            Console.Clear();

            break;

        // ENCERRA O SISTEMA
        case 6:

            continuar = false;

            break;
    }
}