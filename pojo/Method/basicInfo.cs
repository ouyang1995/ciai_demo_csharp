namespace Tecan200pro.pojo.Method
{
    public class basicInfo
    {
        //设备名 如洗板机
        public string equipmentName { get; set; }

        //设备名英文
        public string equipmentNameEN { get; set; }
        //设备型号 如Spark
        public string equipmentModel { get; set; }
        //设备制造商
        public string equipmentManufacturer { get; set; }
        //设备控制端作者
        public string author { get; set; }
        //控制端版本如v1.0
        public string version { get; set; }
        //设备类
        public string equipmentClass { get; set; }
        //是否可急停
        public int canE_Stop { get; set; }
        //设备功能资源数
        public int functionalResources { get; set; }
        //做功能是能否移动（兼容性）
        public int runtimeAccessibility { get; set; }
        //该设备是否能同时多个功能（共用性）
        public int parallelizability { get; set; }

        public int equipmentType { get; set; }

        public string equipmentIcon { get; set; }

        public string dataType { get; set; }

        public string dataTypeVersion { get; set; }
        public basicInfo()
        {

        }

        public basicInfo(string equipmentName, string equipmentNameEN, string equipmentModel, string equipmentManufacturer, string author, string version, string equipmentClass, int canE_Stop, int functionalResources, int runtimeAccessibility, int parallelizability, int equipmentType, string equipmentIcon, string dataType, string dataTypeVersion)
        {
            this.equipmentName = equipmentName;
            this.equipmentNameEN = equipmentNameEN;
            this.equipmentModel = equipmentModel;
            this.equipmentManufacturer = equipmentManufacturer;
            this.author = author;
            this.version = version;
            this.equipmentClass = equipmentClass;
            this.canE_Stop = canE_Stop;
            this.functionalResources = functionalResources;
            this.runtimeAccessibility = runtimeAccessibility;
            this.parallelizability = parallelizability;
            this.equipmentType = equipmentType;
            this.equipmentIcon = equipmentIcon;
            this.dataType = dataType;
            this.dataTypeVersion = dataTypeVersion;
        }
    }
}