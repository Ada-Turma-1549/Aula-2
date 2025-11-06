
Console.WriteLine("Digite o nome do Aluno:");
var nome = Console.ReadLine();

Console.Write("Olá ");
Console.WriteLine(nome);

Console.WriteLine("Digite a primeira nota:");
var nota1 = Console.ReadLine();

Console.WriteLine("Digite a segunda nota:");
var nota2 = Console.ReadLine(); // ReadLine() -> texto

// converter texto para números
var nota1Numero = Convert.ToInt32(nota1);
var nota2Numero = Convert.ToInt32(nota2);

var soma = nota1Numero + nota2Numero; // preciso de números
var media = soma / 2;

Console.Write("A sua média foi: ");
Console.WriteLine(media);