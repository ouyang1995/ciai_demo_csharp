using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using TecanBio200Pro.pojo;
using TecanBio200Pro.Utils;
using TecanBio200Pro.Utils.XmlRW;

using TecanBio200Pro.XmlObject.Root1;
using Tecan200pro.enumValue;
using Tecan200pro.pojo;
using Tecan200pro.Utils.Http;

namespace Tecan200pro.WashtestImpl
{
    class FunctionImpl : FunctionInterface
    {
        public static NLog.Logger _logger = LogManager.GetCurrentClassLogger();
      
        public void RunMethod(object methodData1)
        {
            FunctionData methodData = (FunctionData)methodData1;
            object measureResult = null;
            methodData.equipmentName = "200_Pro_PlateReader";
            _logger.Info("准备解析对象");
            string a = null;
            if (methodData.functionParam != null)
            {
                a = methodData.functionParam.ToString();
            }
            JavaScriptSerializer js = new JavaScriptSerializer();
            Finish returnData = new Finish();
            FinishKinetic returnDataKinetic = new FinishKinetic();
            try
            {
                if (!Program.isInitSuccess)
                {
                    throw new Exception("设备初始化失败，请重启控制端");
                }
                if (methodData.functionName.Equals(MethodName.bio200pro_optical_obsorption_kinetic))
                {
                    var startTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    _logger.Info("准备执行动力循环吸光测量功能");
                    object SS = js.DeserializeObject(a);
                    Bio200proOpticalObsorptionKinetic bio200ProOpticalObsorptionKinetic = JsonConvert.DeserializeObject<Bio200proOpticalObsorptionKinetic>(methodData.functionParam.ToString());
                    //读取XML模板
                    if (bio200ProOpticalObsorptionKinetic.shaking.Equals("1"))
                    {
                        MethodStrip_AbsorbanceShakingSctrip methodStrip_AbsorbanceShakingSctrip= (MethodStrip_AbsorbanceShakingSctrip)XmlRW.Read("AbShakingScript.xml", typeof(MethodStrip_AbsorbanceShakingSctrip));
                        //处理震动模块、
                        ShakingSetting shakingSetting = bio200ProOpticalObsorptionKinetic.shaking_setting;
                        //震幅
                        methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.shaking.amplitude = Convert.ToString(Convert.ToSingle(shakingSetting.amplitude) * 1000);
                        //震动模式 1 环形 Orbital 0线性 Linear
                        if (shakingSetting.shaking_type.Equals("1"))
                        {
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.shaking.mode = "Orbital";
                        }else if (shakingSetting.shaking_type.Equals("0"))
                        {
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.shaking.mode = "Linear";
                        }
                        else
                        {
                            throw new Exception("设置震动类型错误，无该类型...");
                        }
                        //震动时间 需处理成格式->PT10M1S 
                        int shaking_time = shakingSetting.shaking_time;
                        int shaking_time_min = shaking_time / 60;
                        int shaking_time_sec = shaking_time % 60;
                        if (shaking_time_min == 0)
                        {
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.shaking.time = "PT" + shaking_time_sec + "S";
                        }else if(shaking_time_sec == 0)
                        {
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.shaking.time = "PT" + shaking_time_min + "M";
                        }
                        else
                        {
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.shaking.time = "PT" + shaking_time_min + "M"+shaking_time_sec+"S";
                        }

                        //处理温度模块 1是 0否
                        if (bio200ProOpticalObsorptionKinetic.is_temperature.Equals("1"))
                        {
                            float temperature_value = bio200ProOpticalObsorptionKinetic.temperature_value*10;
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.temperature.temperature = Convert.ToString(temperature_value);
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.temperature.Switch = "ON";

                        }
                        else
                        {
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.temperature.Switch = "OFF";
                        }

                        //动力循环处理 useDuration false为循环 true为持续时间...
                        //1 循环次数 0持续时间
                        string kinetic_cycle_type = bio200ProOpticalObsorptionKinetic.kinetic_cycle.kinetic_cycle_type;
                        if (kinetic_cycle_type.Equals("1"))
                        {
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.useDuration = "false";
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.loops = Convert.ToString(bio200ProOpticalObsorptionKinetic.kinetic_cycle.cycle);

                        }
                        else if (kinetic_cycle_type.Equals("0"))
                        {
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.useDuration = "true";
                            //分钟 需转为格式->PT5H55M
                            int duration_time = bio200ProOpticalObsorptionKinetic.kinetic_cycle.duration;
                            int duration_time_hour = duration_time / 60;
                            int duration_time_min = duration_time % 60;
                            if (duration_time_hour == 0)
                            {
                                methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.duration = "PT" + duration_time_min + "M";
                            }
                            else if (duration_time_min == 0)
                            {
                                methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.duration = "PT" + duration_time_hour + "H";
                            }
                            else
                            {
                                methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.duration = "PT" + duration_time_hour + "H" + duration_time_min + "M";
                            }


                        }
                        else
                        {
                            throw new Exception("动力循环未找到该类型错误....");
                        }

                        //吸光测量模块
                        AbsorbanceSetting absorbanceSetting = bio200ProOpticalObsorptionKinetic.absorbance_setting;
                        //波长 需*10
                        methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.readingLabel.readingFilter.wavelength = Convert.ToString(absorbanceSetting.wavelength * 10);
                        //闪光和稳定时间
                        methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.readingLabel.readingSettings.number = Convert.ToString(absorbanceSetting.flashes);
                        methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.readingLabel.readingTime.readDelay=Convert.ToString(absorbanceSetting.settle_time*1000);
                        //多次测量 1是 0否
                        if (bio200ProOpticalObsorptionKinetic.absorbance_setting.is_multiple_read.Equals("1"))
                        {
                            MultipleSetting multipleSetting = bio200ProOpticalObsorptionKinetic.absorbance_setting.multiple_setting;
                            //多次测量类型
                            string read_type = multipleSetting.read_type;
                            if (read_type.Equals("square"))
                            {
                                methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "Square";
                            }else if (read_type.Equals("square_filled"))
                            {
                                methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "FilledSquare";
                            }
                            else if (read_type.Equals("circle"))
                            {
                                methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "Circle";
                            }
                            else if (read_type.Equals("circle_filled"))
                            {
                                methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "FilledCircle";
                            }
                            else if (read_type.Equals("x_line"))
                            {
                                methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "XLine";
                            }
                            else if (read_type.Equals("y_line"))
                            {
                                methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "YLine";
                            }
                            else if (read_type.Equals("xy_line"))
                            {
                                methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "XYLines";
                            }
                            //边缘
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamEdgeDistance = Convert.ToString(multipleSetting.border);
                            //大小 规格XY_LINE需要特殊处理
                            if (!read_type.Equals("xy_line")) {
                                string size = multipleSetting.size;
                                string use_size= size.Split('X')[0];
                                methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridSize = use_size;
                            }
                            else
                            {
                                string size = multipleSetting.size;
                                string use_size = size.Split('X')[0];
                                if (!use_size.Equals("1") || !use_size.Equals("3") || !use_size.Equals("5") || !use_size.Equals("7") || !use_size.Equals("9") || !use_size.Equals("11") || !use_size.Equals("13") || !use_size.Equals("15"))
                                {
                                    throw new Exception("需要为单数在多次测量使用XYLines时...如1X1 3X3...");
                                }
                                else
                                {
                                    methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridSize = use_size;
                                }
                            }
                        }
                        else if(bio200ProOpticalObsorptionKinetic.absorbance_setting.is_multiple_read.Equals("0"))
                        {
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "Single";
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridSize = "1";
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamEdgeDistance = "auto";
                     
                        }
                        else
                        {
                            throw new Exception("多次测量开启设置失败....");
                        }
                        //运行逻辑
                        //选择孔板 后续看怎么改成修改脚本模式。
                        /*PlateReaderFunctionAndInit.SelectPlate(null, Convert.ToString(methodData.labwareInfo.CapacityColumn * methodData.labwareInfo.CapacityRow), ListToArray.ConvertToArray(bio200ProOpticalObsorptionKinetic.mask));*/
                        if (methodData.labwareInfo.MaterielClass.Equals("MP96_Trans_Flat"))
                        {
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.file = "COS96ft";
                        }
                        else if (methodData.labwareInfo.MaterielClass.Equals("MP384_Trans_Flat"))
                        {
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.file = "COS384ft";
                        }
                        else if (methodData.labwareInfo.MaterielClass.Equals("MP96_Black_Flat"))
                        {
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.file = "COR96fb half area";
                        }
                        else if (methodData.labwareInfo.MaterielClass.Equals("MP96_White_Flat"))
                        {
                            methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.file = "COR96fw half area clear bottom";
                        }
                        else
                        {
                            throw new Exception("未找到对应的该酶标板");
                        }

                        //范围
                        int [,] mask= ListToArray.ConvertToArray(bio200ProOpticalObsorptionKinetic.mask);
                      
                        var row = mask.GetLength(0);
                        var column = mask.GetLength(1);
                        var strList = new List<string>();
                        for (int i = 0; i < row; i++)
                        {
                            var x = a_z.ConvetInt2Char(i);
                            for (int j = 0; j < column; j++)
                            {
                                var t = mask[i, j];
                                if (t == 1)
                                {
                                    var y = j + 1;
                                    strList.Add(x.ToString() + y);
                                }

                            }
                        }
                        methodStrip_AbsorbanceShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.range= string.Join("||", strList.ToArray());

                        //写入xml 
                        string xmlContent= XmlRW.Write(methodStrip_AbsorbanceShakingSctrip, typeof(MethodStrip_AbsorbanceShakingSctrip));
                        string path = "Fill in according to the instructions in your interface document";
                        var endTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");


                        List<ResultData> resultDatas = new List<ResultData>();

                        if (bio200ProOpticalObsorptionKinetic.absorbance_setting.is_multiple_read.Equals("0"))
                        {
                            //单次测量
                            MeasurementResultDataSingle measurementResultDataSingle = (MeasurementResultDataSingle)XmlRW.ReadResult(path, typeof(MeasurementResultDataSingle));
                            for (int i = 0; i < bio200ProOpticalObsorptionKinetic.kinetic_cycle.cycle; i++)
                            {
                                //拿取单次测量结果
                                ResultData resultData = new ResultData();

                                resultData.start_time = startTime;
                                resultData.end_time = endTime;
                                resultData.task_id = methodData.taskId;
                                resultData.user_id = methodData.userId;
                                resultData.equipment_name = methodData.equipmentName;
                                resultData.sample_name = methodData.labwareInfo.MaterielName;
                                int[] plate_size = new int[2];
                                plate_size[0] = methodData.labwareInfo.CapacityRow;
                                plate_size[1] = methodData.labwareInfo.CapacityColumn;
                                resultData.size = plate_size;
                                resultData.temperature = Convert.ToDouble(measurementResultDataSingle.section.datas[i].Temperature);
                                resultData.mask = bio200ProOpticalObsorptionKinetic.mask;
                                for (int j = 0; j < measurementResultDataSingle.section.parameters.parameter.Count; j++)
                                {
                                    if (j == measurementResultDataSingle.section.parameters.parameter.Count - 1)
                                    {
                                        resultData.method = resultData.method + measurementResultDataSingle.section.parameters.parameter[i].Name + ":" + measurementResultDataSingle.section.parameters.parameter[j].Value + measurementResultDataSingle.section.parameters.parameter[j].Unit;
                                    }
                                    else
                                    {
                                        resultData.method = resultData.method + measurementResultDataSingle.section.parameters.parameter[i].Name + ":" + measurementResultDataSingle.section.parameters.parameter[j].Value + measurementResultDataSingle.section.parameters.parameter[j].Unit + ",";
                                    }
                                }
                                //单次测量只用value;
                                List<List<string>> xy = new List<List<string>>();
                                for (int k = 0; k < measurementResultDataSingle.section.datas[i].wells.Count; k++)
                                {
                                    List<string> strings = new List<string>();
                                    string x = a_z.az(measurementResultDataSingle.section.datas[i].wells[k].Pos.Substring(0, 1));
                                    string y = measurementResultDataSingle.section.datas[i].wells[k].Pos.Substring(1, 1);
                                    strings.Add(x);
                                    strings.Add(y);
                                    strings.Add(measurementResultDataSingle.section.datas[i].wells[k].singleMode.Value);
                                    xy.Add(strings);
                                }
                                //初始化value
                                double[,] value = new double[plate_size[0], plate_size[1]];
                                for (int ii = 0; ii < plate_size[0]; ii++)
                                {
                                    for (int kk = 0; kk < plate_size[1]; kk++)
                                    {
                                        value[ii, kk] = 0;
                                    }
                                }
                                //传入数据
                                for (int f = 0; f < xy.Count; f++)
                                {
                                    value[Convert.ToInt32(xy[0]) - 1, Convert.ToInt32(xy[1]) - 1] = Convert.ToDouble(xy[2]);
                                }
                                resultData.value = value;
                                resultDatas.Add(resultData);
                            }

                        }
                        else if (bio200ProOpticalObsorptionKinetic.absorbance_setting.is_multiple_read.Equals("1"))
                        {
                            //多次测量
                            MeasurementResultData measurementResultData = (MeasurementResultData)XmlRW.ReadResult(path, typeof(MeasurementResultData));
                            for (int i = 0; i < bio200ProOpticalObsorptionKinetic.kinetic_cycle.cycle; i++)
                            {
                                //拿取单次测量结果
                                ResultData resultData = new ResultData();

                                resultData.start_time = startTime;
                                resultData.end_time = endTime;
                                resultData.task_id = methodData.taskId;
                                resultData.user_id = methodData.userId;
                                resultData.equipment_name = methodData.equipmentName;
                                resultData.sample_name = methodData.labwareInfo.MaterielName;
                                int[] plate_size = new int[2];
                                plate_size[0] = methodData.labwareInfo.CapacityRow;
                                plate_size[1] = methodData.labwareInfo.CapacityColumn;
                                resultData.size = plate_size;
                                resultData.temperature = Convert.ToDouble(measurementResultData.section.datas[i].Temperature);
                                resultData.mask = bio200ProOpticalObsorptionKinetic.mask;
                                for (int j = 0; j < measurementResultData.section.parameters.parameter.Count; j++)
                                {
                                    if (j == measurementResultData.section.parameters.parameter.Count - 1)
                                    {
                                        resultData.method = resultData.method + measurementResultData.section.parameters.parameter[i].Name + ":" + measurementResultData.section.parameters.parameter[j].Value + measurementResultData.section.parameters.parameter[j].Unit;
                                    }
                                    else
                                    {
                                        resultData.method = resultData.method + measurementResultData.section.parameters.parameter[i].Name + ":" + measurementResultData.section.parameters.parameter[j].Value + measurementResultData.section.parameters.parameter[j].Unit + ",";
                                    }
                                }
                                List<List<string>> xy = new List<List<string>>();
                                for (int k = 0; k < measurementResultData.section.datas[i].wells.Count; k++)
                                {
                                    List<string> strings = new List<string>();
                                    string x = a_z.az(measurementResultData.section.datas[i].wells[k].Pos.Substring(0, 1));
                                    string y = measurementResultData.section.datas[i].wells[k].Pos.Substring(1, 1);
                                    strings.Add(x);
                                    strings.Add(y);
                                    //需要mean和stdev
                                    for(int g=0;g< measurementResultData.section.datas[i].wells[k].multiples.Count; g++)
                                    {
                                        if (measurementResultData.section.datas[i].wells[k].multiples[g].MRW_Position.Equals("Mean")|| measurementResultData.section.datas[i].wells[k].multiples[g].MRW_Position.Equals("StDev"))
                                        {
                                            strings.Add(measurementResultData.section.datas[i].wells[k].multiples[g].Value);
                                        }
                                    }
                                    xy.Add(strings);
                                }
                                //初始化value,std
                                double[,] value = new double[plate_size[0], plate_size[1]];
                                double[,] std = new double[plate_size[0], plate_size[1]];
                                for (int ii = 0; ii < plate_size[0]; ii++)
                                {
                                    for (int kk = 0; kk < plate_size[1]; kk++)
                                    {
                                        value[ii, kk] = 0;
                                        std[ii, kk] = 0;
                                    }
                                }
                                for (int f = 0; f < xy.Count; f++)
                                {
                                    value[Convert.ToInt32(xy[0]) - 1, Convert.ToInt32(xy[1]) - 1] = Convert.ToDouble(xy[2]);
                                    std[Convert.ToInt32(xy[0]) - 1, Convert.ToInt32(xy[1]) - 1] = Convert.ToDouble(xy[3]);
                                }
                                resultData.value = value;
                                resultData.stdev = std;
                                resultDatas.Add(resultData);
                            }
                        }
                        List<result_output_kinetic> result_Outputs = new List<result_output_kinetic>();
                        result_Outputs[0].name = bio200ProOpticalObsorptionKinetic.resultOutput[0];
                        result_Outputs[0].resultData=resultDatas;
                        returnDataKinetic.resultOutput = result_Outputs;
                    }
                    else if (bio200ProOpticalObsorptionKinetic.shaking.Equals("0"))
                    {
                        MethodStrip_AbsorbanceNoShakingSctrip methodStrip_AbsorbanceNoShakingSctrip = (MethodStrip_AbsorbanceNoShakingSctrip)XmlRW.Read("AbNoShakingScript.xml", typeof(MethodStrip_AbsorbanceNoShakingSctrip));
                        //处理温度模块 1是 0否
                        if (bio200ProOpticalObsorptionKinetic.is_temperature.Equals("1"))
                        {
                            float temperature_value = bio200ProOpticalObsorptionKinetic.temperature_value * 10;
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.temperature.temperature = Convert.ToString(temperature_value);
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.temperature.Switch = "ON";

                        }
                        else
                        {
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.temperature.Switch = "OFF";
                        }

                        //动力循环处理 useDuration false为循环 true为持续时间...
                        //1 循环次数 0持续时间
                        string kinetic_cycle_type = bio200ProOpticalObsorptionKinetic.kinetic_cycle.kinetic_cycle_type;
                        if (kinetic_cycle_type.Equals("1"))
                        {
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.useDuration = "false";
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.loops = Convert.ToString(bio200ProOpticalObsorptionKinetic.kinetic_cycle.cycle);

                        }
                        else if (kinetic_cycle_type.Equals("0"))
                        {
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.useDuration = "true";
                            //分钟 需转为格式->PT5H55M
                            int duration_time = bio200ProOpticalObsorptionKinetic.kinetic_cycle.duration;
                            int duration_time_hour = duration_time / 60;
                            int duration_time_min = duration_time % 60;
                            if (duration_time_hour == 0)
                            {
                                methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.duration = "PT" + duration_time_min + "M";
                            }
                            else if (duration_time_min == 0)
                            {
                                methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.duration = "PT" + duration_time_hour + "H";
                            }
                            else
                            {
                                methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.duration = "PT" + duration_time_hour + "H" + duration_time_min + "M";
                            }


                        }
                        else
                        {
                            throw new Exception("动力循环未找到该类型错误....");
                        }

                        //吸光测量模块
                        AbsorbanceSetting absorbanceSetting = bio200ProOpticalObsorptionKinetic.absorbance_setting;
                        //波长 需*10
                        methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.readingLabel.readingFilter.wavelength = Convert.ToString(absorbanceSetting.wavelength * 10);
                        //闪光和稳定时间
                        methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.readingLabel.readingSettings.number = Convert.ToString(absorbanceSetting.flashes);
                        methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.readingLabel.readingTime.readDelay = Convert.ToString(absorbanceSetting.settle_time * 1000);
                        //多次测量 1是 0否
                        if (bio200ProOpticalObsorptionKinetic.absorbance_setting.is_multiple_read.Equals("1"))
                        {
                            MultipleSetting multipleSetting = bio200ProOpticalObsorptionKinetic.absorbance_setting.multiple_setting;
                            //多次测量类型
                            string read_type = multipleSetting.read_type;
                            if (read_type.Equals("square"))
                            {
                                methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "Square";
                            }
                            else if (read_type.Equals("square_filled"))
                            {
                                methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "FilledSquare";
                            }
                            else if (read_type.Equals("circle"))
                            {
                                methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "Circle";
                            }
                            else if (read_type.Equals("circle_filled"))
                            {
                                methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "FilledCircle";
                            }
                            else if (read_type.Equals("x_line"))
                            {
                                methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "XLine";
                            }
                            else if (read_type.Equals("y_line"))
                            {
                                methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "YLine";
                            }
                            else if (read_type.Equals("xy_line"))
                            {
                                methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "XYLines";
                            }
                            //边缘
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamEdgeDistance = Convert.ToString(multipleSetting.border);
                            //大小 规格XY_LINE需要特殊处理
                            if (!read_type.Equals("xy_line"))
                            {
                                string size = multipleSetting.size;
                                string use_size = size.Split('X')[0];
                                methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridSize = use_size;
                            }
                            else
                            {
                                string size = multipleSetting.size;
                                string use_size = size.Split('X')[0];
                                if (!use_size.Equals("1") || !use_size.Equals("3") || !use_size.Equals("5") || !use_size.Equals("7") || !use_size.Equals("9") || !use_size.Equals("11") || !use_size.Equals("13") || !use_size.Equals("15"))
                                {
                                    throw new Exception("需要为单数在多次测量使用XYLines时...如1X1 3X3...");
                                }
                                else
                                {
                                    methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridSize = use_size;
                                }
                            }
                        }
                        else if (bio200ProOpticalObsorptionKinetic.absorbance_setting.is_multiple_read.Equals("0"))
                        {
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridType = "Single";
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamGridSize = "1";
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.measurementAbsorbance.measurementKinetic.well.measurementReading.beamEdgeDistance = "auto";

                        }
                        else
                        {
                            throw new Exception("多次测量开启设置失败....");
                        }
                        //运行逻辑
                        //选择孔板 后续看怎么改成修改脚本模式。
                        /*PlateReaderFunctionAndInit.SelectPlate(null, Convert.ToString(methodData.labwareInfo.CapacityColumn * methodData.labwareInfo.CapacityRow), ListToArray.ConvertToArray(bio200ProOpticalObsorptionKinetic.mask));*/
                        if (methodData.labwareInfo.MaterielClass.Equals("MP96_Trans_Flat"))
                        {
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.file = "COS96ft";
                        }
                        else if (methodData.labwareInfo.MaterielClass.Equals("MP384_Trans_Flat"))
                        {
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.file = "COS384ft";
                        }
                        else if (methodData.labwareInfo.MaterielClass.Equals("MP96_Black_Flat"))
                        {
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.file = "COR96fb half area";
                        }
                        else if (methodData.labwareInfo.MaterielClass.Equals("MP96_White_Flat"))
                        {
                            methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.file = "COR96fw half area clear bottom";
                        }
                        else
                        {
                            throw new Exception("未找到对应的该酶标板");
                        }

                        //范围
                        int[,] mask = ListToArray.ConvertToArray(bio200ProOpticalObsorptionKinetic.mask);

                        var row = mask.GetLength(0);
                        var column = mask.GetLength(1);
                        var strList = new List<string>();
                        for (int i = 0; i < row; i++)
                        {
                            var x = a_z.ConvetInt2Char(i);
                            for (int j = 0; j < column; j++)
                            {
                                var t = mask[i, j];
                                if (t == 1)
                                {
                                    var y = j + 1;
                                    strList.Add(x.ToString() + y);
                                }

                            }
                        }
                        methodStrip_AbsorbanceNoShakingSctrip.tecanMeasurement.measurementManualCycle.cyclePlate.plateRange.range = string.Join("||", strList.ToArray());

                        //写入xml 
                        string xmlContent = XmlRW.Write(methodStrip_AbsorbanceNoShakingSctrip, typeof(MethodStrip_AbsorbanceNoShakingSctrip));
                        string path = "Fill in according to the instructions in your interface document";
                        var endTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");


                        List<ResultData> resultDatas = new List<ResultData>();

                        if (bio200ProOpticalObsorptionKinetic.absorbance_setting.is_multiple_read.Equals("0"))
                        {
                            //单次测量
                            MeasurementResultDataSingle measurementResultDataSingle = (MeasurementResultDataSingle)XmlRW.ReadResult(path, typeof(MeasurementResultDataSingle));
                            for (int i = 0; i < bio200ProOpticalObsorptionKinetic.kinetic_cycle.cycle; i++)
                            {
                                //拿取单次测量结果
                                ResultData resultData = new ResultData();

                                resultData.start_time = startTime;
                                resultData.end_time = endTime;
                                resultData.task_id = methodData.taskId;
                                resultData.user_id = methodData.userId;
                                resultData.equipment_name = methodData.equipmentName;
                                resultData.sample_name = methodData.labwareInfo.MaterielName;
                                int[] plate_size = new int[2];
                                plate_size[0] = methodData.labwareInfo.CapacityRow;
                                plate_size[1] = methodData.labwareInfo.CapacityColumn;
                                resultData.size = plate_size;
                                resultData.temperature = Convert.ToDouble(measurementResultDataSingle.section.datas[i].Temperature);
                                resultData.mask = bio200ProOpticalObsorptionKinetic.mask;
                                for (int j = 0; j < measurementResultDataSingle.section.parameters.parameter.Count; j++)
                                {
                                    if (j == measurementResultDataSingle.section.parameters.parameter.Count - 1)
                                    {
                                        resultData.method = resultData.method + measurementResultDataSingle.section.parameters.parameter[i].Name + ":" + measurementResultDataSingle.section.parameters.parameter[j].Value + measurementResultDataSingle.section.parameters.parameter[j].Unit;
                                    }
                                    else
                                    {
                                        resultData.method = resultData.method + measurementResultDataSingle.section.parameters.parameter[i].Name + ":" + measurementResultDataSingle.section.parameters.parameter[j].Value + measurementResultDataSingle.section.parameters.parameter[j].Unit + ",";
                                    }
                                }
                                //单次测量只用value;
                                List<List<string>> xy = new List<List<string>>();
                                for (int k = 0; k < measurementResultDataSingle.section.datas[i].wells.Count; k++)
                                {
                                    List<string> strings = new List<string>();
                                    string x = a_z.az(measurementResultDataSingle.section.datas[i].wells[k].Pos.Substring(0, 1));
                                    string y = measurementResultDataSingle.section.datas[i].wells[k].Pos.Substring(1, 1);
                                    strings.Add(x);
                                    strings.Add(y);
                                    strings.Add(measurementResultDataSingle.section.datas[i].wells[k].singleMode.Value);
                                    xy.Add(strings);
                                }
                                //初始化value
                                double[,] value = new double[plate_size[0], plate_size[1]];
                                for (int ii = 0; ii < plate_size[0]; ii++)
                                {
                                    for (int kk = 0; kk < plate_size[1]; kk++)
                                    {
                                        value[ii, kk] = 0;
                                    }
                                }
                                //传入数据
                                for (int f = 0; f < xy.Count; f++)
                                {
                                    value[Convert.ToInt32(xy[0]) - 1, Convert.ToInt32(xy[1]) - 1] = Convert.ToDouble(xy[2]);
                                }
                                resultData.value = value;
                                resultDatas.Add(resultData);
                            }

                        }
                        else if (bio200ProOpticalObsorptionKinetic.absorbance_setting.is_multiple_read.Equals("1"))
                        {
                            //多次测量
                            MeasurementResultData measurementResultData = (MeasurementResultData)XmlRW.ReadResult(path, typeof(MeasurementResultData));
                            for (int i = 0; i < bio200ProOpticalObsorptionKinetic.kinetic_cycle.cycle; i++)
                            {
                                //拿取单次测量结果
                                ResultData resultData = new ResultData();

                                resultData.start_time = startTime;
                                resultData.end_time = endTime;
                                resultData.task_id = methodData.taskId;
                                resultData.user_id = methodData.userId;
                                resultData.equipment_name = methodData.equipmentName;
                                resultData.sample_name = methodData.labwareInfo.MaterielName;
                                int[] plate_size = new int[2];
                                plate_size[0] = methodData.labwareInfo.CapacityRow;
                                plate_size[1] = methodData.labwareInfo.CapacityColumn;
                                resultData.size = plate_size;
                                resultData.temperature = Convert.ToDouble(measurementResultData.section.datas[i].Temperature);
                                resultData.mask = bio200ProOpticalObsorptionKinetic.mask;
                                for (int j = 0; j < measurementResultData.section.parameters.parameter.Count; j++)
                                {
                                    if (j == measurementResultData.section.parameters.parameter.Count - 1)
                                    {
                                        resultData.method = resultData.method + measurementResultData.section.parameters.parameter[i].Name + ":" + measurementResultData.section.parameters.parameter[j].Value + measurementResultData.section.parameters.parameter[j].Unit;
                                    }
                                    else
                                    {
                                        resultData.method = resultData.method + measurementResultData.section.parameters.parameter[i].Name + ":" + measurementResultData.section.parameters.parameter[j].Value + measurementResultData.section.parameters.parameter[j].Unit + ",";
                                    }
                                }
                                List<List<string>> xy = new List<List<string>>();
                                for (int k = 0; k < measurementResultData.section.datas[i].wells.Count; k++)
                                {
                                    List<string> strings = new List<string>();
                                    string x = a_z.az(measurementResultData.section.datas[i].wells[k].Pos.Substring(0, 1));
                                    string y = measurementResultData.section.datas[i].wells[k].Pos.Substring(1, 1);
                                    strings.Add(x);
                                    strings.Add(y);
                                    //需要mean和stdev
                                    for (int g = 0; g < measurementResultData.section.datas[i].wells[k].multiples.Count; g++)
                                    {
                                        if (measurementResultData.section.datas[i].wells[k].multiples[g].MRW_Position.Equals("Mean") || measurementResultData.section.datas[i].wells[k].multiples[g].MRW_Position.Equals("StDev"))
                                        {
                                            strings.Add(measurementResultData.section.datas[i].wells[k].multiples[g].Value);
                                        }
                                    }
                                    xy.Add(strings);
                                }
                                //初始化value,std
                                double[,] value = new double[plate_size[0], plate_size[1]];
                                double[,] std = new double[plate_size[0], plate_size[1]];
                                for (int ii = 0; ii < plate_size[0]; ii++)
                                {
                                    for (int kk = 0; kk < plate_size[1]; kk++)
                                    {
                                        value[ii, kk] = 0;
                                        std[ii, kk] = 0;
                                    }
                                }
                                for (int f = 0; f < xy.Count; f++)
                                {
                                    value[Convert.ToInt32(xy[0]) - 1, Convert.ToInt32(xy[1]) - 1] = Convert.ToDouble(xy[2]);
                                    std[Convert.ToInt32(xy[0]) - 1, Convert.ToInt32(xy[1]) - 1] = Convert.ToDouble(xy[3]);
                                }
                                resultData.value = value;
                                resultData.stdev = std;
                                resultDatas.Add(resultData);
                            }
                        }
                        List<result_output_kinetic> result_Outputs = new List<result_output_kinetic>();
                        result_Outputs[0].name = bio200ProOpticalObsorptionKinetic.resultOutput[0];
                        result_Outputs[0].resultData = resultDatas;
                        returnDataKinetic.resultOutput = result_Outputs;
                    }
                    else
                    {
                        throw new Exception("无法找到对应模板shaking参数超出范围");
                    }
                    returnDataKinetic.completion = "finish";
                    returnDataKinetic.errorMsg = "";
                    returnDataKinetic.instructionId = methodData.instructionId;
                    returnDataKinetic.nestId = methodData.nestId;
                    _logger.Info("准备发送数据" + returnDataKinetic.ToString());
                    Http.PostUrl(returnDataKinetic);
                    _logger.Info("发送数据完成");
                }

                if (methodData.functionName.Equals("bio200pro_fluo")){
                    _logger.Info("准备执行荧光测量功能");
                    object SS = js.DeserializeObject(a);
                    //Fill in according to the instructions in your interface document

                    _logger.Info("执行行荧光测量功能完成");
                }


                if (methodData.functionName.Equals("bio200pro_optical_obsorption"))
                {
                    _logger.Info("准备执行吸光测量功能");
                    object SS = js.DeserializeObject(a);
                    //Fill in according to the instructions in your interface document
                    _logger.Info("执行吸光测量功能完成");
                }
                if (methodData.functionName.Equals("bio200pro_shaking"))
                {
                    _logger.Info("进入shaking方法成功");
                    var shaking = JsonConvert.DeserializeObject<ShakingInput>(methodData.functionParam.ToString());
                    //Fill in according to the instructions in your interface document

                    _logger.Info("shaking成功");
                }
                if (!methodData.functionName.Equals(MethodName.bio200pro_optical_obsorption_kinetic)) {
                    returnData.completion = "finish";
                    returnData.errorMsg = "";
                    returnData.instructionId = methodData.instructionId;
                    returnData.nestId = methodData.nestId;
                    _logger.Info("准备发送数据" + returnData.ToString());
                    Http.PostUrl(returnData);
                    _logger.Info("发送数据完成");
                }
    
            }
            catch(Exception e)
            {
            
                returnData.completion = "error";
                returnData.errorMsg = e.Message;
                returnData.instructionId = methodData.instructionId;
                returnData.nestId = methodData.nestId;
                _logger.Info("发生错误" + e.Message.ToString());
                _logger.Error("初始化失败！,请重启控制端" + e.Message);
                Http.PostUrl(returnData);
                _logger.Info("发送数据完成");
            }
        }


        public class ShakingInput
        {
            ///// <summary>
            ///// 小时
            ///// </summary>
            //public int hours { get; set; }

            ///// <summary>
            ///// 分钟
            ///// </summary>
            //public int minutes { get; set; }

            /// <summary>
            /// 秒
            /// </summary>
            public int seconds { get; set; }
        }
        public void RunSimulationMethod(object methodData1)
        {
        /*    FunctionData methodData = (FunctionData)methodData1;
            _logger.Info("准备解析对象");
            string a = null;
            if (methodData.functionName != null)
            {
                a = methodData.functionParam.ToString();
            }
            JavaScriptSerializer js = new JavaScriptSerializer();
            Finish returnData = new Finish();
            try
            {
                if (methodData.functionName.Equals(MethodName.Connect))
                {
                    _logger.Info("准备执行连接功能");
                    Thread.Sleep(methodData.estimated_time*1000);
                    _logger.Info("执行连接功能完成");
                }
                if (methodData.functionName.Equals(MethodName.DisConnect))
                {
                    _logger.Info("准备执行断开连接功能");
                    Thread.Sleep(methodData.estimated_time * 1000);
                    _logger.Info("执行断开连接功能完成");
                }
                if (methodData.functionName.Equals(MethodName.MovePlateIn))
                {
                    _logger.Info("准备执行入板功能");
                    Thread.Sleep(methodData.estimated_time * 1000);
                    _logger.Info("执行入板功能完成");
                }
                if (methodData.functionName.Equals(MethodName.MovePlateOut))
                {
                    _logger.Info("准备执行出板功能");
                    Thread.Sleep(methodData.estimated_time * 1000);
                    _logger.Info("执行出板功能完成");
                }
                if (methodData.functionName.Equals(MethodName.Wash))
                {   
                    _logger.Info("准备执行洗功能");
                    Thread.Sleep(methodData.estimated_time * 1000);
                    _logger.Info("执行洗功能完成");
                }
                if (methodData.functionName.Equals(MethodName.Soak))
                {
                    _logger.Info("准备执行浸泡功能");
                    Thread.Sleep(methodData.estimated_time * 1000);
                    _logger.Info("执行浸泡功能完成");
                }
                if (methodData.functionName.Equals(MethodName.Dispense))
                {
                    _logger.Info("准备执行分配功能");
                    Thread.Sleep(methodData.estimated_time * 1000);
                    _logger.Info("执行分配功能完成");
                }
                if (methodData.functionName.Equals(MethodName.Aspirate))
                {
                    _logger.Info("准备执行吸液功能");
                    Thread.Sleep(methodData.estimated_time * 1000);
                    _logger.Info("执行吸液功能完成");
                }
                if (methodData.functionName.Equals(MethodName.Aspirate))
                {
                    _logger.Info("准备执行吸液功能");
                    Thread.Sleep(methodData.estimated_time * 1000);
                    _logger.Info("执行吸液功能完成");
                }
                if (methodData.functionName.Equals(MethodName.VacuumFiltration))
                {
                    _logger.Info("准备执行真空功能");
                    Thread.Sleep(methodData.estimated_time * 1000);
                    _logger.Info("执行吸液功能完成");
                }
                returnData.completion = "finish";
                returnData.errorMsg = "";
                returnData.instructionId = methodData.instructionId;
                returnData.nestId = methodData.nestId;
                _logger.Info("准备发送数据" + returnData.ToString());
                Http.PostUrl(returnData);
                _logger.Info("发送数据完成");
            }
            catch (Exception e)
            {
                returnData.completion = "error";
                returnData.errorMsg = e.Message;
                returnData.instructionId = methodData.instructionId;
                returnData.nestId = methodData.nestId;
                _logger.Info("发生错误" + e.Message.ToString());
                Http.PostUrl(returnData);
                _logger.Info("发送数据完成");
            }*/
        }
    }
}
