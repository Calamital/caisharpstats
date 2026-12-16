using System;
using System.IO;
using System.Buffers.Binary;

namespace caisharpstats
{
    public struct Design
    {
        public bool fill {get; set;}
        public Color fillColor {get; set;}
        public bool stroke {get; set;}
        public int strokeSize {get; set;}
        public Color strokeColor {get; set;}
        
    }
    public class Grapher
	{
        public Graph Chart {get; set;}
		public Grapher(string filepath, int width, int height)
		{
			Chart = new Graph(filepath, width, height);
		}
        public void Plot()
        {
            Chart.Draw();
        }
	}
}
