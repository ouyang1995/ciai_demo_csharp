using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.pojo
{
    public class generalPlateData
    {

        private string method;
        private DateTime time;
        private string plate_model;
        private string plate_type;
        private int[] plate_size;
        private int[,] range;
        private double[,] value;

        public generalPlateData(string method, DateTime time, string plate_model, string plate_type, int[] plate_size, int[,] range, double[,] value)
        {
            this.Method = method;
            this.Time = time;
            this.Plate_model = plate_model;
            this.Plate_type = plate_type;
            this.Plate_size = plate_size;
            this.Range = range;
            this.Value = value;
        }

        public string Method { get => method; set => method = value; }
        public DateTime Time { get => time; set => time = value; }
        public string Plate_model { get => plate_model; set => plate_model = value; }
        public string Plate_type { get => plate_type; set => plate_type = value; }
        public int[] Plate_size { get => plate_size; set => plate_size = value; }
        public int[,] Range { get => range; set => range = value; }
        public double[,] Value { get => value; set => this.value = value; }
    }
}
