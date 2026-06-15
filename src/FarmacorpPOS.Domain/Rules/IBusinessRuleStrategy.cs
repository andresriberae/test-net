namespace FarmacorpPOS.Domain.Rules;

/// <summary>
/// Define las reglas de negocio relacionadas con el cálculo de precios,
/// descuentos y validaciones de venta.
/// Permite intercambiar diferentes comportamientos mediante el patrón Strategy.
/// </summary>
public interface IBusinessRuleStrategy
{
    /// <summary>
    /// Calcula el precio de venta a partir del costo del producto.
    /// </summary>
    /// <param name="cost">Costo base del producto.</param>
    /// <returns>Precio de venta calculado.</returns>
    decimal CalculatePrice(decimal cost);

    /// <summary>
    /// Aplica un descuento al precio indicado.
    /// </summary>
    /// <param name="price">Precio base.</param>
    /// <returns>Precio final con descuento aplicado.</returns>
    decimal ApplyDiscount(decimal price);

    /// <summary>
    /// Determina si el producto puede ser vendido según las reglas vigentes.
    /// </summary>
    /// <param name="stock">Stock disponible.</param>
    /// <returns>
    /// true si la venta está permitida; de lo contrario false.
    /// </returns>
    bool CanSell(int stock);
}