using soccer_cs.src.shared.helpers;
using soccer_cs.src.ui;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var context = DbContextFactory.Create();
        var menu = new MenuPrincipal();
        menu.MostrarBienvenida();
        await menu.EjecutarMenuMain();
    }
}