// See https://aka.ms/new-console-template for more information
using System.Text;
using System.Threading;
using IA.Wumpus.Conocimineto;
using IA.Wumpus.Modelos;
using IA.Wumpus.Mundo;
using IA.Wumpus.UI;
using IA.Wumpus.Busqueda;
using IA.Wumpus.Agentes;

Console.OutputEncoding = Encoding.UTF8;
Console.CursorVisible = false;

try
{
    var mundo = CrearMundo.CrearMundoClasico();
    var baseConocimiento = new BaseConocimiento(mundo.Ancho, mundo.Alto, mundo.PosicionInicial);
    var agenteInteligente = new AgenteInteligente();

    Percepcion percepcionActual = mundo.ObtenerPercepcionActual();
    baseConocimiento.RegistrarPercepcion(mundo.EstadoAgente.Posicion, percepcionActual);

    string mensajeActual = "El agente inicia en la casilla [1,1].";

    bool terminarPrueba = false;
    bool modoAutomatico = false;

    const int retrasoAutomaticoMs = 700;
    const int maximoAccionesAutomaticas = 100;

    int accionesAutomaticas = 0;

    while (!terminarPrueba && mundo.EstadoJuego == EstadoJuego.EnProgreso)
    {
        DibujarPantalla(
            mundo,
            baseConocimiento,
            percepcionActual,
            mensajeActual,
            juegoFinalizado: false,
            modoAutomatico: modoAutomatico
        );

        TipoAccion? accion;
        string? mensajeDecisionAgente = null;

        if (modoAutomatico)
        {
            if (Console.KeyAvailable)
            {
                var tecla = Console.ReadKey(intercept: true).Key;

                if (tecla == ConsoleKey.P)
                {
                    modoAutomatico = false;
                    mensajeActual = "Modo automático pausado.";
                    continue;
                }

                if (tecla == ConsoleKey.Q)
                {
                    terminarPrueba = true;
                    mensajeActual = "Prueba terminada por el usuario.";
                    continue;
                }
            }

            Thread.Sleep(retrasoAutomaticoMs);

            accion = agenteInteligente.DecidirSiguienteAccion(
                mundo,
                baseConocimiento,
                percepcionActual
            );

            mensajeDecisionAgente = agenteInteligente.DecisionActual;
            accionesAutomaticas++;

            if (accionesAutomaticas >= maximoAccionesAutomaticas)
            {
                modoAutomatico = false;
                mensajeActual = "Modo automático detenido por alcanzar el límite de acciones.";
                continue;
            }
        }
        else
        {
            accion = LeerAccionDesdeTeclado(
                agenteInteligente,
                mundo,
                baseConocimiento,
                percepcionActual,
                out mensajeDecisionAgente,
                out bool activarModoAutomatico
            );

            if (activarModoAutomatico)
            {
                modoAutomatico = true;
                accionesAutomaticas = 0;
                mensajeActual = "Modo automático activado. Presiona P para pausar o Q para terminar.";
                continue;
            }
        }

        if (accion is null)
        {
            terminarPrueba = true;
            mensajeActual = "Prueba terminada por el usuario.";
            continue;
        }

        if (accion == TipoAccion.Ninguno)
        {
            mensajeActual = string.IsNullOrWhiteSpace(mensajeDecisionAgente)
                ? "No se realizó ninguna acción."
                : mensajeDecisionAgente;

            modoAutomatico = false;
            continue;
        }

        var resultado = mundo.EjecutarAccion(accion.Value);

        percepcionActual = resultado.Percepcion;

        mensajeActual = string.IsNullOrWhiteSpace(mensajeDecisionAgente)
            ? resultado.Mensaje
            : $"{mensajeDecisionAgente} | {resultado.Mensaje}";

        if (mundo.EstadoJuego == EstadoJuego.EnProgreso)
        {
            baseConocimiento.RegistrarPercepcion(
                mundo.EstadoAgente.Posicion,
                percepcionActual
            );
        }
    }

    DibujarPantalla(
        mundo,
        baseConocimiento,
        percepcionActual,
        mensajeActual,
        juegoFinalizado: true,
        modoAutomatico: false
    );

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
    bool juegoFinalizado,
    bool modoAutomatico)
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
        if (modoAutomatico)
        {
            RenderizadorConsola.MostrarMenuAutomatico();
        }
        else
        {
            RenderizadorConsola.MostrarMenuAcciones();
        }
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
    out string? mensajeDecisionAgente,
    out bool activarModoAutomatico)
{
    mensajeDecisionAgente = null;
    activarModoAutomatico = false;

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

    if (tecla == ConsoleKey.R)
    {
        activarModoAutomatico = true;
        mensajeDecisionAgente = "Modo automático activado.";
        return TipoAccion.Ninguno;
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