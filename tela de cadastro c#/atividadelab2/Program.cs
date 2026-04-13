string nome, s;
int idade;
double altura;

Console.WriteLine("Sistema de cadastro");

Console.Write("Qual o seu nome: ");
nome = Console.ReadLine();

Console.WriteLine("Seu nome é: " + nome);


Console.Write("Qual sua idade: ");
s = Console.ReadLine();
idade = int.Parse(s);

Console.WriteLine("Sua idade é: " + idade);


Console.Write("Qual sua altura: ");
s = Console.ReadLine();
altura = double.Parse(s);

Console.WriteLine("Sua altura é: " + altura);


Console.WriteLine("Seus dados são:");
Console.WriteLine("Nome: " + nome);
Console.WriteLine("Idade: " + idade);
Console.WriteLine("Altura: " + altura);