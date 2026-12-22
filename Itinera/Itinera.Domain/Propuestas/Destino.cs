namespace Itinera.Domain.Propuestas;

public class Destino
{
    public int Id { get; private set; }
    public int CiudadId { get; private set; }
    public bool Activo { get; private set; } = true;
    public Ciudad Ciudad { get; private set; }
    public List<Actividad> Actividades { get; private set; } = new();

    private Destino()
    {
    }

    public Destino(Ciudad ciudad)
    {
        ArgumentNullException.ThrowIfNull(ciudad);

        Ciudad = ciudad;
        CiudadId = ciudad.Id;
    }

    public void ActualizarDatos(Ciudad ciudad)
    {
        ArgumentNullException.ThrowIfNull(ciudad);

        Ciudad = ciudad;
        CiudadId = ciudad.Id;
    }

    public void AgregarActividad(Actividad actividad)
    {
        Actividades.Add(actividad);
    }

    public void Desactivar() => Activo = false;
    public void Activar() => Activo = true;

    /// <summary>
    /// El destino deshabilitado sigue en el catálogo, pero no se ofrece en propuestas nuevas
    /// ni la recomienda la IA. No es una baja: se puede volver a habilitar.
    /// </summary>
    public bool Habilitado { get; private set; } = true;

    public void Deshabilitar() => Habilitado = false;
    public void Habilitar() => Habilitado = true;
}
