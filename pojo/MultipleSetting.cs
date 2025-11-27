namespace TecanBio200Pro.pojo
{
    public class MultipleSetting
    {
        //测量类型 挺多的 注意分辨 
        public string read_type { get; set; }
        //测量孔数规格 挺多的 注意分辨 
        public string size { get; set; }
        //各孔位边缘值
        public int border { get; set; }

        public MultipleSetting(string read_type, string size, int border)
        {
            this.read_type = read_type;
            this.size = size;
            this.border = border;
        }

        public MultipleSetting()
        {
        }
    }
}