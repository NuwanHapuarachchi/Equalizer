using System;
using System.ComponentModel;

namespace Equalizer.Models
{
    public class EqualizerBand : INotifyPropertyChanged
    {
        private double _gain;
        private double _frequency;
        private string _label;

        public double Gain
        {
            get => _gain;
            set
            {
                if (_gain != value)
                {
                    _gain = Math.Max(-20, Math.Min(20, value)); // Limit to -20dB to +20dB
                    OnPropertyChanged();
                }
            }
        }

        public double Frequency
        {
            get => _frequency;
            set
            {
                if (_frequency != value)
                {
                    _frequency = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Label
        {
            get => _label;
            set
            {
                if (_label != value)
                {
                    _label = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}