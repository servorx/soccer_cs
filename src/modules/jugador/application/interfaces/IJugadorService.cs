using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using soccer_cs.src.modules.jugador.domain.models;
using soccer_cs.src.modules.persona.domain.models;

namespace soccer_cs.src.modules.jugador.application.interfaces;

public interface IJugadorService
{
  Task<Jugador> CrearJugadorAsync(Persona persona, string posicion, int numeroDorsal, string pieHabil, decimal valorMercado);
  Task EliminarJugadorAsync(int id);
  Task<IEnumerable<Jugador?>> MostrarJugadorsAsync();
  Task<Jugador?> ObtenerJugadorPorIdAsync(int id);
  Task<Jugador?> ObtenerJugadorPorNombreAsync(string nombre);
  Task<Jugador?> RegistrarJugadorAEquipoAsync(int id_jugador, int id_equipo);
  Task<Jugador?> EliminarJugadorAEquipoAsync(int id_jugador, int id_equipo);
}