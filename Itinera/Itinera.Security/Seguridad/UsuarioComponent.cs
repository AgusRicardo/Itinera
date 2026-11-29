namespace Itinera.Security.Domain;

public abstract class UsuarioComponent
{
    public Guid Id { get; protected set; }
    public string Nombre { get; protected set; }

    public const int LargoMaximoNombre = 200;

    protected UsuarioComponent(string nombre)
    {
        if (nombre?.Length > LargoMaximoNombre)
            throw new ArgumentException($"El nombre y el apellido juntos admiten hasta {LargoMaximoNombre} caracteres.", nameof(nombre));

        Id = Guid.NewGuid();
        Nombre = nombre;
    }

    protected UsuarioComponent() { }

    public virtual void Agregar(UsuarioComponent componente)
        => throw new InvalidOperationException("Solo los grupos pueden contener miembros.");

    public virtual void Quitar(UsuarioComponent componente)
        => throw new InvalidOperationException("Solo los grupos pueden contener miembros.");

    public virtual IReadOnlyList<UsuarioComponent> ObtenerMiembros()
        => throw new InvalidOperationException("Solo los grupos pueden contener miembros.");
}
