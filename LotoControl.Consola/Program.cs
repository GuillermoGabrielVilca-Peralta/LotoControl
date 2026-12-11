Console.WriteLine("LotoControl v0.1 - sistema de gestión de bloqueos LOTO");

//--------------------------------------------------------------------------------------------------------------------

//LOTO 005 REGISTRAR EQUIPO DESDE CONSOLA

Console.WriteLine("Registro de equipo");

Console.Write("Código: ");
string codigo = Console.ReadLine() ?? "";

Console.Write("Nombre: ");
string nombre = Console.ReadLine() ?? "";   

Console.Write("Área: ");
string area = Console.ReadLine() ?? "";

Console.Write("Puntos de energía: ");
bool puntosValidos = int.TryParse(Console.ReadLine(), out int puntosEnergia);

Console.Write("¿En servicio? (s/n): ");
bool enServicio = (Console.ReadLine() ?? "") == "s";

Console.WriteLine();
Console.WriteLine("Ficha del equipo");
Console.WriteLine($"Codigo:             {codigo}");
Console.WriteLine($"Nombre:             {nombre}");
Console.WriteLine($"Area:               {area}");
Console.WriteLine($"Puntos de energia:  {puntosEnergia} (dato válido: {puntosValidos})");
Console.WriteLine($"En servicio:        {enServicio}");

//--------------------------------------------------------------------------------------------------------------------

//LOTO 006 DURACION DE UN BLOQUEO

Console.WriteLine("ESCRIBE LA ENTRADA EN MINUTOS POR FAVOR");
Console.WriteLine();
Console.Write(" Cuantos minutos es la duración: ");
bool duracionhoras = int.TryParse(Console.ReadLine(), out int duracion);
var duracion2 = (double)duracion / 60;
var duracion3 = duracion % 60;

Console.WriteLine();
Console.WriteLine("Solucion");
Console.WriteLine($"Duracion en horas :  {duracion2:F2} (dato válido: {duracionhoras})");
Console.WriteLine($"Duracion:  {duracion2:F0} h {duracion3} min)");

//--------------------------------------------------------------------------------------------------------------------

//LOTO 007 POTENCIA EN HP

Console.WriteLine("ESCRIBE LA POTENCIA EN kW POR FAVOR");
Console.WriteLine();
Console.Write(" Cuantos kW quieres transformar a HP: ");
bool cambiohp = double.TryParse(Console.ReadLine(), out double kw);
const double KwAHp = 1.34102;
Console.WriteLine($"{kw} kW convertidos es =  {kw * KwAHp:F2} hp (dato válido: {cambiohp})");


//--------------------------------------------------------------------------------------------------------------------

//LOTO 008 COSTO DE LOS CANDADOS DE UNA CUADRILLA

Console.Write(" Cuántos trabajadores hay en la cuadrilla: ");
int.TryParse(Console.ReadLine(), out int trabajadores);

Console.Write(" Cuántos candados quieres por trabajdor: ");
int.TryParse(Console.ReadLine(), out int candados);

const decimal PrecioCandado = 85.50m;

Console.WriteLine($"Para {trabajadores} trabajadores, con  {candados} candados por cada trabajador, necesitas un total de S/ {(trabajadores * candados) * PrecioCandado:N2})");

//--------------------------------------------------------------------------------------------------------------------
//Para predecir
Console.WriteLine(7 / 2);
Console.WriteLine(7 / 2.0);
Console.WriteLine(7 % 3);
Console.WriteLine("5" + 3);
Console.WriteLine(5 + 3 + "5");
Console.WriteLine("5" + 3 + 5);
int x = 10;
x += 5;
x++;
Console.WriteLine(x);
double d = 10 / 4;
Console.WriteLine(d);
int puntos = int.MaxValue;
puntos++;
Console.WriteLine(puntos);


