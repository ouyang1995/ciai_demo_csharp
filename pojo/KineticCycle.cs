namespace TecanBio200Pro.pojo
{
    public class KineticCycle
    {
        //1 循环 0持续时间
        public string kinetic_cycle_type { get; set; }
        public int cycle { get; set; }

        public int duration { get; set; }

        public KineticCycle(string kinetic_cycle_type, int cycle, int duration)
        {
            this.kinetic_cycle_type = kinetic_cycle_type;
            this.cycle = cycle;
            this.duration = duration;
        }

        public KineticCycle()
        {
        }
    }
}