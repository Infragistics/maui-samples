using System;
using System.Collections.Generic;
public class ValueOverlayDataItem
{
    public double Label { get; set; }
    public double Value { get; set; }
}

public class ValueOverlayData
    : List<ValueOverlayDataItem>
{
    public ValueOverlayData()
    {
        this.Add(new ValueOverlayDataItem() { Label = 1, Value = 1 });
        this.Add(new ValueOverlayDataItem() { Label = 2, Value = 2 });
        this.Add(new ValueOverlayDataItem() { Label = 3, Value = 6 });
        this.Add(new ValueOverlayDataItem() { Label = 4, Value = 8 });
        this.Add(new ValueOverlayDataItem() { Label = 5, Value = 2 });
        this.Add(new ValueOverlayDataItem() { Label = 6, Value = 6 });
        this.Add(new ValueOverlayDataItem() { Label = 7, Value = 4 });
        this.Add(new ValueOverlayDataItem() { Label = 8, Value = 2 });
        this.Add(new ValueOverlayDataItem() { Label = 9, Value = 1 });
    }
}
