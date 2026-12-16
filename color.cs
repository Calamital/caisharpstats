using System;
using System.IO;
using System.Buffers.Binary;

namespace caisharpstats
{
    public class Color 
    {
        public byte r;
        public byte g;
        public byte b;
        public Color(byte _r, byte _g, byte _b)
        {
            r = _r;
            g = _g;
            b = _b;
        }
        public Color(int color)
        {
            r = (byte)(color >> 16);
            g = (byte)((color - (r << 16)) >> 8);
            b = (byte)(color - (r << 16) - (g << 8));
        }
    }
}
