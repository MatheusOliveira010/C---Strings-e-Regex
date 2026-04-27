/*
// ENCONTRANDO PALAVRAS-CHAVE

string palavraChave = "C#";

Console.Write("Digite um texto: ");
string texto = Console.ReadLine();

if (texto.Contains(palavraChave))
{
    Console.WriteLine($"A palavra-chave: {palavraChave} foi encontrada na pesquisa.");
}
else
{
    Console.WriteLine($"A palavra-chave: {palavraChave} não foi encontrada na pesquisa.");
}

// CONTANDO CARACTERES

Console.Write("Digite uma frase: ");
string frase = Console.ReadLine();

Console.WriteLine($"A frase que você digitou contém {frase.Length} caracteres!");

// SUBSTITUINDO PALAVRAS EM UMA FRASE

Console.Write("Digite uma frase: ");
string frase = Console.ReadLine();

Console.Write("Digite a palavra que deseja substituir: ");
string palavra = Console.ReadLine();

Console.Write($"Digite uma palavra para substituir {palavra}: ");
string novaPalavra = Console.ReadLine();

if (frase.Contains(palavra))
{
    string novaFrase = frase.Replace(palavra, novaPalavra);
    Console.WriteLine($"A nova frase é: {novaFrase}");
}
else
{
    Console.WriteLine($"A palavra: {palavra} não foi encontrada na frase.");
}

// DIVIDINDO UMA STRING

string log = "11-07-2002,Erro,Arquivo não encontrado";

Console.WriteLine($"Data: {log.Split(',')[0]}");
Console.WriteLine($"Tipo de erro: {log.Split(',')[1]}");
Console.WriteLine($"Mensagem: {log.Split(',')[2]}");

// PADRONIZANDO ALERTAS EM MAIÚSCULAS

Console.Write("Digite um alerta: ");
string alerta = Console.ReadLine();

Console.WriteLine($"Atenção: {alerta.ToUpper()}");

// FORMATANDO O RELATÓRIO

using static System.Runtime.InteropServices.JavaScript.JSType;

Console.Write("Digite o nome do cliente: ");
string nomeCliente = Console.ReadLine();

Console.Write("Digite o seu endereço: ");
string endereco = Console.ReadLine();

Console.Write("Digite o valor do frete: ");
double valorFrete = double.Parse(Console.ReadLine());

Console.Write("Digite a data de entrega: ");
string dataEntrega = Console.ReadLine();

Console.WriteLine("========== Relatório de entrega ==========");
Console.WriteLine($"Cliente:\t \"{nomeCliente}\"");
Console.WriteLine($"Endereço:\t \"{endereco}\"");
Console.WriteLine($"Valor do frete: R$ {valorFrete.ToString("0.00")}");
Console.WriteLine($"Data:\t\t {dataEntrega}\n");
Console.WriteLine("==========================================");
*/