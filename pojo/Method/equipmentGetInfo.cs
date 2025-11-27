namespace Tecan200pro.pojo.Method
{
    public class equipmentGetInfo
    {
        //设备状态名
        public string getName { get; set; }
        //状态标题 中文名
        public string getTitleCN { get; set; }
        //状态标题 英文名
        public string getTitleEN { get; set; }
        //状态类型 如boolean，string
        public string getType { get; set; }
        //状态单位如 %,mm,cm等，可为null
        public string getUnit { get; set; }
        //状态描述
        public string getDescription { get; set; }

        public equipmentGetInfo()
        {

        }

        public equipmentGetInfo(string getName, string getTitleCN, string getTitleEN, string getType, string getUnit, string getDescription)
        {
            this.getName = getName;
            this.getTitleCN = getTitleCN;
            this.getTitleEN = getTitleEN;
            this.getType = getType;
            this.getUnit = getUnit;
            this.getDescription = getDescription;
        }
    }
}