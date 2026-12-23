using System;
using System.Collections.Generic;
public class EnergyMarketShareItem
{
    public double MarketShare { get; set; }
    public string Company { get; set; }
    public string Summary { get; set; }
}

public class EnergyMarketShare
    : List<EnergyMarketShareItem>
{
    public EnergyMarketShare()
    {
        this.Add(new EnergyMarketShareItem() { MarketShare = 37, Company = @"Cooling", Summary = @"Cooling 37%" });
        this.Add(new EnergyMarketShareItem() { MarketShare = 25, Company = @"Residential", Summary = @"Residential 25%" });
        this.Add(new EnergyMarketShareItem() { MarketShare = 12, Company = @"Heating", Summary = @"Heating 12%" });
        this.Add(new EnergyMarketShareItem() { MarketShare = 8, Company = @"Lighting", Summary = @"Lighting 8%" });
        this.Add(new EnergyMarketShareItem() { MarketShare = 18, Company = @"Other", Summary = @"Other 18%" });
    }
}
