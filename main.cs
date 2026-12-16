using System;
using System.IO;
using System.Buffers.Binary;

namespace caisharpstats
{
	public class main
	{
		public static void Main()
		{
            Grapher grapher = new Grapher("./graph.bmp", 1000, 1000);
            long startTime = DateTime.Now.Ticks;
            Design lineDetail = new()
            {
                stroke = true,
                strokeSize = 2,
                strokeColor = new Color(0x000000),
                fill = false
            };
            Design circleDetail = new()
            {
                stroke = true,
                strokeSize = 2,
                strokeColor = new Color(0x000000),
                fill = true,
                fillColor = new Color(0x00FF00)
            };
            grapher.Chart.Line(lineDetail, 50, 50, 50, 950);
            grapher.Chart.Line(lineDetail, 50, 50, 950, 50);
            grapher.Chart.Circle(circleDetail, 550, 550, 200);
            Console.WriteLine("Complete! dt=" + ((DateTime.Now.Ticks - startTime) / 10000) + "ms");
            grapher.Plot();
		}
	}
}
