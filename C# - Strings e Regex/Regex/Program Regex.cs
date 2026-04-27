/*
using System.Text.RegularExpressions;

Console.Write("Digite a chave PIX: ");
string chavePix = Console.ReadLine();

string padraoCPF = @"^\d{3}\.\d{3}\.\d{3}-\d{2}$";
string padraoCNPJ = @"^\d{2}\.\d{3}\.\d{3}/\d{4}-\d{2}$";
string padraoTelefone = @"^\(\d{2}\)\d{5}-\d{4}$";
string padraoEmail = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

string tipoChave;

if (Regex.IsMatch(chavePix, padraoCPF))
    tipoChave = "CPF";
else if (Regex.IsMatch(chavePix, padraoCNPJ))
    tipoChave = "CNPJ";
else if (Regex.IsMatch(chavePix, padraoTelefone))
    tipoChave = "Telefone";
else if (Regex.IsMatch(chavePix, padraoEmail))
    tipoChave = "E-mail";
else
    tipoChave = "Formato inválido";

Console.WriteLine($"Tipo da chave PIX: {tipoChave}");

string email = "matheusoliveira23@outlook.com";
string padraoEmailAgrupado = @"(^[a-zA-Z0-9._%+-]+)@([a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$)";

string dominio = Regex.Match(email, padraoEmailAgrupado).Groups[2].Value;
Console.WriteLine(dominio);

// VERIFICANDO STRINGS NUMÉRICAS

using System.Text.RegularExpressions;

Console.Write("Digite o código: ");
string codigo = Console.ReadLine();

string tipoCodigo = @"^\d+$";

bool eValido = Regex.IsMatch(codigo, tipoCodigo);

if (eValido)
{
    Console.WriteLine("O código é válido.");
}
else
{
    Console.WriteLine("O código não é válido.");
}

// EXTRAINDO O VALOR DE UMA MOEDA

using System.Text.RegularExpressions;

Console.Write("Digite o valor do recibo: ");
string texto = Console.ReadLine();

string padrao = @"R\$ \d+,\d{2}";

string valor = Regex.Match(texto, padrao).Value;

Console.WriteLine("Valor encontrado: " + valor);

// SUBSTITUINDO ESPAÇOS EM BRANCO

using System.Text.RegularExpressions;

string texto = @"\s+";

Console.Write("Digite sua frase: ");
string frase = Console.ReadLine();

string textocompleto = Regex.Replace(frase, texto, " ").Trim();

Console.WriteLine("Texto limpo: " + textocompleto + "");

// VALIDANDO DATAS

using System.Text.RegularExpressions;

Console.Write("Digite a data (dd/mm/aaaa): ");
string data = Console.ReadLine();

string padraoData = @"^\d{2}/\d{2}/\d{4}$";

bool valido = Regex.IsMatch(data, padraoData);

if (valido)
{
    Console.WriteLine("A data está no formato correto.");
}
else
{
    Console.WriteLine("Formato inválido! Use dd/mm/aaaa.");
}

// SUBSTITUINDO LINKS PARA FORMATO "[LINK]"

using System.Text.RegularExpressions;

Console.WriteLine("Digite o texto: ");
string texto = Console.ReadLine();

string padrao = @"https?://\S+";

string resultado = Regex.Replace(texto, padrao, "[LINK]");

Console.WriteLine(resultado);
*/