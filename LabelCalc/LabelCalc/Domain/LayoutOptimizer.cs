using System.Collections.Generic;
using System.Linq;
using LabelCalc.Models;

namespace LabelCalc.Domain;

public static class LayoutOptimizer
{
    public static OptimizationResult Optimize(Label label, LayoutSettings layout, Gear[] gears, Roll[] rolls)
    {
        CalcResult[,,] results = new CalcResult[gears.Length, rolls.Length, 2];
        CalcResult? bestResult = null;
        
        for (int gearIndex = 0; gearIndex < gears.Length; gearIndex++)
        {
            for (int rollIndex = 0; rollIndex < rolls.Length; rollIndex++)
            {
                CalcResult result = LayoutCalc.Calc(label, gears[gearIndex], rolls[rollIndex], layout, false);
                if(bestResult is null || result.UsedAreaPercent > bestResult.UsedAreaPercent)
                    bestResult = result;
                results[gearIndex, rollIndex, 0] = result;

                result = LayoutCalc.Calc(label, gears[gearIndex], rolls[rollIndex], layout, true);
                if (result.UsedAreaPercent > bestResult.UsedAreaPercent)
                    bestResult = result;
                results[gearIndex, rollIndex, 1] = result;
            }
        }
        
        return new OptimizationResult(bestResult!, results);
    }
}