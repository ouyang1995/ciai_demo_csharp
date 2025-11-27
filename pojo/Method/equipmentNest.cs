using System;

namespace Tecan200pro.pojo.Method
{
    public class equipmentNest
    {
        //位置名
        public string nestName { get; set; }
        //支持的物料类型 如MP96,MP384,DW96,DW0
        public string labwareType { get; set; }
        //可使用姿态（0、90、180、270，逗号相隔）
        public string nestPostures { get; set; }
        //物料进去后是否调用设备方法(in(1,1))
        public string postEnterMethod { get; set; }
        //物料进入前是否调用设备方法(in(1,1))
        public string preEnterMethod { get; set; }
        //物料出来后是否调用设备方法(out(1,1))
        public string postExitMethod { get; set; }
        //物料出来前是否调用设备方法(out(1,1))
        public string preExitMethod { get; set; }
        //是否对外开放（0代表设备独自管理的位置、1代表设备与机械臂共同管理的位置）
        public int nestAccessibility { get; set; }
        //位置描述
        public string nestDescription { get; set; }
        //高度限制
        public float nestHeight { get; set; }
        //坐标（例如：A-1）
        public string nestCoordinate { get; set; }
        //列序号
        public int nestColumnOrder { get; set; }
        //列坐标
        public Nullable<int> nestColumnCo { get; set; }
        //层坐标
        public Nullable<int> nestLayerCo { get; set; }
        //限定物料类型:1-是;0-否
        public int typeOnly { get; set; }
        // 位置是否是最终目的地 0,1
        public int nestIsDestination { get; set; }
        // 用于移动到该位置的过渡位置
        public String transitionNest { get; set; }
        public equipmentNest()
        {
        }

        public equipmentNest(string nestName, string labwareType, string nestPostures, string postEnterMethod, string preEnterMethod, string postExitMethod, string preExitMethod, int nestAccessibility, string nestDescription, float nestHeight, string nestCoordinate, int nestColumnOrder, int? nestColumnCo, int? nestLayerCo, int typeOnly, int nestIsDestination, string transitionNest)
        {
            this.nestName = nestName;
            this.labwareType = labwareType;
            this.nestPostures = nestPostures;
            this.postEnterMethod = postEnterMethod;
            this.preEnterMethod = preEnterMethod;
            this.postExitMethod = postExitMethod;
            this.preExitMethod = preExitMethod;
            this.nestAccessibility = nestAccessibility;
            this.nestDescription = nestDescription;
            this.nestHeight = nestHeight;
            this.nestCoordinate = nestCoordinate;
            this.nestColumnOrder = nestColumnOrder;
            this.nestColumnCo = nestColumnCo;
            this.nestLayerCo = nestLayerCo;
            this.typeOnly = typeOnly;
            this.nestIsDestination = nestIsDestination;
            this.transitionNest = transitionNest;
        }
    }
}