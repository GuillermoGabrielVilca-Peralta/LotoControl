Console.WriteLine("LotoControl v0.1 - sistema de gestión de bloqueos LOTO");
Console.WriteLine("Registro de equipo");

Console.Write("Código: ");
string codigo = Console.ReadLine() ?? "";

Console.Write("Nombre: ");
string nombre = Console.ReadLine() ?? "";   

Console.Write("Área: ");
string area = Console.ReadLine() ?? "";
// leer un numero sin caerse
Console.Write("Puntos de energía: ");
bool puntosValidos = int.TryParse(Console.ReadLine(), out int puntosEnergia);
//n bool a partir ded una respuesta
Console.Write("¿En servicio? (s/n): ");
bool enServicio = (Console.ReadLine() ?? "") == "s";

Console.WriteLine();
Console.WriteLine("Ficha del equipo");
Console.WriteLine($"Codigo:             {codigo}");
Console.WriteLine($"Nombre:             {nombre}");
Console.WriteLine($"Area:               {area}");
Console.WriteLine($"Puntos de energia:  {puntosEnergia} (dato válido: {puntosValidos})");
Console.WriteLine($"En servicio:        {enServicio}");