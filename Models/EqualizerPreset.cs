using System.Collections.Generic;

namespace Equalizer.Models
{
    public class EqualizerPreset
    {
        public string Name { get; set; }
        public Dictionary<double, double> BandGains { get; set; } = new Dictionary<double, double>();
        
        public EqualizerPreset(string name)
        {
            Name = name;
        }
        
        public static EqualizerPreset Flat => new EqualizerPreset("Flat")
        {
            BandGains = {
                { 32, 0 }, { 63, 0 }, { 125, 0 }, { 250, 0 }, { 500, 0 },
                { 1000, 0 }, { 2000, 0 }, { 4000, 0 }, { 8000, 0 }, { 16000, 0 }
            }
        };
        
        public static EqualizerPreset Rock => new EqualizerPreset("Rock")
        {
            BandGains = {
                { 32, 8 }, { 63, 4 }, { 125, -5 }, { 250, -1 }, { 500, 3 },
                { 1000, 9 }, { 2000, 11 }, { 4000, 11 }, { 8000, 9 }, { 16000, 11 }
            }
        };
        
        public static EqualizerPreset Pop => new EqualizerPreset("Pop")
        {
            BandGains = {
                { 32, -1 }, { 63, 4 }, { 125, 7 }, { 250, 8 }, { 500, 5 },
                { 1000, 0 }, { 2000, -2 }, { 4000, -2 }, { 8000, -1 }, { 16000, -1 }
            }
        };
        
        public static EqualizerPreset Classical => new EqualizerPreset("Classical")
        {
            BandGains = {
                { 32, 0 }, { 63, 0 }, { 125, 0 }, { 250, 0 }, { 500, 0 },
                { 1000, 0 }, { 2000, -7 }, { 4000, -7 }, { 8000, -7 }, { 16000, -10 }
            }
        };
        
        public static EqualizerPreset Bass => new EqualizerPreset("Bass")
        {
            BandGains = {
                { 32, 8 }, { 63, 6 }, { 125, 5 }, { 250, 3 }, { 500, 1 },
                { 1000, 0 }, { 2000, 0 }, { 4000, 0 }, { 8000, 0 }, { 16000, 0 }
            }
        };
        
        public static EqualizerPreset Treble => new EqualizerPreset("Treble")
        {
            BandGains = {
                { 32, 0 }, { 63, 0 }, { 125, 0 }, { 250, 0 }, { 500, 0 },
                { 1000, 1 }, { 2000, 3 }, { 4000, 5 }, { 8000, 6 }, { 16000, 8 }
            }
        };
        
        public static List<EqualizerPreset> GetAllPresets()
        {
            return new List<EqualizerPreset>
            {
                Flat, Rock, Pop, Classical, Bass, Treble
            };
        }
    }
}