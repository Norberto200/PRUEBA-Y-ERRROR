namespace Core.Domain;

/// <summary>
/// Representa la entidad de dominio Cliente en el sistema de ventas.
/// </summary>
/// <param name="customerId">Identificador único del cliente.</param>
/// <param name="fullName">Nombre completo del cliente.</param>
public class Customer(int customerId, string fullName)
{
    public int CustomerId { get; init; } = customerId;
    public string FullName { get; init; } = fullName;

    /// <summary>
    /// Correo electrónico del cliente con validación mediante C# 14 'field'.
    /// </summary>
    public required string Email
    {
        get => field;
        set => field = value.Contains('@') ? value : throw new ArgumentException("El email debe contener un '@'.");
    }

    /// <summary>
    /// Indica si el cliente está activo en el sistema.
    /// </summary>
    public bool IsActive { get; set; } = true;
}
