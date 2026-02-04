using System;
using System.Diagnostics.CodeAnalysis;
using System.Reactive;
using System.Reactive.Linq;
using LabelCalc.Domain;
using LabelCalc.Models;
using ReactiveUI;

namespace LabelCalc.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly Label _label = new();
        private readonly LayoutSettings _layout = new();
        
        private CalcResult _bestResult;
        
        public double? LabelWidth
        {
            get => _label.Width;
            set 
            {
                if (Equals(_label.Width, value)) return;
                _label.Width = value ?? 0;
                this.RaisePropertyChanged();
            }
        }
        public double? LabelHeight 
        { 
            get => _label.Height;
            set
            {
                if (Equals(_label.Height, value)) return;
                _label.Height = value ?? 0;
                this.RaisePropertyChanged();
            }
        }
        
        public double? MinLanesGap 
        { 
            get => _layout.MinLanesGap;
            set
            {
                double minGap = _layout.MinLanesGap;
                this.RaiseAndSetIfChanged(ref minGap, value ?? 0);
                _layout.MinLanesGap = minGap;
            }
        }
        
        public double? MinRowsGap 
        { 
            get => _layout.MinRowsGap;
            set
            {
                double minGap = _layout.MinRowsGap;
                this.RaiseAndSetIfChanged(ref minGap, value ?? 0);
                _layout.MinRowsGap = minGap;
            }
        }

        public double? LeftMargin
        {
            get => _layout.LeftMargin;
            set 
            {
                double layoutLeftMargin = _layout.LeftMargin;
                this.RaiseAndSetIfChanged(ref layoutLeftMargin, value ?? 0);
                _layout.LeftMargin = value ?? 0;
            }
        }
        public double? RightMargin
        {
            get => _layout.RightMargin;
            set
            {
                double layoutRightMargin = _layout.RightMargin;
                this.RaiseAndSetIfChanged(ref layoutRightMargin, value ?? 0);
                _layout.RightMargin = value ?? 0;
            }
        }
        
        public static Gear[] Gears { get; } =
        [
            new("70z", 222.25),
            new("78z", 247.65),
            new("88z", 279.4),
            new("96z", 304.8),
        ];
        public int SelectedGearIndex 
        { 
            get;
            set => this.RaiseAndSetIfChanged(ref field, value);
        } = 0;

        public static Roll[] Rolls { get; } =
        [
            new(100),
            new(125),
            new(165),
            new(200),
            new(250),
            new(330),
        ];
        public int SelectedRollIndex { 
            get;
            set => this.RaiseAndSetIfChanged(ref field, value);
        } = 0;

        public Array LabelingSideValues => Enum.GetValues<LabelingSide>();
        public LabelingSide SelectedLabelingSide
        {
            get;
            set => this.RaiseAndSetIfChanged(ref field, value);
        }
        public CalcResult CurrentResult { 
            get;
            set => this.RaiseAndSetIfChanged(ref field, value);
        }
        public CalcResult[,,] CalcResults { get; set; }
        
        public ReactiveCommand<Unit,Unit> SelectOptimizedResultCommand { get; }
        
        [RequiresUnreferencedCode("")]
        public MainViewModel()
        {
            SelectOptimizedResultCommand = ReactiveCommand.Create(SelectOptimizedResult);

            this.WhenAnyValue(
                x => x.LeftMargin, x => x.RightMargin, 
                x => x.MinLanesGap, x => x.MinRowsGap,
                x => x.LabelWidth, x => x.LabelHeight)
                .Subscribe(_ => Optimize());

            this.WhenAnyValue(x => x.SelectedRollIndex)
                .Subscribe(i => SelectResult(rollIndex: i));

            this.WhenAnyValue(x => x.SelectedGearIndex)
                .Subscribe(i => SelectResult(gearIndex: i));
            
            this.WhenAnyValue(x => x.SelectedLabelingSide)
                .Subscribe(side => SelectResult(labelingSide: side));
            
            Optimize();
        }

        private void SelectOptimizedResult()
        {
            CurrentResult = _bestResult;
        }
        
        private void SelectResult(int? rollIndex = null, int? gearIndex = null, LabelingSide? labelingSide = null)
        {
            CurrentResult = CalcResults[
                gearIndex ?? SelectedGearIndex, 
                rollIndex ?? SelectedRollIndex, 
                (labelingSide ?? SelectedLabelingSide) == LabelingSide.Width ? 1 : 0];
        }

        [MemberNotNull([nameof(CalcResults), nameof(CurrentResult), nameof(_bestResult)])]
        private void Optimize()
        {
            OptimizationResult result =  LayoutOptimizer.Optimize(_label, _layout, Gears, Rolls);

            _bestResult = result.BestResult;
            CurrentResult = result.BestResult;
            CalcResults = result.Results;
            
            SelectedGearIndex = Gears.IndexOf(_bestResult.Gear);
            SelectedRollIndex = Rolls.IndexOf(_bestResult.Roll);
            
            SelectedLabelingSide = _bestResult.LabelingSide;
        }
    }
}
