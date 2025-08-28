using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace soccer_cs.src.shared.helpers;
public class EditHelper
{
  public string EditarCampoTexto(string etiqueta, string valorActual)
  {
    while (true)
    {
      Console.Write($"{etiqueta} (actual: {valorActual}), presiona Enter para mantener: ");
      var entrada = Console.ReadLine();

      if (string.IsNullOrWhiteSpace(entrada))
      {
        return valorActual; // conservar actual
      }
      return entrada; // nuevo valor
    }
  }

  public int EditarCampoEntero(string etiqueta, int valorActual)
  {
    while (true)
    {
      Console.Write($"{etiqueta} (actual: {valorActual}), presiona Enter para mantener: ");
      var entrada = Console.ReadLine();

      if (string.IsNullOrWhiteSpace(entrada))
        return valorActual;

      if (int.TryParse(entrada, out int nuevoValor))
        return nuevoValor;

      Console.WriteLine("⚠️ Valor inválido. Intenta de nuevo.");
    }
  }

  public decimal EditarCampoDecimal(string etiqueta, decimal valorActual)
  {
    while (true)
    {
      Console.Write($"{etiqueta} (actual: {valorActual}), presiona Enter para mantener: ");
      var entrada = Console.ReadLine();

      if (string.IsNullOrWhiteSpace(entrada))
        return valorActual;

      if (decimal.TryParse(entrada, out decimal nuevoValor))
        return nuevoValor;

      Console.WriteLine("⚠️ Valor inválido. Intenta de nuevo.");
    }
  }
}
