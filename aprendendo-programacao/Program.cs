Console.WriteLine("Digite seu nome:");
string nome = Console.ReadLine();

Console.WriteLine($"Olá {nome}, me informe sua Idade por favor!");
bool eInteiro = int.TryParse(Console.ReadLine(), out int idade);

Console.WriteLine("Você é um estudante? Digite 'S' para SIM e 'N' para NÃO");
string estudante = Console.ReadLine();

ValidaInformacoes(nome, eInteiro, estudante);

decimal valor = 30;

if (Convert.ToInt16(idade) <= 10)
    valor = 10;

else if (Convert.ToInt16(idade) >= 65)
    valor = 15;

else if (estudante == "S")
    valor = 15;

Console.WriteLine($"Olá {nome}! O valor do seu ingresso é R$ {valor}. Bom filme!");


void ValidaInformacoes(string nome, bool eInteiro, string estudante)
{
    if (nome.Length < 3)
        Console.WriteLine("Nome inválido.");

    if (!eInteiro)
        Console.WriteLine("Idade Inválida.");

    if (!(estudante == "S" || estudante == "N"))
        Console.WriteLine("opção de estudante Inválida.");
}