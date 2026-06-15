namespace FarmacorpPOS.Domain.Rules;

/// <summary>
/// Implementa las reglas promocionales de la estrategia GanaMax.
///
/// Reglas:
/// - Precio = costo + 80%
/// - Descuento = 10%
/// - La venta solo es válida si después de vender
///   permanece un stock superior a 10 unidades.
/// </summary>
public class GanaMaxBusinessRuleStrategy : IBusinessRuleStrategy
{
    /// <inheritdoc/>
    public decimal CalculatePrice(decimal cost)
    {
        return cost * 1.8m;
    }

    /// <inheritdoc/>
    public decimal ApplyDiscount(decimal price)
    {
        return price * 0.9m;
    }

    /// <inheritdoc/>
    public bool CanSell(int stock)
    {
        return stock -1 > 10;
    }
}