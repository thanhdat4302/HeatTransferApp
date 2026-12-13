namespace HeatTransferApp.Models
{
    public class CalculationParams
    {
        public double H0 { get; set; } = 6.0;
        public double D { get; set; } = 2.3;
        public double TMat { get; set; } = 750;
        public double TGas { get; set; } = 30;
        public double Wz { get; set; } = 0.5;
        public double Cz { get; set; } = 1.32;
        public double Gm { get; set; } = 1.72;
        public double Cm { get; set; } = 1.49;
        public double Av { get; set; } = 2460;
    }

    public class ResultPoint
    {
        public double Height_y { get; set; }
        public double Relative_Y { get; set; }
        public double TempMat { get; set; }
        public double TempGas { get; set; }
        public double Diff { get; set; }
    }
}    