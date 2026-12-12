namespace Itinera.Application.Propuestas.Services;

/// <summary>
/// Decide quién queda como responsable de una propuesta nueva: quien puede asignar propuestas
/// elige a cualquier empleado; el resto solo puede crearlas a su nombre.
/// </summary>
public static class EmpleadoResponsable
{
    public static int Resolver(int solicitado, int? empleadoDeLaSesion, bool puedeAsignarOtroEmpleado)
    {
        if (puedeAsignarOtroEmpleado)
            return solicitado;

        if (empleadoDeLaSesion is null || solicitado != empleadoDeLaSesion)
            throw new InvalidOperationException("Solo podés crear propuestas a tu nombre.");

        return solicitado;
    }
}
