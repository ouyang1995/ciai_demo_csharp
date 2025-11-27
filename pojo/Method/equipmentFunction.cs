namespace Tecan200pro.pojo.Method
{
    public class equipmentFunction
    {
        //方法名 如:wash,shaker
        public string functionName { get; set; }
        //功能表单简介中文名 如测量，震动
        public string functionTitleCN { get; set; }
        //功能表单简介英文名
        public string functionTitleEN { get; set; }
        //设备描述
        public string functionDescription { get; set; }
        //功能执行系统缺省时间 单位s
        public string functionDefaultPeriod { get; set; }
        //功能表单分类 中文名
        public string functionCategoryCN { get; set; }
        //功能表单分类 英文名
        public string functionCategoryEN { get; set; }
        //动态表单json结构 其中包含参数
        public string functionFormJsonStructure { get; set; }
        //图像黑Base64编码(png)
        public string iconBlack { get; set; }
        //图像白Base64编码(png)
        public string iconWhite { get; set; }
        public equipmentFunction()
        {

        }

        public equipmentFunction(string functionName, string functionTitleCN, string functionTitleEN, string functionDescription, string functionDefaultPeriod, string functionCategoryCN, string functionCategoryEN, string functionFormJsonStructure, string iconBlack, string iconWhite)
        {
            this.functionName = functionName;
            this.functionTitleCN = functionTitleCN;
            this.functionTitleEN = functionTitleEN;
            this.functionDescription = functionDescription;
            this.functionDefaultPeriod = functionDefaultPeriod;
            this.functionCategoryCN = functionCategoryCN;
            this.functionCategoryEN = functionCategoryEN;
            this.functionFormJsonStructure = functionFormJsonStructure;
            this.iconBlack = iconBlack;
            this.iconWhite = iconWhite;
        }
    }
}