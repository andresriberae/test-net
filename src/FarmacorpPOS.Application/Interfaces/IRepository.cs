using System.Linq.Expressions;

namespace FarmacorpPOS.Application.Interfaces;

/// <summary>
/// Define las operaciones genéricas de acceso a datos para una entidad.
/// Implementa el patrón Repository para desacoplar la lógica de negocio
/// de la tecnología de persistencia utilizada.
/// </summary>
/// <typeparam name="T">
/// Tipo de entidad administrada por el repositorio.
/// </typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Obtiene una entidad por su identificador único.
    /// </summary>
    /// <param name="id">Identificador de la entidad.</param>
    /// <returns>
    /// La entidad encontrada o null si no existe.
    /// </returns>
    Task<T?> GetByIdAsync(Guid id);

    /// <summary>
    /// Obtiene todas las entidades del repositorio.
    /// </summary>
    /// <returns>Colección de entidades.</returns>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Busca entidades que cumplan una condición específica.
    /// </summary>
    /// <param name="predicate">
    /// Expresión utilizada como filtro.
    /// </param>
    /// <returns>
    /// Colección de entidades que cumplen la condición.
    /// </returns>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Agrega una nueva entidad al repositorio.
    /// </summary>
    /// <param name="entity">Entidad a registrar.</param>
    Task AddAsync(T entity);

    /// <summary>
    /// Marca una entidad como modificada.
    /// </summary>
    /// <param name="entity">Entidad a actualizar.</param>
    void Update(T entity);

    /// <summary>
    /// Marca una entidad para su eliminación.
    /// </summary>
    /// <param name="entity">Entidad a eliminar.</param>
    void Delete(T entity);
}