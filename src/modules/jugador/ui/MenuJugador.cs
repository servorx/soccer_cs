using Microsoft.EntityFrameworkCore;
using persona.src.persona.ui;
using soccer_cs.src.modules.jugador.application.interfaces;
using soccer_cs.src.modules.jugador.application.services;
using soccer_cs.src.modules.jugador.domain.models;
using soccer_cs.src.modules.jugador.infrastructure.repositories;
using soccer_cs.src.modules.persona.application.interfaces;
using soccer_cs.src.modules.persona.application.services;
using soccer_cs.src.modules.persona.domain.models;
using soccer_cs.src.modules.persona.infrastructure.repositories;
using soccer_cs.src.shared.context;
using soccer_cs.src.shared.helpers;
using soccer_cs.src.shared.utils;

namespace soccer_cs.src.modules.jugador.ui;
public class MenuJugador
{
  private readonly Validaciones validate_data = new Validaciones();
  private readonly JugadorService _jugadorService;
  private readonly PersonaService _personaService;
  private readonly MenuPersona _menuPersona;
  public readonly AppDbContext _context;
  public MenuJugador(AppDbContext context)
  {
    _context = context;

    var jugadorRepository = new JugadorRepository(context);
    _jugadorService = new JugadorService(jugadorRepository);

    var personaRepository = new PersonaRepository(context);
    _personaService = new PersonaService(personaRepository);

    _menuPersona = new MenuPersona(_personaService);
  } 
  private int opcionSeleccionada = 0;
  // se declara un arreglo de strings que contiene las opciones del menu principal
  private readonly string[] opcionesMenuJugador =
  {
    "[CRUD] Crear jugador",
    "[CRUD] Actualizar jugador",
    "[CRUD] Eliminar jugador",
    "[LISTAR] Mostrar todos los jugadores",
    "[BUSCAR] Buscar por ID",
    "[BUSCAR] Buscar por nombre",
    "[RELACIÓN] Asignar a equipo",
    "[RELACIÓN] Quitar de equipo",
    "↩ Volver al menú principal"
  };
  // este es el metodo del menu principal en la consola con las flechas de arriba y abajo
  private void DibujarMenu(string titulo, string[] opciones, int opcionSeleccionada)
  {
    Console.Clear();

    // ===== CABECERA =====
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("╔══════════════════════════════════════════╗");
    Console.WriteLine($"║   {titulo.ToUpper().PadLeft((40 + titulo.Length) / 2).PadRight(36)}   ║");
    Console.WriteLine("╚══════════════════════════════════════════╝");
    Console.ResetColor();
    Console.WriteLine();

    // ===== OPCIONES =====
    for (int i = 0; i < opciones.Length; i++)
    {
      string opcion = opciones[i];

      if (i == opcionSeleccionada)
      {
        Console.ForegroundColor = ConsoleColor.Black;
        Console.BackgroundColor = ConsoleColor.Yellow;
        Console.WriteLine($" ▶ {opcion} ");
        Console.ResetColor();
      }
      else
      {
        // Colores según categoría detectada en el prefijo
        if (opcion.StartsWith("[CRUD]"))
          Console.ForegroundColor = ConsoleColor.Green;
        else if (opcion.StartsWith("[BUSCAR]"))
          Console.ForegroundColor = ConsoleColor.Blue;
        else if (opcion.StartsWith("[LISTAR]"))
          Console.ForegroundColor = ConsoleColor.Magenta;
        else if (opcion.StartsWith("[RELACIÓN]"))
          Console.ForegroundColor = ConsoleColor.DarkCyan;
        else if (opcion.StartsWith("[TOP]"))
          Console.ForegroundColor = ConsoleColor.DarkYellow;
        else if (opcion.StartsWith("[TORNEO]"))
          Console.ForegroundColor = ConsoleColor.DarkGreen;
        else
          Console.ForegroundColor = ConsoleColor.Gray;

        Console.WriteLine($"   {opcion}");
        Console.ResetColor();
      }
    }

    // ===== PIE DE PÁGINA =====
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("Usa ↑ ↓ para moverte, Enter para seleccionar, Esc para salir.");
    Console.ResetColor();
  }
  public async Task EjecutarMenu()
  {
    bool validate_menu = true;
    do
    {
      DibujarMenu("MENÚ JUGADOR", opcionesMenuJugador, opcionSeleccionada);
      // lee la tecla presionada por el usuario
      var tecla_input = Console.ReadKey(true);

      switch (tecla_input.Key)
      {
        // si es la flecha hacia arriba se decrementa la opcion seleccionada
        case ConsoleKey.UpArrow:
          opcionSeleccionada--;
          // si la opcion seleccionada es menor a 0, se asigna el ultimo elemento del arreglo de opcionesMenu
          if (opcionSeleccionada < 0) opcionSeleccionada = opcionesMenuJugador.Length - 1;
          break;
        // si es la flecha hacia abajo se aumenta la opcion seleccionada en el arreglo de opcionesMenu
        case ConsoleKey.DownArrow:
          opcionSeleccionada++;
          // si la opcion seleccionada es mayor o igual al largo del arreglo de opcionesMenu, se asigna 0
          if (opcionSeleccionada >= opcionesMenuJugador.Length) opcionSeleccionada = 0;
          break;
        // si se preisona Enter se ejecuta el metodo de EjecutarOpcion con la opcion seleccionada
        case ConsoleKey.Enter:
          validate_menu = await EjecutarOpcion(opcionSeleccionada);
          break;
      }
    } while (validate_menu);
  }
  private async Task<bool> EjecutarOpcion(int opcion_seleccionada)
  {
    Console.Clear();
    switch (opcion_seleccionada)
    {
      case 0:
        Console.Clear();
        await CrearJugadorAsync();
        break;
      case 1:
        Console.Clear();
        await ActualizarJugadorAsync();
        break;
      case 2:
        Console.Clear();
        await EliminarJugadorAsync();
        break;
      case 3:
        Console.Clear();
        await MostrarTodosLosJugadoresAsync();
        break;
      case 4:
        Console.Clear();
        await BuscarJugadorPorIdAsync();
        break;
      case 5:
        Console.Clear();
        await BuscarJugadorPorNombreAsync();
        break;
      case 6:
        Console.Clear();
        await RegistrarJugadorAEquipoAsync();
        break;
      case 7:
        Console.Clear();
        await EliminarJugadorDeEquipoAsync();
        break;
      case 8:
        Console.WriteLine("Presionte cualquier tecla para regresar al menú...");
        return false;
      default:
        Console.Clear();
        Console.WriteLine("error al ingresar dato, intentelo de nuevo");
        Console.ReadLine();
        return false;
    }
    return true;
  }
  private async Task CrearJugadorAsync()
  {
    Console.Clear();
    Console.WriteLine("---- Registrar Persona ----");

    Console.Write("Nombre: ");
    string nombre = validate_data.ValidarTexto(Console.ReadLine());

    Console.Write("Apellido: ");
    string apellido = validate_data.ValidarTexto(Console.ReadLine());

    Console.Write("Edad: ");
    int edad = validate_data.ValidarEntero(Console.ReadLine());

    Console.Write("Nacionalidad: ");
    string nacionalidad = validate_data.ValidarTexto(Console.ReadLine());

    Console.Write("Documento: ");
    int documento_identidad = validate_data.ValidarEntero(Console.ReadLine());

    Console.Write("Género: ");
    var genero = Console.ReadLine();
    
    var persona = new Persona
    {
      Nombre = nombre,
      Apellido = apellido,
      Edad = edad,
      Nacionalidad = nacionalidad,
      Genero = genero
    };
    persona = await _personaService.CrearPersonaAsync(persona);
    Console.WriteLine("---- Registrar jugador ----");

    Console.Write("Posicion: ");
    var posicion = validate_data.ValidarTexto(Console.ReadLine());

    Console.Write("Numero de dorsal: ");
    var numero_dorsal = validate_data.ValidarEntero(Console.ReadLine());

    Console.Write("Pie habil (izquierdo/derecho): ");
    var pie_habil = validate_data.ValidarTexto(Console.ReadLine());

    Console.Write("Valor del jugador en el mercado: ");
    var valor_jugador = validate_data.ValidarEntero(Console.ReadLine());
    // hacer que el id persona sea el ultimo id creado en la base de datos ya que al crear el jugador se crea una persona primero

    // verifica si el usuario quiere confirmar los cambios
    Console.Clear();
    Console.WriteLine("Datos ingresados: \n");
    Console.WriteLine($"Nombre: {persona?.Nombre} | Apellido {persona?.Apellido} | Edad: {persona?.Edad} | Nacionalidad: {persona?.Nacionalidad} | Genero: {persona?.Genero} | Posicion: {posicion} | Numero de dorsal: {numero_dorsal} | Pie habil: {pie_habil} | Valor del jugador: {valor_jugador}");
    Console.WriteLine();
    Console.Write("¿Desea registrar el jugador con los datos introducidos? (S/N): ");
    var opcion = validate_data.ValidarBoleano(Console.ReadLine());
    if (opcion == false) return;
    // se crea el nuevo jugador
    var jugador = await _jugadorService.CrearJugadorAsync(persona, posicion, numero_dorsal, pie_habil, valor_jugador);
    Console.WriteLine($"✅ Jugador creado con Id {jugador.Id} vinculado a Persona {jugador.IdPersona}");
    if (jugador == null || jugador.Id == 0)
    {
      Console.WriteLine("❌ No se pudo crear la persona. Cancelando creación de jugador...");
      Console.ReadLine();
      return;
    }
    // aca no aparecen los mensajes si no que se cierra el programa
    Console.WriteLine("Jugador creado exitosamente.");
    Console.WriteLine("Presiona enter para continuar...");  
    Console.ReadLine();
  }
  private async Task ActualizarJugadorAsync()
  {
    // mostrar todos los jugadores disponibles
    await MostrarTodosLosJugadoresAsync();
    Console.Write("\n Ingrese el ID del jugador a actualizar: ");
    int id = validate_data.ValidarEntero(Console.ReadLine());

    var existente = await _jugadorService.ObtenerJugadorPorIdAsync(id);
    if (existente == null)
    {
      Console.WriteLine("Jugador no encontrado.");
      Console.ReadLine();
      return;
    }
    // // en este caso no voy a hacer validate data de modo que si el usuario quiere mantener un dato, le de enter y lo deje como es
    // var nuevaPersona = await _menuPersona.ActualizarPersonaAsync();
    // if (nuevaPersona == null)
    // {
    //   Console.WriteLine("Persona no encontrada.");
    //   Console.ReadLine();
    //   return;
    // }
    Console.Write($"Nuevo nombre (actual: {existente.Persona.Nombre}), presiona enter para mantener el mismo nombre: "); 
    var nuevoNombreStr = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(nuevoNombreStr))
      existente.Persona.Nombre = nuevoNombreStr;

    Console.Write($"Nuevo apellido (actual: {existente.Persona.Apellido}), presiona enter para mantener el mismo apellido: "); 
    var nuevoApellidoStr = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(nuevoApellidoStr))
      existente.Posicion = nuevoApellidoStr;

    Console.Write($"Nueva edad (actual: {existente.Persona.Apellido}), presiona enter para mantener la misma edad: ");  
    var nuevoEdadStr = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(nuevoEdadStr) && int.TryParse(nuevoEdadStr, out int nuevoEdad))
    {
      existente.Persona.Edad = nuevoEdad;
    }
    else if (!string.IsNullOrEmpty(nuevoEdadStr))
    {
      Console.WriteLine("⚠️ Error al ingresar el tipo de dato, se conserva el actual.");
      Console.WriteLine("Presiona una tecla para continuar...");
      Console.ReadLine();
    }

    Console.Write($"Nueva nacionalidad (actual: {existente.Persona.Nacionalidad}), presiona enter para mantener la misma nacionalidad: "); 
    var nuevoNacionalidadStr = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(nuevoNacionalidadStr))
      existente.Posicion = nuevoNacionalidadStr;

    Console.Write($"Nuevo genero (actual: {existente.Persona.Genero}), presiona enter para mantener el mismo genero: ");    
    var nuevoGeneroStr = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(nuevoGeneroStr))
      existente.Posicion = nuevoGeneroStr;

    Console.Write($"Nueva posicion (actual: {existente.Posicion}), presiona enter para mantener la misma posicion: ");
    var nuevoPosicionStr = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(nuevoPosicionStr))
      existente.Posicion = nuevoPosicionStr;

    Console.Write($"Nuevo numero de dorsal (actual: {existente.NumeroDorsal}), presiona enter para mantener el tipo de dorsal: "); 
    var nuevoNumeroDorsalStr = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(nuevoNumeroDorsalStr) && int.TryParse(nuevoNumeroDorsalStr, out int nuevoNumeroDorsal))
    {
      existente.NumeroDorsal = nuevoNumeroDorsal;
    }
    else if (!string.IsNullOrEmpty(nuevoNumeroDorsalStr))
    {
      Console.WriteLine("⚠️ Error al ingresar el tipo de dato, se conserva el actual.");
      Console.WriteLine("Presiona una tecla para continuar...");
      Console.ReadLine();
    }

    Console.Write($"Nueva pie habil (actual: {existente.PieHabil}), presiona enter para mantener el mismo pie habil: ");
    var nuevoPieHabilStr= Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(nuevoPieHabilStr))
      existente.PieHabil = nuevoPieHabilStr;

    Console.Write($"Nuevo valor del jugador (actual: {existente.ValorMercado}), presiona enter para mantener el mismo valor: ");
    var nuevoValorStr = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(nuevoValorStr) && decimal.TryParse(nuevoValorStr, out decimal nuevoValor))
      existente.ValorMercado = nuevoValor;

    // Mostrar resumen de los nuevos datos
    Console.WriteLine("\n--- Confirmar Actualización ---\n");
    Console.WriteLine($"Nombre: {existente.Persona.Nombre}");
    Console.WriteLine($"Apellido: {existente.Persona.Apellido}");
    Console.WriteLine($"Edad: {existente.Persona.Edad}");
    Console.WriteLine($"Nacionalidad: {existente.Persona.Nacionalidad}");
    Console.WriteLine($"Género: {existente.Persona.Genero}");
    Console.WriteLine($"Posicion: {existente.Posicion}");
    Console.WriteLine($"Numero de dorsal: {existente.NumeroDorsal}");
    Console.WriteLine($"Pie habil: {existente.PieHabil}");
    Console.WriteLine($"Valor del jugador: {existente.ValorMercado}");
    Console.Write("¿Confirmar actualización? (S/N): ");

    var confirmacion = validate_data.ValidarBoleano(Console.ReadLine());

    if (confirmacion)
    {
      await _jugadorService.ActualizarJugadorAsync(id, existente);
      Console.WriteLine("Jugador actualizado.");
      Console.ReadLine();
    }
    else
    {
      Console.WriteLine("Actualización cancelada.");
      Console.ReadLine();
    }
  }
  private async Task EliminarJugadorAsync()
  {
    Console.Clear();
    await MostrarTodosLosJugadoresAsync();
    Console.Write("ID del jugadora eliminar: ");
    int id = validate_data.ValidarEntero(Console.ReadLine());

    var existente = await _jugadorService.ObtenerJugadorPorIdAsync(id);
    if (existente == null)
    {
      Console.WriteLine("Jugador no encontrado.");
      Console.ReadLine();
      return;
    }

    await _jugadorService.EliminarJugadorAsync(id);
    Console.WriteLine("🗑️ Jugador eliminado.");
  }
  private async Task MostrarTodosLosJugadoresAsync()
  {
    var jugador = await _jugadorService.MostrarJugadorsAsync();
    if (jugador == null || !jugador.Any()) 
    {
      Console.WriteLine("No hay jugadores registrados.");
      return;
    }

    Console.WriteLine("Jugadores disponibles:");
    foreach (var j in jugador)
    {
      if (j is null) continue;
      Console.WriteLine($"ID: {j.Id} | Nombre: {j.Persona.Nombre} | Posicion: {j.Posicion} | Numero de dorsal: {j.NumeroDorsal} | Pie habil: {j.PieHabil} | Valor del jugador: {j.ValorMercado}");
    }
  }
  private async Task BuscarJugadorPorIdAsync()
  {
    // mostrar todos los jugadores disponibles
    await MostrarTodosLosJugadoresAsync();
    Console.Write("ID del jugador a obtener: ");
    int id = validate_data.ValidarEntero(Console.ReadLine());

    var j = await _jugadorService.ObtenerJugadorPorIdAsync(id);
    if (j is null)
    {
      Console.WriteLine("Jugador no encontrado.");
      return;
    }

    Console.WriteLine($"ID: {j.Id} | Nombre: {j.Persona.Nombre} | Posicion: {j.Posicion} | Numero de dorsal: {j.NumeroDorsal} | Pie habil: {j.PieHabil} | Valor del jugador: {j.ValorMercado}");
  }
  private async Task BuscarJugadorPorNombreAsync()
  {
    // mostrar todos los jugadores disponibles
    await MostrarTodosLosJugadoresAsync();
    Console.Write("Escriba el nombre del jugador (o parte del nombre): ");
    var nombre = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(nombre))
    {
      Console.WriteLine("Nombre inválido.");
      return;
    }
    var j = await _jugadorService.ObtenerJugadorPorNombreAsync(nombre);
    if (j is null)
    {
      Console.WriteLine("Cuerpo médico no encontrado.");
      return;
    }
    Console.WriteLine($"ID: {j.Id} | Nombre: {j.Persona.Nombre} | Posicion: {j.Posicion} | Numero de dorsal: {j.NumeroDorsal} | Pie habil: {j.PieHabil} | Valor del jugador: {j.ValorMercado}");
  }
  public async Task RegistrarJugadorAEquipoAsync()
  {
    Console.Write("ID jugador: ");
    int id_jugador = validate_data.ValidarEntero(Console.ReadLine());

    Console.Write("ID equipo: ");
    int id_equipo = validate_data.ValidarEntero(Console.ReadLine());

    await _jugadorService.RegistrarJugadorAEquipoAsync(id_jugador, id_equipo);
    Console.WriteLine("Cuerpo medico registrado.");
  }
  public async Task EliminarJugadorDeEquipoAsync()
  {
    Console.Write("ID jugador: ");
    int id_cuerpo_medico = validate_data.ValidarEntero(Console.ReadLine());

    Console.Write("ID equipo: ");
    int id_equipo = validate_data.ValidarEntero(Console.ReadLine());

    await _jugadorService.EliminarJugadorAEquipoAsync(id_cuerpo_medico, id_equipo);
    Console.WriteLine("Cuerpo medico eliminado.");
  }
}
