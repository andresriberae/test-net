namespace FarmacorpPOS.Application.Interfaces;

/// <summary>
/// Coordina el acceso a los repositorios y garantiza que las
/// operaciones realizadas formen parte de una misma unidad de trabajo.
/// Implementa el patrón Unit of Work.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Repositorio para la gestión de productos.
    /// </summary>
    IProductRepository Products { get; }

    /// <summary>
    /// Repositorio para la gestión de categorías.
    /// </summary>
    ICategoryRepository Categories { get; }

    /// <summary>
    /// Repositorio para la gestión de códigos de barras.
    /// </summary>
    IBarcodeRepository Barcodes { get; }

    /// <summary>
    /// Repositorio para la gestión de ventas.
    /// </summary>
    ISaleRepository Sales { get; }

    /// <summary>
    /// Confirma todos los cambios pendientes en la base de datos.
    /// </summary>
    /// <returns>
    /// Número de registros afectados.
    /// </returns>
    Task<int> SaveChangesAsync();
}