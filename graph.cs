using System;
using System.IO;
using System.Buffers.Binary;

namespace caisharpstats
{
    public class Graph
	{
        public byte[] PixelBuffer {get; set;}
        public int Width {get; set;}
        public int Height {get; set;}
        public byte[] Header {get; set;}
        public string Filepath {get; set;}
		public Graph(string filepath, int width, int height)
		{
            PixelBuffer = new byte[width * height * 4];
            Width = width;
            Height = height;
            Filepath = filepath;
            
			byte[] bfType = 			[0x42, 0x4D];
			byte[] bfSize = 			new byte[4];
			byte[] bfReserved = 		[0x00, 0x00, 0x00, 0x00];
			byte[] bfOffBits =  		[0x36, 0x00, 0x00, 0x00];
            byte[] biSize = 			[0x28, 0x00, 0x00, 0x00];
			byte[] biWidth = 			new byte[4];
			byte[] biHeight = 			new byte[4];
			byte[] biPlanes = 			[0x01, 0x00];
			byte[] biBitCount = 		[0x18, 0x00];
            byte[] biCompression = 		[0x00, 0x00, 0x00, 0x00];
			byte[] biSizeImage = 		[0x10, 0x00, 0x00, 0x00];
			byte[] biXPelsPerMeter = 	[0x13, 0x0B, 0x00, 0x00];
			byte[] biYPelsPerMeter = 	[0x13, 0x0B, 0x00, 0x00];				
            byte[] biClrUsed = 			[0x00, 0x00, 0x00, 0x00];
			byte[] biClrImportant = 	[0x00, 0x00, 0x00, 0x00];
				
			BinaryPrimitives.WriteInt32LittleEndian(bfSize, 54 + (height * width * 3));
            BinaryPrimitives.WriteInt32LittleEndian(biWidth, width);
            BinaryPrimitives.WriteInt32LittleEndian(biHeight, height);
				
			Header = [..bfType, ..bfSize, ..bfReserved, ..bfOffBits,
					  ..biSize, ..biWidth, ..biHeight, ..biPlanes,
					  ..biBitCount, ..biCompression, ..biSizeImage,
                      ..biXPelsPerMeter, ..biYPelsPerMeter,
					  ..biClrUsed, ..biClrImportant
			];
                
            byte[] toDraw = [0xFF, 0xFF, 0xFF];
            for (int index = 0; index < width * height; index++)
            {
                Array.Copy(toDraw, 0, PixelBuffer, index * 3, 3);
            }
		}
        public void Draw()
        {
            using (FileStream Image = File.Create(Filepath))
            {
                ReadOnlySpan<byte> pixels = PixelBuffer;
                Image.Write(Header, 0, Header.Length);
                Image.Write(pixels);
            }
        }
        public void SetPixel(int x, int y, Color c)
        {
            try
            {
                PixelBuffer[PixelIndex(x, y)] = c.b;
                PixelBuffer[PixelIndex(x, y) + 1] = c.g;
                PixelBuffer[PixelIndex(x, y) + 2] = c.r;
            }
            catch (IndexOutOfRangeException) {}
        }
        private double distance(int x1, int y1, int x2, int y2)
        {
            return Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
        }
        public void Line(Design detail, int x1, int y1, int x2, int y2)
        {
            bool vertical = (x2 == x1);
            double m = 0;
            if (!vertical)
            {
                m = (y2 - y1) / (x2 - x1);
            }
            double eq(int tx)
            {
                return (m * (tx - x1)) + y1;
            }
            int px = x1;
            int py = y1;
            int thickness = detail.strokeSize;
            void drawPoints(int ppx, int ppy)
            {
                for (int tx = -thickness + 1; tx <= thickness - 1; tx++)
                {
                    for (int ty = -thickness + 1; ty <= thickness - 1; ty++)
                    {
                        if (distance(0, 0, tx, ty) < (thickness + 0.5))
                        {
                            SetPixel(ppx + tx, ppy + ty, detail.strokeColor);
                        }
                    }
                }
            }
            if (vertical)
            {
                while (py < y2)
                {
                    drawPoints(px, py);
                    py++;
                }
            }
            while (px < x2)
            {
                drawPoints(px, py);
                px++;
                if (m > 0)
                {
                    if (py < eq(px))
                    {
                        py++;
                    }
                }
                else
                {
                    if (py > eq(px))
                    {
                        py--;
                    }
                }
            }
        }
            
        public void Circle(Design detail, int x, int y, int r)
        {
            if (detail.fill)
            {
                Color fc = detail.fillColor;
                for (int tx = x - r; tx <= x + r; tx++)
                {
                    for (int ty = y - r; ty <= y + r; ty++)
                    {
                        if (distance(tx, ty, x, y) < (r - 0.5))
                        {
                            SetPixel(tx, ty, fc);
                        }
                    }
                }
            }
            if (detail.stroke)
            {
                Color c = detail.strokeColor;
                int thickness = detail.strokeSize;
                void drawPoints(int Px, int Py)
                {
                    SetPixel(Px, Py, c);
                    SetPixel(Py, Px, c);
                    SetPixel(Px, 2 * y - Py, c);
                    SetPixel(Py, 2 * x - Px, c);
                    SetPixel(2 * x - Px, Py, c);
                    SetPixel(2 * y - Py, Px, c);
                    SetPixel(2 * x - Px, 2 * y - Py, c);
                    SetPixel(2 * y - Py, 2 * x - Px, c);
                }
                int px = x;
                int py = y + r;
                while (px - x < (r * Math.Sqrt(2) / 2))
                {
                    for (int tx = -thickness + 1; tx <= thickness - 1; tx++)
                    {
                        for (int ty = -thickness + 1; ty <= thickness - 1; ty++)
                        {
                            if (distance(0, 0, tx, ty) < (thickness + 0.5))
                            {
                                drawPoints(px + tx, py + ty);
                            }
                        }
                    }
                    px++;
                    if (distance(x, y, px, py) > r)
                    {
                        py--;
                    }
                }
            }
        }
        public int PixelIndex(int x, int y)
        {
            return 3 * (x + (y * Width));
        }
	}
}
