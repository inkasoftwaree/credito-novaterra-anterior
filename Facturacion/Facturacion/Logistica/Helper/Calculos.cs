namespace Logistica.Helper
{
    public static class Calculos
    {
        public static decimal PqITF(decimal? pqITF)
        {
            return (pqITF ?? 0) / 100;
        }
        public static decimal PqInteresAnual(decimal? pqInteresAnual)
        {
            return (pqInteresAnual ?? 0) / 100;
        }

        public static decimal PqInteresMensual(decimal? pqInteresAnualDecimal)
        {
            //double x = (double) (1 + PqInteresAnual(pqInteresAnual));
            double y = 1.00d / 12.00d;
            return (decimal)Math.Pow((double)(1 + (pqInteresAnualDecimal ?? 0)), y) - 1;

            //c.PqInteresAnual = c.PqInteresAnual / 100;
            //c.PqInteresMensual = (decimal?)Math.Pow((double)(1 + c.PqInteresAnual), 1.00d / 12.00d) - 1;

        }

        //public static PlanoModel? GetPlano(PlanoModel plano)
        //{

        //    if (!(plano.NuLine1 > 0 && plano.NuLine2 > 0 && plano.NuLine3 > 0 && plano.NuLine4 > 0)) return null;

        //    float line1 = plano.NuLine1;
        //    float line2 = plano.NuLine2;
        //    float line3 = plano.NuLine3;
        //    float line4 = plano.NuLine4;

        //    float x0 = plano.X0;
        //    float y0 = plano.Y0;

        //    float x1 = x0 + line1;
        //    float y1 = y0 + 0;

        //    float x2 = x1 + 0;
        //    float y2 = y1 + line2;

        //    float x3 = x2 + line3 * -1;
        //    float y3 = y2 + 0;



        //    float x4 = x3 + 0;
        //    float y4 = y3 + line4 * -1;


        //    plano.PointLst = new PointF[] {
        //            new(x0 , y0),
        //            new(x1, y1),
        //            new(x2 , y2),
        //            new(x3 , y3),
        //            new(x4 , y4)
        //        };

        //    plano.TypePointLst = new byte[] { 0, 1, 1, 1, 1 };

        //    plano.TypeLineLst = new int[] {
        //                   plano.CoTypeLine1,
        //                   plano.CoTypeLine2,
        //                   plano.CoTypeLine3,
        //                   plano.CoTypeLine4
        //        };

        //    plano.ExtentLineLst = new float[] { line1, line2, line3, line4 };

        //    return plano;
        //}

        //public static PlanoModel? GetPlanoCalculo(PlanoModel plano)
        //{
        //    if (plano == null) return null;

        //    PointF[]  pointFs = plano.PointLst;

        //    //Area
        //    float XY = 0; float YX = 0; int length = pointFs.Length;
        //    for (int i = 0; i < length -1; i++)
        //    {
        //        XY = XY + pointFs[i].X * pointFs[i + 1].Y;
        //        YX = YX + pointFs[i].Y * pointFs[i + 1].X;
        //    }

        //    plano.NuArea = Math.Abs((XY - YX) / 2);

        //    //Perimetro           
        //    plano.ExtentLineLst = new float[length-1];
        //    plano.ExtentLineLst[0] = 0;
        //    for (int i = 0; i < length - 1; i++)
        //    {                
        //        double lenX = Math.Pow(pointFs[i + 1].X - pointFs[i].X,2);
        //        double lenY = Math.Pow(pointFs[i + 1].Y - pointFs[i].Y, 2);
        //        double res = Math.Sqrt(lenX + lenY);
        //        plano.ExtentLineLst[i + 1] = (float) res;
        //    }

        //    plano.NuPerimeter = 0;
        //    foreach (float n in plano.ExtentLineLst)
        //    {
        //        plano.NuPerimeter = plano.NuPerimeter + n;
        //    }


        //    //if (!(plano.NuLine1 > 0 && plano.NuLine2 > 0 && plano.NuLine3 > 0 && plano.NuLine4 > 0)) return null;

        //    float x0 = plano.PointLst[0].X;
        //    float y0 = plano.PointLst[0].Y;

        //    float x1 = plano.PointLst[1].X;
        //    float y1 = plano.PointLst[1].Y;

        //    float x2 = plano.PointLst[2].X;
        //    float y2 = plano.PointLst[2].Y;

        //    float x3 = plano.PointLst[3].X;
        //    float y3 = plano.PointLst[3].Y;

        //    float x4 = plano.PointLst[4].X;
        //    float y4 = plano.PointLst[4].Y;


        //    float line1 = plano.ExtentLineLst[0];
        //    float line2 = plano.ExtentLineLst[1];
        //    float line3 = plano.ExtentLineLst[2];
        //    float line4 = plano.ExtentLineLst[3];


        //    float XYs = (x0 * y1) + (x1 * y2) + (x2 * y3) + (Math.Abs(x3) * Math.Abs(y4));
        //    float YXs = (y0 * x1) + (y1 * x2) + (y2 * Math.Abs(x3)) + (y3 * Math.Abs(x4));

        //    plano.NuArea = Math.Abs((XYs - YXs) / 2);

        //    plano.NuPerimeter = line1 + line2 + line3 + line4;

        //    plano.NuLine1 = line1;
        //    plano.NuLine2 = line2;
        //    plano.NuLine3 = line3;
        //    plano.NuLine4 = line4;


        //    return plano;

        //}
    }
}
