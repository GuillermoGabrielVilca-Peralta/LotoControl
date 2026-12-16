using System.Diagnostics;

Console.WriteLine("LotoControl v0.1 - sistema de gestión de bloqueos LOTO");

//--------------------------------------------------------------------------------------------------------------------

bool salir = false;
while (!salir)
{
    Console.WriteLine("");
    Console.WriteLine("Menú LotoControl");
    Console.WriteLine("1) Registrar equipo");
    Console.WriteLine("2) Duración de un bloqueo");
    Console.WriteLine("3) Potencia en HP");
    Console.WriteLine("4) Costo de candados de una cuadrilla");
    Console.WriteLine("5) ¿Puede colocar su candado?");
    Console.WriteLine("6) Verificar energía cero");
    Console.WriteLine("7) Puntos de aislamiento");
    Console.WriteLine("0) Salir");
    Console.Write("Elige una opción: ");
    string opcionMenu = (Console.ReadLine() ?? "").Trim();

    switch (opcionMenu)
    {
        case "1":
            {
                // LOTO 005 / LOTO 0-10 Registrar y validar un equipo

                Console.WriteLine("Registro de equipo");
                bool fichaValida = true;

                string codigo;
                string area;
                
                do
                {
                    Console.Write("Codigo: ");
                    codigo = (Console.ReadLine() ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(codigo))
                    {
                        Console.WriteLine("[ERROR] El código es obligatorio (V1).");
                        fichaValida = false;
                    }

                } while (string.IsNullOrWhiteSpace(codigo));

                string nombre;
                
                Console.Write("Nombre: ");
                nombre = (Console.ReadLine() ?? "").Trim();
                do
                {
                    Console.WriteLine("Área: 1) Chancado  2) Molienda  3) Flotación  4) Transporte de Mineral");
                    Console.Write("Elige (1-4): ");
                    int.TryParse(Console.ReadLine(), out int opcionArea);
                    switch (opcionArea)
                    {
                        case 1:
                            area = "Chancado";
                            break;
                        case 2:
                            area = "Molienda";
                            break;
                        case 3:
                            area = "Flotación";
                            break;
                        case 4:
                            area = "Transporte de Mineral";
                            break;
                        default:
                            area = "";
                            Console.WriteLine("[ERROR] Elige un área del 1 al 4 (V3).");
                            fichaValida = false;
                            break;
                    }
                } while (string.IsNullOrWhiteSpace(area));

                int puntosEnergia;
                bool puntosValidos;
                do
                {
                    Console.Write("Puntos de energia (1-10): ");
                    
                    puntosValidos = int.TryParse(Console.ReadLine(), out puntosEnergia);
                    if (!puntosValidos)
                    {
                        Console.WriteLine("[ERROR] Los puntos de energía deben ser un número entero.");
                        fichaValida = false;
                    }
                    else if (puntosEnergia < 1 || puntosEnergia > 10)
                    {
                        Console.WriteLine("[ERROR] Los puntos de energía deben estar entre 1 y 10 (V2).");
                        fichaValida = false;
                    }
                } while (!puntosValidos || puntosEnergia < 1 || puntosEnergia > 10 );

                string respuesta;
                bool enServicio;
                do
                {
                    Console.Write("¿En servicio? (s/n): ");
                    respuesta = (Console.ReadLine() ?? "").Trim().ToLower();
                    enServicio = respuesta == "s";
                    if (respuesta != "s" && respuesta != "n")
                    {
                        Console.WriteLine("[ERROR] Responde s o n (V4).");
                        fichaValida = false;
                    }
                } while (!enServicio);
                Console.WriteLine();

                Console.WriteLine("Ficha del equipo");
                Console.WriteLine($"Codigo:               {codigo}");
                Console.WriteLine($"Nombre:               {nombre}");
                Console.WriteLine($"Area:                 {area}");
                Console.WriteLine($"Puntos:               {puntosEnergia}"); 
                Console.WriteLine($"En servicio:          {(enServicio ? "Sí" : "No")}");
                
                break;
            }
        case "2":
            {
                // LOTO 006 / LOTO 013 Alerta por la duración del bloqueo

                Console.WriteLine("ESCRIBE LA ENTRADA EN MINUTOS POR FAVOR");
                Console.WriteLine();
                Console.Write(" Cuantos minutos es la duración: ");
                bool duracionValida = int.TryParse(Console.ReadLine(), out int duracion);
                if (!duracionValida || duracion <= 0)
                {
                    Console.WriteLine("[ERROR] La duración debe ser un número mayor que 0");
                }
                else
                {
                    double horasDecimales = duracion / 60.0;
                    int horasEnteras = duracion / 60;
                    int minutosRestantes = duracion % 60;

                    string aviso;
                    if (duracion > 720)
                    {
                        aviso = "Excede el turno: renovar el bloqueo";
                    }
                    else if (duracion >= 480)
                    {
                        aviso = "Revisión del supervisor";
                    }
                    else
                    {
                        aviso = "Normal";
                    }

                    Console.WriteLine();
                    Console.WriteLine("Solucion");
                    Console.WriteLine($"Duracion en horas :  {horasDecimales:F2}");
                    Console.WriteLine($"Duracion:            {horasEnteras} h {minutosRestantes} min");
                    Console.WriteLine($"Aviso:               {aviso}");
                }

                break;
            }
        case "3":
            {
                //LOTO 007 POTENCIA EN HP

                Console.WriteLine("ESCRIBE LA POTENCIA EN kW POR FAVOR");
                Console.WriteLine();
                Console.Write(" Cuantos kW quieres transformar a HP: ");
                bool cambiohp = double.TryParse(Console.ReadLine(), out double kw);
                const double KwAHp = 1.34102;
                Console.WriteLine($"{kw} kW convertidos es =  {kw * KwAHp:F2} hp (dato válido: {cambiohp})");
                break;
            }
        case "4":
            {
                //LOTO 008 COSTO DE LOS CANDADOS DE UNA CUADRILLA

                bool datosvalidos = true;
                Console.Write(" Cuántos trabajadores hay en la cuadrilla: ");
                bool nrotrabajadores = int.TryParse(Console.ReadLine(), out int trabajadores);
                Console.Write(" Cuántos candados quieres por trabajdor: ");
                bool nrocandados = int.TryParse(Console.ReadLine(), out int candados);

                if (!nrotrabajadores || trabajadores <= 0)
                {
                    Console.WriteLine("[ERROR] Debe ingresar un numero de trabajadores mayor a 0");
                    datosvalidos = false;
                }

                if (!nrocandados || candados <= 0)
                {
                    Console.WriteLine("[ERROR] Debe ingresar un numero de candados mayor a 0");
                    datosvalidos = false;
                }

                if (datosvalidos)
                {
                    const decimal PrecioCandado = 85.50m;

                    Console.WriteLine(
                        $"Para {trabajadores} trabajadores, con  {candados} candados por cada trabajador, necesitas un total de S/ {(trabajadores * candados) * PrecioCandado:N2}");
                }

                break;
            }
        case "5":
            {
                // LOTO 011 - PUEDE ESTE TRABAJADOR COLOCAR SU CANDADO?

                Console.WriteLine("Escribe la letra del rol que tengas:  a) Autorizado  s) Supervisor  f) Afectado): ");
                Console.Write("Elige (a/s/f): ");
                string rol = (Console.ReadLine() ?? "").Trim().ToLower();
                if (rol != "a" && rol != "s" && rol != "f")
                {
                    Console.WriteLine("[ERROR] Rol no válido, debe ser una de las letras: a | s | f ");
                }
                else
                {
                    Console.WriteLine("tiene capacitación vigente? (s/n):");
                    string capacitacion = (Console.ReadLine() ?? "").Trim().ToLower();
                    if (capacitacion != "s" && capacitacion != "n")
                    {
                        Console.WriteLine("[ERROR] Responde s o n.");
                    }
                    else
                    {
                        bool esAutorizado = rol == "a";
                        bool capacitado = capacitacion == "s";
                        bool puedeBloquear = esAutorizado && capacitado;

                        Console.WriteLine();
                        if (puedeBloquear)
                        {
                            Console.WriteLine("Puede colocar su candado");
                        }
                        else
                        {
                            Console.WriteLine("No Puede colocar su candado");
                            if (!esAutorizado)
                            {
                                Console.WriteLine("Razón: Solo un trabajdor Autorizado puede bloquear.");
                            }

                            if (!capacitado)
                            {
                                Console.WriteLine("Razón: Capacitación de LOTO vencida.");
                            }
                        }
                    }
                }

                break;
            }
        case "6":
            {
                // LOTO 012 Como verificar energia cero segun la fuente

                Console.WriteLine(
                    "Que fuente de energía es: 1) Eléctrica  2) Mecánica  3) Hidráulica  4) Neumática  5) Química  6) Térmica  7) Gravitacional");
                Console.Write("Elige (1-7): ");
                int.TryParse(Console.ReadLine(), out int fuenteEnergia);
                string energia = fuenteEnergia switch
                {
                    1 => "Eléctrica: Medir ausencia de tensión con un detector o multímetro",
                    2 => "Mecánica: Intentar arrancar desde el control normal y confirmar que no se mueve",
                    3 => "Hidráulica: Manómetro en cero, con la presión residual liberada",
                    4 => "Neumática: Manómetro en cero, con la línea purgada",
                    5 => "Química: Líneas drenadas y válvulas cerradas; confirmar que no hay flujo",
                    6 => "Térmica: Medir la temperatura de la superficie y confirmar que es segura",
                    7 => "Gravitacional: Partes elevadas bajadas o calzadas mecánicamente",
                    _ => "Opción no válida"
                };
                Console.WriteLine(energia);
                break;
            }
        case "7":
            {
                int cantidadPuntos;
                bool aislamientoValido;
                
                do
                {
                    Console.Write("Cuántos puntos de aislamiento tiene el equipo? (entre 1 a 10): ");
                    
                    aislamientoValido = int.TryParse(Console.ReadLine(), out cantidadPuntos);
                    if (!aislamientoValido)
                    {
                        Console.WriteLine("[ERROR] Los puntos de aislamiento deben ser un número entero.");
                        aislamientoValido = false;
                    }
                    else if (cantidadPuntos < 1 || cantidadPuntos > 10)
                    {
                        Console.WriteLine("[ERROR] Los puntos de aislamiento deben estar entre 1 y 10.");
                        aislamientoValido = false;
                    }
                } while (!aislamientoValido || cantidadPuntos < 1 || cantidadPuntos > 10 );
                
                int ronda = 0;
                for (int i = 1; i <= cantidadPuntos; i++)
                {
                    int fuente;
                    bool fuenteValida;
                    do
                    {
                        Console.WriteLine("Que fuente de energía es el punto de aislamiento: 1) Eléctrica  2) Mecánica  3) Hidráulica  4) Neumática  5) Química  6) Térmica  7) Gravitacional");
                        Console.Write($"Elige el punto {i} - (1-7): ");
                        fuenteValida = int.TryParse(Console.ReadLine(), out fuente);
                        
                        if (!fuenteValida || fuente < 1 || fuente > 7)
                        {
                            Console.WriteLine("[ERROR] Debes poner un numero entero del 1 al 7.");
                        }
                    } while ( !fuenteValida || fuente < 1 || fuente > 7 );
                    
                    string fuenteEnergia = fuente switch
                    {
                        1 => "Eléctrica: Medir ausencia de tensión con un detector o multímetro",
                        2 => "Mecánica: Intentar arrancar desde el control normal y confirmar que no se mueve",
                        3 => "Hidráulica: Manómetro en cero, con la presión residual liberada",
                        4 => "Neumática: Manómetro en cero, con la línea purgada",
                        5 => "Química: Líneas drenadas y válvulas cerradas; confirmar que no hay flujo",
                        6 => "Térmica: Medir la temperatura de la superficie y confirmar que es segura",
                        7 => "Gravitacional: Partes elevadas bajadas o calzadas mecánicamente",
                        _ => "Opción no válida"
                    };
                    Console.WriteLine($"Punto {i}: {fuenteEnergia}");
                    if (fuente == 1)
                    {
                        ronda++;
                    }
                } 
                Console.WriteLine($"Resumen: {cantidadPuntos} puntos de aislamiento, {ronda} eléctricos.");
                break;
            }
        case "0":
            salir = true;
            break;
        default:
            Console.WriteLine("[ERROR] Opción no válida. Elige un número del 0 al 7.");
            break;
    }
}

Console.WriteLine("Hasta luego");