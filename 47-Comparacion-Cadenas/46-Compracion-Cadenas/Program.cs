// 1 - Comparacion basica
string a = "Hola";
string b = "Hola";
Console.WriteLine(a == b);

// 2- Comparacion explicita "Equals()"
string t1 = "Render2Web";
string t2 = "render2web";
Console.WriteLine(t1.Equals(t2)); // Es sensible a mayusculas

// 3 - Comparacion insensible a mayusculas
string t3 = "Hola";
string t4 = "holA";

// Recomendado para validar: usuarios, correos, informacion de formularios.
bool iguales = t3.Equals(t4, StringComparison.OrdinalIgnoreCase);
Console.WriteLine(iguales);

// 4 - Comparacion con acentos y culturas 
// Ejemplo "café" es igual a "CAFE"
string t5 = "café";
string t6 = "CAFE";
bool iguales2 = t5.Equals(t6, StringComparison.CurrentCultureIgnoreCase);
Console.WriteLine(iguales2);

// 5 -  Normalizar antes de comparar (ToUpper/ToLower)
string email1 = "Usuario@Correo.com";
string email2 = "usuario@correo.com";
bool iguales3 = email1.ToLower() == email2.ToLower();
Console.WriteLine(iguales3);





