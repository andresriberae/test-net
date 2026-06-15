using FarmacorpPOS.Domain.Rules;
namespace FarmacorpPOS.Application.Strategies;

public class BusinessRuleContext
{
    public IBusinessRuleStrategy CurrentStrategy { get; private set; }

    public BusinessRuleContext()
    {
        CurrentStrategy = new BaseBusinessRuleStrategy();
    }

    public void UseBaseRules()
    {
        CurrentStrategy = new BaseBusinessRuleStrategy();
    }

    public void UseGanaMaxRules()
    {
        CurrentStrategy = new GanaMaxBusinessRuleStrategy();
    }

    public string CurrentMode =>
        CurrentStrategy is GanaMaxBusinessRuleStrategy
            ? "GanaMax"
            : "Base";
}