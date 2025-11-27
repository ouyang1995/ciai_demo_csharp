namespace TecanBio200Pro.pojo
{
    public class ShakingSetting
    {
        public int shaking_time { get; set; }
        public string shaking_type { get; set; }

        //需转为float 振幅

        public string amplitude { get; set; }

        public ShakingSetting(int shaking_time, string shaking_type, string amplitude)
        {
            this.shaking_time = shaking_time;
            this.shaking_type = shaking_type;
            this.amplitude = amplitude;
        }

        public ShakingSetting()
        {
        }
    }
}