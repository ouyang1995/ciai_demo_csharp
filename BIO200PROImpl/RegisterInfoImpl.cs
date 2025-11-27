using MicroplateWasher.enumValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tecan200pro.pojo.Method;

namespace Tecan200pro.WashtestImpl
{
    class RegisterInfoImpl : RegisterInfoInterface
    {
        public registerInfo GetRegisterInfo()
        {
            registerInfo registerInfo = new registerInfo();

            basicInfo baseData = new basicInfo("酶标仪", "Microplate Reader", "200 Pro E PLEX", "Tecan","刘荣", "1.1.0", "酶标仪", 0,1,0,0,1,IconBase64.EPIcon, "generalDataMatrix", "1.0.0");
            registerInfo.basicInfo = baseData;

            advancedInfo advancedData = new advancedInfo();

            List<equipmentFunction> equipmentFunctions = new List<equipmentFunction>();
            equipmentFunctions.Add(EquipmentFunctionValue.OD);
            equipmentFunctions.Add(EquipmentFunctionValue.Shaking);
            equipmentFunctions.Add(EquipmentFunctionValue.Fluo);

            advancedData.equipmentFunctions = equipmentFunctions;

            List<equipmentGetInfo> equipmentGetters=new List<equipmentGetInfo>();

            advancedData.equipmentGetInfos = equipmentGetters;

            List<equipmentSetInfo> equipmentSetters=new List<equipmentSetInfo>();

            advancedData.equipmentSetInfos = equipmentSetters;

            List<equipmentNest> equipmentPositions=new List<equipmentNest>();
            equipmentPositions.Add(EquipmentNestValue.Position1);
            advancedData.equipmentNests = equipmentPositions;

            List<equipmentOperation> equipmentDebugs=new List<equipmentOperation>();
            equipmentDebugs.Add(EquipmentOperationValue.MovePlateIn);
            equipmentDebugs.Add(EquipmentOperationValue.MovePlateOut);
            equipmentDebugs.Add(EquipmentOperationValue.Shaking);
            equipmentDebugs.Add(EquipmentOperationValue.OD);
            equipmentDebugs.Add(EquipmentOperationValue.Fluo);
            advancedData.equipmentOperations = equipmentDebugs;

            advancedData.equipmentEnterAndExit = EquipmentEnterAndExitValue.EnterAndExit;


            registerInfo.advancedInfo = advancedData;
            return registerInfo;
        }
    }
}
