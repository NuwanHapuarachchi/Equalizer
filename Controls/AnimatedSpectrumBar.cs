using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using System;
using Windows.UI;

namespace Equalizer.Controls
{
    public sealed class AnimatedSpectrumBar : UserControl
    {
        private Rectangle _bar;
        private Storyboard _animationStoryboard;
        private DoubleAnimation _heightAnimation;
        private ColorAnimation _colorAnimation;

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register("Value", typeof(double), typeof(AnimatedSpectrumBar),
                new PropertyMetadata(0.0, OnValueChanged));

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register("MaxValue", typeof(double), typeof(AnimatedSpectrumBar),
                new PropertyMetadata(100.0));

        public double Value
        {
            get => (double)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public double MaxValue
        {
            get => (double)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        public AnimatedSpectrumBar()
        {
            InitializeBar();
        }

        private void InitializeBar()
        {
            Width = 4;
            Height = 100;

            _bar = new Rectangle
            {
                Fill = new SolidColorBrush(Color.FromArgb(255, 255, 71, 87)),
                Width = 4,
                RadiusX = 2,
                RadiusY = 2
            };

            Content = _bar;

            // Setup animations
            _animationStoryboard = new Storyboard();
            
            _heightAnimation = new DoubleAnimation
            {
                Duration = TimeSpan.FromMilliseconds(150),
                EasingFunction = new PowerEase { EasingMode = EasingMode.EaseOut, Power = 2 }
            };

            _colorAnimation = new ColorAnimation
            {
                Duration = TimeSpan.FromMilliseconds(150),
                EasingFunction = new PowerEase { EasingMode = EasingMode.EaseOut }
            };

            Storyboard.SetTarget(_heightAnimation, _bar);
            Storyboard.SetTargetProperty(_heightAnimation, "Height");

            Storyboard.SetTarget(_colorAnimation, _bar);
            Storyboard.SetTargetProperty(_colorAnimation, "(Rectangle.Fill).(SolidColorBrush.Color)");

            _animationStoryboard.Children.Add(_heightAnimation);
            _animationStoryboard.Children.Add(_colorAnimation);
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is AnimatedSpectrumBar bar)
            {
                bar.AnimateToValue((double)e.NewValue);
            }
        }

        private void AnimateToValue(double value)
        {
            var normalizedValue = Math.Max(0, Math.Min(1, value / MaxValue));
            var targetHeight = normalizedValue * Height;

            _heightAnimation.To = targetHeight;

            // Color gradient based on height
            var color = GetColorForValue(normalizedValue);
            _colorAnimation.To = color;

            _animationStoryboard.Begin();
        }

        private Color GetColorForValue(double normalizedValue)
        {
            // Create a gradient from blue (low) to red (high)
            if (normalizedValue < 0.5)
            {
                // Blue to green
                var factor = normalizedValue * 2;
                return Color.FromArgb(255,
                    (byte)(0 * (1 - factor) + 255 * factor),
                    (byte)(100 * (1 - factor) + 255 * factor),
                    (byte)(255 * (1 - factor) + 0 * factor));
            }
            else
            {
                // Green to red
                var factor = (normalizedValue - 0.5) * 2;
                return Color.FromArgb(255,
                    (byte)(255),
                    (byte)(255 * (1 - factor) + 71 * factor),
                    (byte)(0 * (1 - factor) + 87 * factor));
            }
        }
    }
}