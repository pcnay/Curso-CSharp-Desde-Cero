// 1 Propiedades Length
string texto = "Programacion";
Console.WriteLine(texto.Length);

// 2 - Substring(): Extraer parte de un texto
string palabra = "Visual Studio";
string parte = palabra.Substring(0,6);
Console.WriteLine("parte");

// 3 - IndexOf() : Buscar dentro de un texto
string frase = "Aprender C# es divertido";
int posicion = frase.IndexOf("C#");
Console.WriteLine(posicion);

// 4 - Replace(): Reemplazar parte de un texto
string saludo = "Hola Mundo";
string nuevo = saludo.Replace("Mundo","C#");
Console.WriteLine(nuevo);

//5 - Trim(), TrimStart() y TrimEnd(): Quitar espacios
// Permite evitar errores de comparacion debido a los espacios
// 
string nombre = "                     Carlos                        ";
Console.WriteLine(nombre.Trim());

// 5 - Normalizar texto con ToUpper() y ToLower()
string correo = "CorreoMio@Gmail.COM";
Console.WriteLine("Minusculas "+correo.ToLower());
Console.WriteLine("Mayusculas "+correo.ToUpper());

// Comprobar extensiones de archivos : StartsWith(), EndsWith()
string archivo = "documento.pdf";
Console.WriteLine(archivo.EndsWith(".pdf"));

Console.WriteLine("Ingrese un texto");
string entrada = Console.ReadLine();

Console.WriteLine($"Longuitud : {entrada.Length}");
Console.WriteLine($"Mayusculas : {entrada.ToUpper()}");
Console.WriteLine($"Sin espacios : {entrada.Trim()}");

int pos = entrada.IndexOf("C#");
if (pos != -1)
{
  Console.WriteLine($"Contiene C# en la posicion {pos}");

}
else
{
  Console.WriteLine("No contiene el texto");  
}


