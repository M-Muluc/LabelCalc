namespace LabelCalc.Models;

public record OptimizationResult(CalcResult BestResult, CalcResult[,,] Results);