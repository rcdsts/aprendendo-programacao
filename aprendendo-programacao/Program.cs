Console.WriteLine("Digite seu nome:");
string nome = Console.ReadLine();

Console.WriteLine($"Olá {nome}, me informe sua Idade por favor!");
bool eInteiro = int.TryParse(Console.ReadLine(), out int idade);

Console.WriteLine("Você é um estudante? Digite 'S' para SIM e 'N' para NÃO");
string estudante = Console.ReadLine();


string erros = ValidaInformacoes(nome, eInteiro, estudante);
if (erros != string.Empty)
    Console.WriteLine($"Verificamos que ocorreu alguns erros durante o preenchimento de dados, confira-os e tente novamente: {erros}");
else
{
    decimal valor = 30;

    if (Convert.ToInt16(idade) <= 10)
        valor = 10;

    else if (Convert.ToInt16(idade) >= 65)
        valor = 15;

    else if (estudante == "S")
        valor = 15;

    Console.WriteLine($"Olá {nome}! O valor do seu ingresso é R$ {valor}. Bom filme!");
}
string ValidaInformacoes(string nome, bool eInteiro, string estudante)
{
    string erros = string.Empty;

    if (nome.Length < 3)
        erros = "Nome Inválido. ";

    if (!eInteiro)
        erros = erros + "Idade Inválida. ";


    if (!(estudante == "S" || estudante == "N"))
        erros = erros + " opção de estudante Inválida.";

    return erros;
}
