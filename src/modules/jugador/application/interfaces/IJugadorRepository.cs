using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using soccer_cs.src.modules.jugador.domain.models;

namespace soccer_cs.src.modules.jugador.application.interfaces;
public interface IJugadorRepository
{
  Task<Jugador> AddAsync(Jugador jugador);
  void Update(Jugador jugador);
  void Remove(Jugador jugador);
  Task<List<Jugador?>> GetAllAsync();
  Task<Jugador?> GetByIdAsync(int id);
  Task<Jugador?> GetByNameAsync(string nombre);
  Task SaveAsync();
}
