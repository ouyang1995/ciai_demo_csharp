using System.Collections.Generic;

namespace Tecan200pro.pojo.Method
{
    public class advancedInfo
    {
        public List<equipmentFunction> equipmentFunctions { set; get; }
        public List<equipmentGetInfo> equipmentGetInfos { set; get; }
        public List<equipmentSetInfo> equipmentSetInfos { set; get; }
        public List<equipmentNest> equipmentNests { set; get; }
        public List<equipmentOperation> equipmentOperations { set; get; }
        public equipmentEnterAndExit equipmentEnterAndExit { set; get; }


        public advancedInfo()
        {

        }

        public advancedInfo(List<equipmentFunction> equipmentFunctions, List<equipmentGetInfo> equipmentGetters, List<equipmentSetInfo> equipmentSetters, List<equipmentNest> equipmentPositions, List<equipmentOperation> equipmentDebugs, equipmentEnterAndExit equipmentInAndOut)
        {
            this.equipmentFunctions = equipmentFunctions;
            this.equipmentGetInfos = equipmentGetters;
            this.equipmentSetInfos = equipmentSetters;
            this.equipmentNests = equipmentPositions;
            this.equipmentOperations = equipmentDebugs;
            this.equipmentEnterAndExit = equipmentInAndOut;
        }
    }
}