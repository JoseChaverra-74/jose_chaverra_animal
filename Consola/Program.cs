// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

public class Animales
{
    public int id_animal = 0;
    public decimal altura = 0.0m;
    public int edad = 0;
    public string? color = "";
    public string? nombre = "";

}

public class Alimentos
{
    public int id_alimento = 0;
    public string? nombre = "";
    public int calorias = 0;
}

public class Perros : Animales
{
    public string? raza = "";
    public List<Alimentos> Alimentos = new List<Alimentos>();
}

public class Habitats
{
    public int id_habitat = 0;
    public string? clima = "";
    public string? nombre = "";
    public decimal terreno = 0.0m;
    public Animales Animal = new Animales();

}
