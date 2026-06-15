using System;

namespace GraphApp
{
    public class GraphData
    {
        public int Id { get; set; }
        public string FunctionType { get; set; } = string.Empty;
        public double Coefficient { get; set; }
        public double XMin { get; set; }
        public double XMax { get; set; }
        public DateTime StartTime { get; set; }
        public string DataPoints { get; set; } = string.Empty;
    }
}