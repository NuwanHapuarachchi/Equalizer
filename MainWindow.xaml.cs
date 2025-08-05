using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.UI;
using Equalizer.Models;

namespace Equalizer
{
    public sealed partial class MainWindow : Window, INotifyPropertyChanged
    {
        private ObservableCollection<EqualizerBand> _equalizerBands;
        private List<EqualizerPreset> _presets;
        private EqualizerPreset _selectedPreset;
        private DispatcherTimer _animationTimer;
        private Random _random = new Random();
        private List<Rectangle> _spectrumBars = new List<Rectangle>();
        private List<Rectangle> _frequencyResponseCurve = new List<Rectangle>();

        // Additional audio properties for enhanced features  
        private double _clarity = 50;
        private double _ambience = 30;
        private double _surroundSound = 0;
        private double _dynamicBoost = 20;
        private double _bassBoost = 40;

        public ObservableCollection<EqualizerBand> EqualizerBands
        {
            get => _equalizerBands;
            set
            {
                _equalizerBands = value;
                OnPropertyChanged();
            }
        }

        public List<EqualizerPreset> Presets
        {
            get => _presets;
            set
            {
                _presets = value;
                OnPropertyChanged();
            }
        }

        public EqualizerPreset SelectedPreset
        {
            get => _selectedPreset;
            set
            {
                _selectedPreset = value;
                OnPropertyChanged();
                ApplyPreset();
            }
        }

        public double Clarity
        {
            get => _clarity;
            set { _clarity = value; OnPropertyChanged(); }
        }

        public double Ambience
        {
            get => _ambience;
            set { _ambience = value; OnPropertyChanged(); }
        }

        public double SurroundSound
        {
            get => _surroundSound;
            set { _surroundSound = value; OnPropertyChanged(); }
        }

        public double DynamicBoost
        {
            get => _dynamicBoost;
            set { _dynamicBoost = value; OnPropertyChanged(); }
        }

        public double BassBoost
        {
            get => _bassBoost;
            set { _bassBoost = value; OnPropertyChanged(); }
        }

        public MainWindow()
        {
            this.InitializeComponent();
            InitializeEqualizer();
            InitializeSpectrum();
            InitializeFrequencyResponse();
        }

        private void InitializeEqualizer()
        {
            // Initialize frequency bands with FXSound-style frequencies
            EqualizerBands = new ObservableCollection<EqualizerBand>
            {
                new EqualizerBand { Frequency = 115, Label = "115 Hz", Gain = 0 },
                new EqualizerBand { Frequency = 250, Label = "250 Hz", Gain = 0 },
                new EqualizerBand { Frequency = 450, Label = "450 Hz", Gain = 0 },
                new EqualizerBand { Frequency = 630, Label = "630 Hz", Gain = 0 },
                new EqualizerBand { Frequency = 1250, Label = "1.25 kHz", Gain = 0 },
                new EqualizerBand { Frequency = 2700, Label = "2.70 kHz", Gain = 0 },
                new EqualizerBand { Frequency = 5300, Label = "5.30 kHz", Gain = 0 },
                new EqualizerBand { Frequency = 7500, Label = "7.50 kHz", Gain = 0 },
                new EqualizerBand { Frequency = 13000, Label = "13.00 kHz", Gain = 0 }
            };

            // Subscribe to property changes for real-time frequency response updates
            foreach (var band in EqualizerBands)
            {
                band.PropertyChanged += (s, e) => 
                {
                    if (e.PropertyName == nameof(EqualizerBand.Gain))
                        UpdateFrequencyResponse();
                };
            }

            // Initialize presets using the EqualizerPreset class
            Presets = EqualizerPreset.GetAllPresets();
            SelectedPreset = Presets.First();

            // Start animation timer for real-time visual effects
            _animationTimer = new DispatcherTimer();
            _animationTimer.Interval = TimeSpan.FromMilliseconds(50);
            _animationTimer.Tick += AnimationTimer_Tick;
            _animationTimer.Start();
        }

        private void InitializeSpectrum()
        {
            // Create enhanced spectrum bars for visualization
            for (int i = 0; i < 60; i++)
            {
                var bar = new Rectangle
                {
                    Fill = new SolidColorBrush(Color.FromArgb(255, 255, 71, 87)),
                    Width = 4,
                    Height = 10,
                    RadiusX = 1,
                    RadiusY = 1
                };
                
                Canvas.SetLeft(bar, i * 5);
                Canvas.SetTop(bar, 90);
                
                SpectrumCanvas.Children.Add(bar);
                _spectrumBars.Add(bar);
            }
        }

        private void InitializeFrequencyResponse()
        {
            // Create frequency response curve visualization
            for (int i = 0; i < 60; i++)
            {
                var point = new Rectangle
                {
                    Fill = new SolidColorBrush(Color.FromArgb(150, 255, 71, 87)),
                    Width = 3,
                    Height = 3,
                    RadiusX = 1.5,
                    RadiusY = 1.5
                };
                
                Canvas.SetLeft(point, i * 5);
                Canvas.SetTop(point, 45); // Start at center
                SpectrumCanvas.Children.Add(point);
                _frequencyResponseCurve.Add(point);
            }
            
            UpdateFrequencyResponse();
        }

        private void UpdateFrequencyResponse()
        {
            if (_frequencyResponseCurve.Count == 0) return;

            var canvasHeight = 100;
            var centerY = canvasHeight / 2;
            
            for (int i = 0; i < _frequencyResponseCurve.Count; i++)
            {
                var point = _frequencyResponseCurve[i];
                
                // Map point to frequency band
                var bandIndex = (int)((double)i / _frequencyResponseCurve.Count * EqualizerBands.Count);
                bandIndex = Math.Min(bandIndex, EqualizerBands.Count - 1);
                
                var gain = EqualizerBands[bandIndex].Gain;
                var y = centerY - (gain * 2.5); // Scale gain to pixels
                
                Canvas.SetTop(point, Math.Max(5, Math.Min(canvasHeight - 5, y)));
            }
        }

        private void ApplyPreset()
        {
            if (SelectedPreset == null) return;

            foreach (var band in EqualizerBands)
            {
                // Find closest frequency in preset
                var closestFreq = SelectedPreset.BandGains.Keys
                    .OrderBy(f => Math.Abs(f - band.Frequency))
                    .FirstOrDefault();
                
                if (closestFreq > 0 && SelectedPreset.BandGains.ContainsKey(closestFreq))
                {
                    band.Gain = SelectedPreset.BandGains[closestFreq];
                }
            }
        }

        private void AnimationTimer_Tick(object sender, object e)
        {
            // Enhanced spectrum animation with EQ influence
            for (int i = 0; i < _spectrumBars.Count; i++)
            {
                var bar = _spectrumBars[i];
                
                // Map bar to frequency band for realistic EQ response
                var freqIndex = (int)((double)i / _spectrumBars.Count * EqualizerBands.Count);
                freqIndex = Math.Min(freqIndex, EqualizerBands.Count - 1);
                
                var bandGain = EqualizerBands[freqIndex].Gain;
                var gainMultiplier = Math.Max(0.1, 1.0 + (bandGain / 15.0));
                
                // Simulate more realistic audio with frequency-dependent behavior
                var baseHeight = _random.Next(8, 50);
                var finalHeight = Math.Max(3, Math.Min(80, baseHeight * gainMultiplier));
                
                bar.Height = finalHeight;
                Canvas.SetTop(bar, 90 - finalHeight);
                
                // Enhanced color coding by frequency range
                var intensity = Math.Min(1.0, finalHeight / 60.0);
                Color color;
                
                if (freqIndex < 2) // Sub-bass and bass - red
                    color = Color.FromArgb(255, (byte)(255 * intensity), (byte)(50 * intensity), (byte)(80 * intensity));
                else if (freqIndex < 5) // Low-mid and mid - orange/yellow
                    color = Color.FromArgb(255, (byte)(255 * intensity), (byte)(180 * intensity), (byte)(50 * intensity));
                else if (freqIndex < 7) // High-mid - green
                    color = Color.FromArgb(255, (byte)(100 * intensity), (byte)(255 * intensity), (byte)(100 * intensity));
                else // Treble - blue/purple
                    color = Color.FromArgb(255, (byte)(150 * intensity), (byte)(100 * intensity), (byte)(255 * intensity));
                
                bar.Fill = new SolidColorBrush(color);
            }
        }

        private void PresetButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is EqualizerPreset preset)
            {
                SelectedPreset = preset;
                
                // Visual feedback animation
                AnimateButtonPress(button);
            }
        }

        private void AnimateButtonPress(Button button)
        {
            var originalBg = button.Background;
            button.Background = new SolidColorBrush(Color.FromArgb(255, 255, 71, 87));
            
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
            timer.Tick += (s, e) =>
            {
                button.Background = originalBg;
                timer.Stop();
            };
            timer.Start();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            // Reset all bands to 0
            foreach (var band in EqualizerBands)
            {
                band.Gain = 0;
            }
            
            // Reset audio effects
            Clarity = 50;
            Ambience = 30;
            SurroundSound = 0;
            DynamicBoost = 20;
            BassBoost = 40;
            
            // Select flat preset
            SelectedPreset = Presets.FirstOrDefault(p => p.Name == "Flat");
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
