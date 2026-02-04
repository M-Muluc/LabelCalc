using System;
using LabelCalc.Models;

namespace LabelCalc.Domain;

public static class LayoutCalc
{
    public static CalcResult Calc(Label label, Gear gear, Roll roll, LayoutSettings layoutSettings, bool isLabelingWidthSide)
    {
        double labelingSide = (isLabelingWidthSide ? label.Width : label.Height);
        double nonLabelingSide = (isLabelingWidthSide ? label.Height : label.Width);
        
        double actualRollWidth = roll.Width - layoutSettings.LeftMargin - layoutSettings.RightMargin;
        if (labelingSide > actualRollWidth)
            return Fail(label, gear, roll, layoutSettings, isLabelingWidthSide);

        double actualGearSize = gear.Size + layoutSettings.MinRowsGap;
        if (nonLabelingSide > actualGearSize)
            return Fail(label, gear, roll, layoutSettings, isLabelingWidthSide);

        int lanes = (int)Math.Truncate((actualRollWidth + layoutSettings.MinLanesGap) / (labelingSide + layoutSettings.MinLanesGap));
        int rows = (int)Math.Truncate(gear.Size / (nonLabelingSide + layoutSettings.MinRowsGap));

        double horizontalGap = lanes == 1 ? 0 : (roll.Width - (lanes * labelingSide)) / (lanes + 1);
        double verticalGap = rows == 1 ? 0 : (gear.Size - (rows * nonLabelingSide)) / rows;

        double labelArea = label.Height * label.Width;
        double usedArea = labelArea * lanes * rows;

        double totalArea = gear.Size * roll.Width;
        double usedAreaPercent = (usedArea * 100) / totalArea;
        
        double usedWidth = lanes == 1 ? layoutSettings.LeftMargin + labelingSide 
            : layoutSettings.LeftMargin + (lanes * (labelingSide + horizontalGap) - horizontalGap);
        
        return new CalcResult
        {
            LeftMargin = lanes == 1 ? (roll.Width - labelingSide) / 2 : horizontalGap,
            RightMargin = lanes == 1 ? (roll.Width - labelingSide) / 2 : horizontalGap,
            TopBottomMargin = rows == 1 ? (gear.Size - nonLabelingSide) / 2 : verticalGap / 2,
            Label = label,
            LabelingSide = isLabelingWidthSide ? LabelingSide.Width : LabelingSide.Height,
            Roll = roll,
            Gear = gear,
            VerticalGap = verticalGap,
            HorizontalGap = horizontalGap,
            Lanes = lanes,
            Rows = rows,
            UsedArea = usedArea,
            UsedAreaPercent = usedAreaPercent,
            TotalArea = totalArea,
        };
    }
    
    private static CalcResult Fail(Label label, Gear gear, Roll roll, LayoutSettings layoutSettings, 
        bool isLabelingWidthSide) => new () 
    { 
        LeftMargin = layoutSettings.LeftMargin,
        RightMargin = layoutSettings.RightMargin,
        TopBottomMargin = 0,
        Label = label,
        LabelingSide = isLabelingWidthSide ? LabelingSide.Width : LabelingSide.Height,
        Roll = roll,
        Gear = gear,
        VerticalGap = 0,
        HorizontalGap = 0,
        Lanes = 0,
        Rows = 0,
        UsedArea = 0,
        UsedAreaPercent = 0,
        TotalArea = roll.Width * gear.Size,
    };
        
}