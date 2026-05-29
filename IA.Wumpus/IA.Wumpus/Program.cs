// See https://aka.ms/new-console-template for more information
using System.Text;
using IA.Wumpus.Conocimineto;
using IA.Wumpus.Modelos;
using IA.Wumpus.Mundo;
using IA.Wumpus.UI;
using IA.Wumpus.Busqueda;
using IA.Wumpus.Agentes;

Console.OutputEncoding = Encoding.UTF8;
Console.CursorVisible = false;

var mundo = CrearMundo.CrearMundoClasico();
var baseConocimiento = new BaseConocimiento(mundo.Ancho, mundo.Alto, mundo.PosicionInicial);
var agenteInteligente = new AgenteInteligente();

Percepcion percepcionActual = mundo.ObtenerPercepcionActual();
baseConocimiento.RegistrarPercepcion(mundo.EstadoAgente.Posicion, percepcionActual);

string mensajeActual = "El agente inicia en la casilla [1,1].";

bool terminarPrueba = false;

try
{
    while (!terminarPrueba && mundo.EstadoJuego == EstadoJuego.EnProgreso)
    {
        DibujarPantalla(mundo, baseConocimiento, percepcionActual, mensajeActual, juegoFinalizado: false);

        TipoAccion? accion = LeerAccionDesdeTeclado(
    agenteInteligente,
    mundo,
    baseConocimiento,
    percepcionActual,
    out string? mensajeDecisionAgente
);

        if (accion is null)
        {
            terminarPrueba = true;
            mensajeActual = "Prueba terminada por el usuario.";
            continue;
        }

        if (accion == TipoAccion.Ninguno && !string.IsNullOrWhiteSpace(mensajeDecisionAgente))
        {
            mensajeActual = mensajeDecisionAgente;
            continue;
        }

        var resultado = mundo.EjecutarAccion(accion.Value);

        percepcionActual = resultado.Percepcion;

        mensajeActual = string.IsNullOrWhiteSpace(mensajeDecisionAgente)
    ? resultado.Mensaje
    : $"{mensajeDecisionAgente} | {resultado.Mensaje}";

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
        cantidad: juegoFinalizado ? 8 : 3
    );

    RenderizadorConsola.MostrarRazonamientoAgente(
        mundo,
        baseConocimiento
    );

    if (!juegoFinalizado)
    {
        RenderizadorConsola.MostrarMenuAcciones();
    }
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

static TipoAccion? LeerAccionDesdeTeclado(
    AgenteInteligente agenteInteligente,
    EntornoWumpus mundo,
    BaseConocimiento baseConocimiento,
    Percepcion percepcionActual,
    out string? mensajeDecisionAgente)
{
    mensajeDecisionAgente = null;

    var tecla = Console.ReadKey(intercept: true).Key;

    if (tecla == ConsoleKey.E)
    {
        var accionAgente = agenteInteligente.DecidirSiguienteAccion(
            mundo,
            baseConocimiento,
            percepcionActual
        );

        mensajeDecisionAgente = agenteInteligente.DecisionActual;
        return accionAgente;
    }

    agenteInteligente.LimpiarPlan();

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