using System.Globalization;

namespace Logistica.Helper.Grafico
{
    public class ObjColor : ICloneable, IEquatable<ObjColor>
    {
        private static readonly Dictionary<byte, byte[]> rgbIndex = new Dictionary<byte, byte[]>() {
            {1,new byte[]{255,0,0} },
            {2,new byte[]{255,255,0} },
            {3,new byte[]{0,255,0} },
            {4,new byte[]{0,255,255} },
            {5,new byte[]{0,0,255} },
            {6,new byte[]{255,0, 255} },
            {7,new byte[]{255, 255, 255} },
            {8,new byte[]{128, 128, 128 } },
            {9,new byte[]{192, 192, 192 } },
            {10,new byte[]{255, 0, 0} },
            {11,new byte[]{255, 127, 127 } },
            {12,new byte[]{165, 0, 0} },
            {13,new byte[]{165, 82, 82 } },
            {14,new byte[]{127, 0, 0} },
            {15,new byte[]{127, 63, 63} },
            {16,new byte[]{76, 0, 0} },
            {17,new byte[]{76, 38, 38} },
            {18,new byte[]{38, 0, 0} },
            {19,new byte[]{38, 19, 19} },
            {20,new byte[]{255, 63, 0} },
            {21,new byte[]{255, 159, 127} },
            {22,new byte[]{165, 41, 82} },
            {23,new byte[]{165, 103, 82} },
            {24,new byte[]{127, 31, 0} },
            {25,new byte[]{127, 79, 63} },
            {26,new byte[]{76, 19, 0} },
            {27,new byte[]{76, 47, 38} },
            {28,new byte[]{38, 9, 0} },


            {241,new byte[]{255, 127, 159 } },

            {243,new byte[]{165, 82, 103 } },
            {244,new byte[]{127, 0, 31 } },
            {245,new byte[]{127, 63, 79 } },
            {246,new byte[]{76, 0, 19 } },
            {247,new byte[]{76, 38, 47 } },
            {248,new byte[]{30, 0, 9 } },
            {249,new byte[]{88, 19, 23 } },
            {250,new byte[]{0, 0, 0 } },
            {251,new byte[]{101, 101, 101 } },
            {252,new byte[]{102, 102, 102 } },
            {253,new byte[]{153, 153, 153} },
            {254,new byte[]{204, 204, 204} },
            {255,new byte[]{255, 255, 255} },

        };

        private short index;
        private byte r;
        private byte g;
        private byte b;


        public ObjColor() : this(7) { }

        public ObjColor(Color color) : this(color.R, color.G, color.B) { }


        public ObjColor(byte r, byte g, byte b)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.index = RgbToColor(this.r, this.g, this.b);
        }

        public static ObjColor ByLayer
        {
            get
            {
                return new ObjColor { index = 256 };
            }
        }

        public static ObjColor ByBlock
        {
            get
            {
                return new ObjColor { index = 0 };
            }
        }

        public static ObjColor Red
        {
            get
            {
                return new ObjColor(1);
            }
        }
        public static ObjColor Yellow
        {
            get
            {
                return new ObjColor(2);
            }
        }
        public static ObjColor Green
        {
            get
            {
                return new ObjColor(3);
            }
        }

        public static ObjColor Cyan
        {
            get
            {
                return new ObjColor(4);
            }
        }
        public static ObjColor Blue
        {
            get
            {
                return new ObjColor(5);
            }
        }
        public static ObjColor Magenta
        {
            get
            {
                return new ObjColor(6);
            }
        }

        public static ObjColor Default
        {
            get
            {
                return new ObjColor(7);
            }
        }

        public static ObjColor DarkGray
        {
            get
            {
                return new ObjColor(8);
            }
        }

        public static ObjColor LightGray
        {
            get
            {
                return new ObjColor(9);
            }
        }

        public short Index
        {
            get { return index; }
            set
            {
                this.index = value;
                byte[] rgb = rgbIndex[(byte)this.index];
                this.r = rgb[0];
                this.g = rgb[1];
                this.b = rgb[2];
            }
        }

        public byte R
        {
            get { return this.r; }
        }

        public byte G
        {
            get { return this.g; }
        }

        public byte B
        {
            get { return this.b; }
        }


        public bool IsByLayer
        {
            get { return this.index == 256; }
        }

        public bool IsByBlock
        {
            get { return this.index == 0; }
        }


        public ObjColor(short index)
        {
            if (index <= 0 || index >= 256)
                throw new ArgumentOutOfRangeException(nameof(index), "Accepted");
            byte[] rgb = rgbIndex[(byte)index];
            this.r = rgb[0];
            this.g = rgb[1];
            this.b = rgb[2];
            this.index = index;
        }

        private short RgbToColor(byte r, byte g, byte b)
        {
            int preDist = Int32.MaxValue;
            byte index = 0;
            foreach (byte key in rgbIndex.Keys)
            {
                byte[] color = rgbIndex[key];
                int red = r - color[0];
                int green = g - color[1];
                int blue = b - color[2];
                int dist = red * red + green * green + blue * blue;

                if (dist == 0)
                {
                    return key;
                }

                if (dist < preDist)
                {
                    preDist = dist;
                    index = key;
                }
            }
            return index;
        }

        public Color ToColor()
        {
            if (this.index < 1 || this.index > 255)
            {
                return Color.White;
            }
            if (this.r == 255 && this.g == 255 && this.b == 255)
            {
                return Color.White;
            }
            else
            {
                return Color.FromArgb(this.r, this.g, this.b);
            }
        }


        public void FromColor(Color color)
        {
            this.r = color.R;
            this.g = color.G;
            this.b = color.B;
            this.index = RgbToColor(this.r, this.g, this.b);
        }

        public static ObjColor FromIndex(short index)
        {
            if (index < 0 || index > 256)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            if (index == 0)
            {
                return ByBlock;
            }

            if (index == 255)
            {
                return ByLayer;
            }
            return new ObjColor(index);
        }


        public override string ToString()
        {
            string[] color_name = { "Red", "Yellow", "Green", "Cyan", "Blue", "Magenta", "Default", "DarkGray", "LigthGray" };

            if (this.index == 0)
            {
                return "ByBlock";
            }
            if (this.index > 0 && this.index < 10)
            {
                return color_name[this.index - 1];
            }
            if (this.index == 256)
            {
                return "ByLayer";
            }

            return this.index.ToString(CultureInfo.CurrentUICulture);
        }


        public object Clone()
        {
            return new ObjColor
            {
                r = this.r,
                g = this.g,
                b = this.b
            };
        }

        public bool Equals(ObjColor other)
        {
            if (other == null)
            {
                return false;
            }
            return (other.r == this.r && other.g == this.g && other.b == this.b);
        }



    }
}

