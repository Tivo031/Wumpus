// See https://aka.ms/new-console-template for more information
using System.Text;
using IA.Wumpus.Conocimineto;
using IA.Wumpus.Modelos;
using IA.Wumpus.Mundo;
using IA.Wumpus.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.CursorVisible = false;

var mundo = CrearMundo.CrearMundoClasico();
var baseConocimiento = new BaseConocimiento(mundo.Ancho, mundo.Alto, mundo.PosicionInicial);

Percepcion percepcionActual = mundo.ObtenerPercepcionActual();
baseConocimiento.RegistrarPercepcion(mundo.EstadoAgente.Posicion, percepcionActual);

string mensajeActual = "El agente inicia en la casilla [1,1].";

bool terminarPrueba = false;

try {
    while (!terminarPrueba && mundo.EstadoJuego == EstadoJuego.EnProgreso)
    {
        DibujarPantalla(mundo, baseConocimiento, percepcionActual, mensajeActual, juegoFinalizado: false);

        TipoAccion? accion = LeerAccionDesdeTeclado();

        if (accion is null)
        {
            terminarPrueba = true;
            mensajeActual = "Prueba terminada por el usuario.";
            continue;
        }

        var resultado = mundo.EjecutarAccion(accion.Value);

        percepcionActual = resultado.Percepcion;
        mensajeActual = resultado.Mensaje;

        if (mundo.EstadoJuego == EstadoJuego.EnProgreso && mundo.EstadoAgente.WumpusVivo)
        {
            baseConocimiento.RegistrarPercepcion(mundo.EstadoAgente.Posicion, percepcionActual);
        }
    }

    DibujarPantalla(mundo, baseConocimiento, percepcionActual, mensajeActual, juegoFinalizado: true);

    Console.WriteLine("Prueba finalizada.");
    Console.WriteLine("Presiona cualquier tecla para cerrar.");
    Console.ReadKey(intercept: true);
}
finally
{
    Console.CursorVisible = true;
}

static void DibujarPantalla(
    EntornoWumpus mundo,
    BaseConocimiento baseConocimiento,
    Percepcion percepcionActual,
    string mensajeActual,
    bool juegoFinalizado)
{
    LimpiarPantalla();

    RenderizadorConsola.MostrarEstadoGeneral(
        mundo,
        percepcionActual,
        mensajeActual
    );

    RenderizadorConsola.MostrarTableroReal(mundo);

    RenderizadorConsola.MostrarHistorialAcciones(
        mundo,
        cantidad: juegoFinalizado ? 20 : 5
    );

    MostrarInferencias(baseConocimiento);

    if (!juegoFinalizado)
    {
        RenderizadorConsola.MostrarMenuAcciones();
    }
}

static void MostrarInferencias(BaseConocimiento baseConocimiento)
{
    Console.WriteLine("BASE DE CONOCIMIENTO");
    Console.WriteLine("--------------------");
    Console.WriteLine(baseConocimiento.ObtenerResumen());
    Console.WriteLine();

    Console.WriteLine("INFERENCIAS RECIENTES");
    Console.WriteLine("---------------------");

    if (baseConocimiento.InferenciasRecientes.Count == 0)
    {
        Console.WriteLine("No hay inferencias nuevas.");
        Console.WriteLine();
        return;
    }

    foreach (var inferencia in baseConocimiento.InferenciasRecientes.TakeLast(8))
    {
        Console.WriteLine("- " + inferencia);
    }

    Console.WriteLine();
}

static void LimpiarPantalla()
{
    try
    {
        Console.Write("\u001b[H");
        Console.Write("\u001b[2J");
        Console.Write("\u001b[3J");

        Console.SetCursorPosition(0, 0);
    }
    catch
    {
        Console.Clear();
    }
}

static TipoAccion? LeerAccionDesdeTeclado()
{
    var tecla = Console.ReadKey(intercept: true).Key;

    return tecla switch
    {
        ConsoleKey.W => TipoAccion.Avanzar,
        ConsoleKey.A => TipoAccion.GirarIzquierda,
        ConsoleKey.D => TipoAccion.GirarDerecha,
        ConsoleKey.G => TipoAccion.Agarrar,
        ConsoleKey.F => TipoAccion.Disparar,
        ConsoleKey.S => TipoAccion.Salir,
        ConsoleKey.Q => null,
        _ => TipoAccion.Ninguno
    };
}