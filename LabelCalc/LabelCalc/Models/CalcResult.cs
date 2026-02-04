namespace LabelCalc.Models;

public record CalcResult
{
    public double LeftMargin { get; init; }
    public double RightMargin { get; init; }
    public double TopBottomMargin { get; init; }
    public required Label Label { get; init; }
    public LabelingSide LabelingSide { get; init; }
    public Roll Roll { get; init; }
    public Gear Gear { get; init; }
    public double VerticalGap { get; init; }
    public double HorizontalGap { get; init; }
    public int Lanes { get; init; }
    public int Rows { get; init; }
    public double UsedArea { get; init; }
    public double UsedAreaPercent { get; init; }
    public double TotalArea { get; init; }
}