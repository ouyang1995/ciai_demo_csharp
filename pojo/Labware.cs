using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.pojo
{
    public class Labware
    {
        private string materielName;
        private string capacity;
        private int capacityRow;
        private int capacityColumn;
        private string materielClass;

        public string MaterielName { get => materielName; set => materielName = value; }
        public string Capacity { get => capacity; set => capacity = value; }
        public int CapacityRow { get => capacityRow; set => capacityRow = value; }
        public int CapacityColumn { get => capacityColumn; set => capacityColumn = value; }
        public string MaterielClass { get => materielClass; set => materielClass = value; }

        public Labware(string materielName, string capacity, int capacityRow, int capacityColumn, string materielClass)
        {
            this.materielName = materielName;
            this.capacity = capacity;
            this.capacityRow = capacityRow;
            this.capacityColumn = capacityColumn;
            this.materielClass = materielClass;
        }


        public Labware()
        {
        }
    }
}
