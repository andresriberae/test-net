namespace FarmacorpPOS.Domain.Rules;

/// <summary>
/// Implementa las reglas de negocio estándar del sistema.
///
/// Reglas:
/// - Precio = costo + 50%
/// - Descuento = 30%
/// - Venta permitida si existe al menos una unidad en stock.
/// </summary>
public class BaseBusinessRuleStrategy : IBusinessRuleStrategy
{
    /// <inheritdoc/>
    public decimal CalculatePrice(decimal cost)
    {
        return cost * 1.5m;
    }

    /// <inheritdoc/>
    public decimal ApplyDiscount(decimal price)
    {
        return price * 0.7m;
    }

    /// <inheritdoc/>
    public bool CanSell(int stock)
    {
        return stock > 0;
    }
}