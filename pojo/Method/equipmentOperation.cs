namespace Tecan200pro.pojo.Method
{
    public class equipmentOperation
    {
        //调试方法名 如：wash
        public string operationName { get; set; }
        //调试名称 中文名
        public string operationTitleCN { get; set; }
        //调试名称 英文名
        public string operationTitleEN { get; set; }
        //调试描述
        public string operationDescription { get; set; }
        //调试动态表单json 其中包含参数
        public string operationFormJsonStructure { get; set; }

        public equipmentOperation()
        {
         
        }

        public equipmentOperation(string operationName, string operationTitleCN, string operationTitleEN, string operationDescription, string operationFormJsonStructure)
        {
            this.operationName = operationName;
            this.operationTitleCN = operationTitleCN;
            this.operationTitleEN = operationTitleEN;
            this.operationDescription = operationDescription;
            this.operationFormJsonStructure = operationFormJsonStructure;
        }
    }
}