internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        Console.WriteLine("***** Atividade 01 ******");

        // Criando uma lista de strings
        List<string> tarefas = new List<string>();
        tarefas.Add("Lavar a louça");
        tarefas.Add("Lavar o banheiro");
        tarefas.Add("Tirar o lixo");
        tarefas.Add("Estudar");
        tarefas.Add("Dormir");

        tarefas.Insert(2, "Lavar o banheiro");
        tarefas[4] = "Estudar";

        bool achou = tarefas.Contains("Estudar");
        if (achou)

            Console.WriteLine("\nA tarefa existe");
        else

            Console.WriteLine("\nA tarefa não existe");

        tarefas.Remove("Dormir");
        foreach (string item in tarefas)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("***** Atividade 02 ******");
        Dictionary<string, string> agenda = new Dictionary<string, string>();

        // Inserir pelo menos 5 contatos
        agenda.Add("Maria", "99999-0001");
        agenda.Add("João", "99999-0002");
        agenda.Add("Ana", "99999-0003");
        agenda.Add("Carlos", "99999-0004");
        agenda.Add("Beatriz", "99999-0005");

        // Alterar o telefone de um contato específico
        agenda["Carlos"] = "88888-1234";

        // Pesquisar se um nome existe na agenda
        string nomeParaPesquisar = "Maria";
        if (agenda.ContainsKey(nomeParaPesquisar))
        {
            Console.WriteLine($"Telefone de {nomeParaPesquisar}: {agenda[nomeParaPesquisar]}");
        }
        else
        {
            Console.WriteLine($"{nomeParaPesquisar} não encontrado na agenda.");
        }

        // Remover um contato pelo nome
        agenda.Remove("Ana");

        // Exibir todos os contatos restantes
        Console.WriteLine("\nContatos restantes na agenda:");
        foreach (var contato in agenda)
        {
            Console.WriteLine($"Nome: {contato.Key}, Telefone: {contato.Value}");





            Console.WriteLine("***** Atividade 03 ******");

            // Criar a fila de atendimento
            Queue<string> fila = new Queue<string>();

            // Inserir pelo menos 5 nomes de clientes
            fila.Enqueue("João");
            fila.Enqueue("Maria");
            fila.Enqueue("Carlos");
            fila.Enqueue("Ana");
            fila.Enqueue("Pedro");

            Console.WriteLine("Fila inicial:");
            foreach (string cliente in fila)
            {
                Console.WriteLine(cliente);
            }

            // Atender (remover) o primeiro cliente e exibir o nome
            string primeiroAtendido = fila.Dequeue();
            Console.WriteLine($"\nAtendendo cliente: {primeiroAtendido}");

            // Pesquisar se um cliente específico está na fila e sua posição
            string clienteProcurado = "João";
            if (fila.Contains(clienteProcurado))
            {
                int posicao = 1;
                foreach (string cliente in fila)
                {
                    if (cliente == clienteProcurado)
                    {
                        Console.WriteLine($"\nO cliente {clienteProcurado} está na posição {posicao} da fila.");
                        break;
                    }
                    posicao++;
                }
            }
            else
            {
                Console.WriteLine($"\nO cliente {clienteProcurado} não está na fila.");
            }

            // Remover outro cliente da fila
            string segundoAtendido = fila.Dequeue();
            Console.WriteLine($"\nRemovendo cliente: {segundoAtendido}");

            // Exibir todos os clientes restantes
            Console.WriteLine("\nClientes restantes na fila:");
            foreach (string cliente in fila)
            {
                Console.WriteLine(cliente);
            }

            Console.WriteLine("\nFim do programa.");


            Console.WriteLine("***** Atividade 04 ******");

            // Criar a pilha de histórico
            Stack<string> historico = new Stack<string>();

            // Inserir pelo menos 5 URLs
            historico.Push("https://google.com");
            historico.Push("https://senai.br");
            historico.Push("https://microsoft.com");
            historico.Push("https://github.com");
            historico.Push("https://youtube.com");

            Console.WriteLine("Histórico inicial:");
            foreach (string url in historico)
            {
                Console.WriteLine(url);
            }

            // Remover (voltar) a última página visitada
            string ultimaPagina = historico.Pop();
            Console.WriteLine($"\nVoltando da página: {ultimaPagina}");

            // Pesquisar se uma URL específica está no histórico
            string urlProcurada = "https://senai.br";
            if (historico.Contains(urlProcurada))
            {
                Console.WriteLine($"\nA URL {urlProcurada} está no histórico.");
            }
            else
            {
                Console.WriteLine($"\nA URL {urlProcurada} não está no histórico.");
            }

            // Remover outra página do histórico
            string outraPaginaRemovida = historico.Pop();
            Console.WriteLine($"\nRemovendo página: {outraPaginaRemovida}");

            // Exibir todas as páginas restantes no histórico
            Console.WriteLine("\nPáginas restantes no histórico:");
            foreach (string url in historico)
            {
                Console.WriteLine(url);
            }

            Console.WriteLine("\nFim do programa.");



        }
    }

};