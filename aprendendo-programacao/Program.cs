string digiteNome = "Digite seu nome:";
Console.WriteLine(digiteNome);

string nome = Console.ReadLine();
string mensagemBemVindo = $"Olá, {nome}! Seja bem-vindo!";
Console.WriteLine(mensagemBemVindo);

string mensagemInformaIdade = $"{nome}, me informe sua idade por favor!";
Console.WriteLine(mensagemInformaIdade);

string idade = Console.ReadLine();

Console.WriteLine($"{nome}, você é estudante? Digite 'S' para sim e 'N' para não.");
string estudante = Console.ReadLine();
decimal valor = 30;

if (Convert.ToInt16(idade) <= 10)
    valor = 10;

if (Convert.ToInt16(idade) >= 65)
    valor = 15;
if (estudante == "S")
    valor = 15;

Console.WriteLine($"Olá, {nome}! O valor do seu ingresso é R${valor}. Bom filme!");