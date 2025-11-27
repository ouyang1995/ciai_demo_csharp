namespace TecanBio200Pro.pojo
{
    public class AbsorbanceSetting
    {
        public int wavelength { get; set; }
        public int flashes { get; set; }

        public int settle_time { get; set; }
        //是否多次测量 1是 0否

        public string is_multiple_read { get; set; }

        public MultipleSetting multiple_setting { get; set; }

        public AbsorbanceSetting(int wavelength, int flashes, int settle_time, string is_multiple_read, MultipleSetting multiple_setting)
        {
            this.wavelength = wavelength;
            this.flashes = flashes;
            this.settle_time = settle_time;
            this.is_multiple_read = is_multiple_read;
            this.multiple_setting = multiple_setting;
        }

        public AbsorbanceSetting()
        {
        }
    }
}