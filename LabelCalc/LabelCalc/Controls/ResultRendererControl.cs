using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using LabelCalc.Models;

namespace LabelCalc.Controls;

public class ResultRendererControl : Control
{
    private const double PaddingVal = 10.0;
    private const double FontSize = 6.0;
    private const double ThinStroke = 0.3;
    private const double ThickStroke = 0.6;
    private const double TickSize = 2.0;
    private const double DataHeight = 15.0;
    
    private static readonly IPen ThinPen = new Pen(Brushes.Black, ThinStroke);
    private static readonly IPen ThickPen = new Pen(Brushes.Black, ThickStroke);
    private static readonly IBrush ContentBrush = new SolidColorBrush(Colors.Silver);
    private static readonly IBrush BackgroundBrush = new SolidColorBrush(Colors.White);
    private static readonly IBrush LabelGradient = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.FromRgb(255, 232, 128), 0),
            new GradientStop(Color.FromRgb(255, 248, 208), 1)
        }
    };

    static ResultRendererControl()
    {
        AffectsRender<ResultRendererControl>(CalcResultProperty);
        AffectsMeasure<ResultRendererControl>(CalcResultProperty);
    }

    public CalcResult? CalcResult
    {
        get => GetValue(CalcResultProperty);
        set => SetValue(CalcResultProperty, value);
    }

    public static readonly StyledProperty<CalcResult?> CalcResultProperty =
        AvaloniaProperty.Register<ResultRendererControl, CalcResult?>(nameof(CalcResult));

    protected override Size MeasureOverride(Size availableSize)
    {
        if (CalcResult is not { } result)
        {
            return new Size(0, 0);
        }

        double width = PaddingVal * 2 + result.Roll.Width;
        double height = PaddingVal * 2 + result.Gear.Size + DataHeight;

        return new Size(width, height);
    }

    public override void Render(DrawingContext context)
    {
        if (CalcResult is not { } res) return;

        Rect canvasRect = new(0, 0, Bounds.Width, Bounds.Height);
        
        DrawCanvas(context, res, canvasRect);
        DrawUsage(context, res);

        if (res.Lanes == 0 || res.Rows == 0) return;

        DrawLabels(context, res);
        DrawGapSizes(context, res);
    }

    private void DrawUsage(DrawingContext context, CalcResult res)
    {
        double usedArea = Math.Round(res.UsedAreaPercent, 2);
        FormattedText rollText = CreateText($"Процент использования: {usedArea}%");
        double x = PaddingVal;
        double y = PaddingVal + res.Gear.Size + ((DataHeight + PaddingVal) / 2);
        context.DrawText(rollText, new Point(x, y));
    }

    private void DrawCanvas(DrawingContext context, CalcResult res, Rect bounds)
    {
        context.DrawRectangle(BackgroundBrush, null, bounds);

        double endX = PaddingVal + res.Roll.Width;
        double endY = PaddingVal + res.Gear.Size;
        
        Rect mainRect = new(new Point(PaddingVal, PaddingVal), new Point(endX, endY));
        context.DrawRectangle(ContentBrush, ThickPen, mainRect);

        DrawCanvasDimensions(context, res);
    }

    private void DrawCanvasDimensions(DrawingContext context, CalcResult res)
    {
        FormattedText rollText = CreateText($"{res.Roll.Width} (Ширина)");
        double rollX = PaddingVal + (res.Roll.Width / 2) - (rollText.Width / 2);
        double rollY = PaddingVal - rollText.Height - 1;
        context.DrawText(rollText, new Point(rollX, rollY));
        
        FormattedText gearText = CreateText($"{res.Gear.Name} — {res.Gear.Size} (Рапорт)");
        double gearX = PaddingVal + res.Roll.Width + gearText.Height + 1;
        double gearY = PaddingVal + (res.Gear.Size / 2) - (gearText.Width / 2);
        
        DrawRotatedText(context, gearText, new Point(gearX, gearY), 90);
    }

    private void DrawLabels(DrawingContext context, CalcResult res)
    {
        double labelWidth = res.LabelingSide == LabelingSide.Width ? res.Label.Width : res.Label.Height;
        double labelHeight = res.LabelingSide == LabelingSide.Width ? res.Label.Height : res.Label.Width;

        double startX = PaddingVal + res.LeftMargin;
        double currentY = PaddingVal + res.TopBottomMargin;

        for (int row = 0; row < res.Rows; row++)
        {
            double currentX = startX;

            for (int lane = 0; lane < res.Lanes; lane++)
            {
                Rect rect = new(currentX, currentY, labelWidth, labelHeight);
                
                context.DrawRectangle(LabelGradient, null, rect);
                DrawLabelDimensions(context, rect);
                
                currentX += labelWidth + res.HorizontalGap;
            }
            currentY += labelHeight + res.VerticalGap;
        }
    }

    private void DrawLabelDimensions(DrawingContext context, Rect rect)
    {
        FormattedText wText = CreateText(rect.Width.ToString(CultureInfo.InvariantCulture));
        double wx = rect.Center.X - (wText.Width / 2);
        double wy = rect.Y;
        context.DrawText(wText, new Point(wx, wy));
        
        FormattedText hText = CreateText(rect.Height.ToString(CultureInfo.InvariantCulture));
        double hx = rect.X + hText.Height;
        double hy = rect.Center.Y - (hText.Width / 2);
        DrawRotatedText(context, hText, new Point(hx, hy), 90);
    }

    private void DrawGapSizes(DrawingContext context, CalcResult res)
    {
        double gearSize = res.Gear.Size;
        double rollWidth = res.Roll.Width;

        // TopBottomMargin
        DrawDimensionMarker(context, 
            start: new Point(PaddingVal - TickSize, PaddingVal),
            end: new Point(PaddingVal - TickSize, PaddingVal + res.TopBottomMargin),
            extensionLength: res.LeftMargin + TickSize,
            value: res.TopBottomMargin,
            isHorizontal: false,
            isTextRotated: true);

        // Left Margin
        double lrMarginStartY = PaddingVal + gearSize - res.TopBottomMargin;
        DrawDimensionMarker(context,
            start: new Point(PaddingVal, lrMarginStartY),
            end: new Point(PaddingVal + res.LeftMargin, lrMarginStartY),
            extensionLength: res.TopBottomMargin + TickSize,
            value: res.LeftMargin,
            isHorizontal: true);

        // Right Margin
        double rightMarginStartX = PaddingVal + rollWidth - res.RightMargin;
        DrawDimensionMarker(context,
            start: new Point(rightMarginStartX, lrMarginStartY),
            end: new Point(PaddingVal + rollWidth, lrMarginStartY),
            extensionLength: res.TopBottomMargin + TickSize,
            value: res.RightMargin,
            isHorizontal: true);

        // Vertical Gap
        if (res.Rows > 1)
        {
            double labelH = res.LabelingSide == LabelingSide.Width ? res.Label.Height : res.Label.Width;
            double gapYStart = PaddingVal + res.TopBottomMargin + labelH;
            
            DrawDimensionMarker(context,
                start: new Point(PaddingVal - TickSize, gapYStart),
                end: new Point(PaddingVal - TickSize, gapYStart + res.VerticalGap),
                extensionLength: res.LeftMargin + TickSize,
                value: res.VerticalGap,
                isHorizontal: false,
                isTextRotated: true);
        }

        // Horizontal Gap
        if (res.Lanes > 1)
        {
            double labelW = res.LabelingSide == LabelingSide.Width ? res.Label.Width : res.Label.Height;
            double gapXStart = PaddingVal + res.LeftMargin + labelW;

            DrawDimensionMarker(context,
                start: new Point(gapXStart, lrMarginStartY),
                end: new Point(gapXStart + res.HorizontalGap, lrMarginStartY),
                extensionLength: res.TopBottomMargin + TickSize,
                value: res.HorizontalGap,
                isHorizontal: true);
        }
    }

    private void DrawDimensionMarker(
        DrawingContext context, 
        Point start, 
        Point end, 
        double extensionLength, 
        double value, 
        bool isHorizontal,
        bool isTextRotated = false)
    {
        Point p1ExtEnd, p2ExtEnd;

        if (isHorizontal)
        {
            p1ExtEnd = new Point(start.X, start.Y + extensionLength);
            p2ExtEnd = new Point(end.X, end.Y + extensionLength);
        }
        else
        {
            p1ExtEnd = new Point(start.X + extensionLength, start.Y);
            p2ExtEnd = new Point(end.X + extensionLength, end.Y);
        }

        context.DrawLine(ThinPen, start, p1ExtEnd);
        context.DrawLine(ThinPen, end, p2ExtEnd);
        
        FormattedText text = CreateText(Math.Round(value, 2).ToString(CultureInfo.InvariantCulture));
        
        Point textLocation;
        if (isHorizontal)
        {
            double centerX = start.X + (end.X - start.X) / 2;
            textLocation = new Point(centerX - (text.Width / 2), p1ExtEnd.Y);
        }
        else
        {
            double centerY = start.Y + (end.Y - start.Y) / 2;
            textLocation = new Point(start.X, centerY - (text.Width / 2)); 
        }

        if (isTextRotated)
        {
            DrawRotatedText(context, text, textLocation, 90);
        }
        else
        {
            context.DrawText(text, textLocation);
        }
    }

    private static FormattedText CreateText(string text)
    {
        return new FormattedText(
            text,
            CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight,
            Typeface.Default,
            FontSize,
            Brushes.Black);
    }

    private static void DrawRotatedText(DrawingContext context, FormattedText text, Point origin, double angle)
    {
        RotateTransform rotate = new(angle, origin.X, origin.Y);
    
        using (context.PushTransform(rotate.Value))
        {
            context.DrawText(text, origin);
        }
    }
}