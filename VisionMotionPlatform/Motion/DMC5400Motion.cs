using Sunny.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using VisionMotionPlatform.Config;
using VisionMotionPlatform.Helper;

namespace VisionMotionPlatform.Motion
{
    public class DMC5400Motion : BaseMotion
    {
        public DMC5400Motion() 
        {
            config = new MotionConfig();

            dicIO = new Dictionary<string, ushort>();
            dicIO.Clear();
            dicIO = new Dictionary<string, ushort>();
            dicIO.Clear();
            //IO口的定义根据板卡厂家的说明书确定
            dicIO.Add("IN0", 0);
            dicIO.Add("IN1", 1);
            dicIO.Add("IN2", 2);
            dicIO.Add("IN3", 3);
            dicIO.Add("IN4", 4);
            dicIO.Add("IN5", 5);
            dicIO.Add("IN6", 6);
            dicIO.Add("IN7", 7);
            dicIO.Add("IN8", 8);
            dicIO.Add("IN9", 9);
            dicIO.Add("IN10", 10);
            dicIO.Add("IN11", 11);
            dicIO.Add("IN12", 12);
            dicIO.Add("IN13", 13);
            dicIO.Add("IN14", 14);
            dicIO.Add("IN15", 15);
            //限位信息  EL0p   Pic_EL0p
            dicIO.Add("EL0p", 16);
            dicIO.Add("EL1p", 17);
            dicIO.Add("EL2p", 18);
            dicIO.Add("EL3p", 19);
            dicIO.Add("EL4p", 20);
            dicIO.Add("EL5p", 21);
            dicIO.Add("EL6p", 22);
            dicIO.Add("EL7p", 23);
            //限位信息
            dicIO.Add("EL0n", 24);
            dicIO.Add("EL1n", 25);
            dicIO.Add("EL2n", 26);
            dicIO.Add("EL3n", 27);
            dicIO.Add("EL4n", 28);
            dicIO.Add("EL5n", 29);
            dicIO.Add("EL6n", 30);
            dicIO.Add("EL7n", 31);
            //原点信息
            dicIO.Add("ORG0", 32);
            dicIO.Add("ORG1", 33);
            dicIO.Add("ORG2", 34);
            dicIO.Add("ORG3", 35);
            dicIO.Add("ORG4", 36);
            dicIO.Add("ORG5", 37);
            dicIO.Add("ORG6", 38);
            dicIO.Add("ORG7", 39);
            //报警信息
            dicIO.Add("ALM0", 40);
            dicIO.Add("ALM1", 41);
            dicIO.Add("ALM2", 42);
            dicIO.Add("ALM3", 43);
            dicIO.Add("ALM4", 44);
            dicIO.Add("ALM5", 45);
            dicIO.Add("ALM6", 46);
            dicIO.Add("ALM7", 47);
            ///伺服电机驱动器发给控制卡的状态信号
            dicIO.Add("RDY0", 48);
            dicIO.Add("RDY1", 49);
            dicIO.Add("RDY2", 50);
            dicIO.Add("RDY3", 51);
            dicIO.Add("RDY4", 52);
            dicIO.Add("RDY5", 53);
            dicIO.Add("RDY6", 54);
            dicIO.Add("RDY7", 55);
            //伺服到位信号输入口数量
            dicIO.Add("INP0", 56);
            dicIO.Add("INP1", 57);
            dicIO.Add("INP2", 58);
            dicIO.Add("INP3", 59);
            dicIO.Add("INP4", 60);
            dicIO.Add("INP5", 61);
            dicIO.Add("INP6", 62);
            dicIO.Add("INP7", 63);
        }

        /// <summary>
        /// 初始化卡
        /// </summary>
        /// <returns></returns>
        public override ApiResult<bool> InitCard()
        {
            //获取卡数量
            short num = LTDMC.dmc_board_init();
            if (num <= 0 || num > 8)
            {
                return ApiResult<bool>.CreateError("初始化轴卡失败");
            }

            ushort _num = 0;
            ushort[] cardids = new ushort[8];
            uint[] cardtypes = new uint[8];

            //获取卡信息
            short res = LTDMC.dmc_get_CardInfList(ref _num, cardtypes, cardids);
            if (res != 0 || _num == 0)
            {
                return ApiResult<bool>.CreateError("获取卡信息失败");
            }

            //先获取第一张卡的实际ID
            config._CardID = cardids[0];

            for (ushort i = 0; i < config.AxisCount; i++)
            {
                //使能
                LTDMC.dmc_write_sevon_pin(config._CardID, i, 0);

                //设置ERC信号
                LTDMC.dmc_write_erc_pin(config._CardID, i, 0);
            }

            Enable = true;

            return ApiResult<bool>.CreateSuccess();
        }

        /// <summary>
        /// 连续运动
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="dir"></param>
        /// <returns></returns>
        public override ApiResult<bool> ContinuousMovement(ushort axis, ushort dir)
        {
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }
            List<short> axisList = new List<short>();
            axisList.Add(LTDMC.dmc_set_equiv(config._CardID, axis, config.Equiv));  //设置脉冲当量
            axisList.Add(LTDMC.dmc_set_profile_unit(config._CardID, axis, config.StartSpeed, config.MaxSpeed, config.AccTime, config.DecTime, config.StopSpeed));//设置速度参数
            axisList.Add(LTDMC.dmc_set_s_profile(config._CardID, axis, 0, config.STime));//设置S段速度参数
            axisList.Add(LTDMC.dmc_set_dec_stop_time(config._CardID, axis, config.StopSpeed)); //设置减速停止时间
            axisList.Add(LTDMC.dmc_vmove(config._CardID, axis, dir));//连续运动

            short result = axisList.FindAll(x => x != 0).FirstOrDefault();
            if (result != 0)
            {
                return ApiResult<bool>.CreateError($"连续运动失败，失败错误码：{result}");
            }

            return ApiResult<bool>.CreateSuccess();
        }

        /// <summary>
        /// 停止运动
        /// </summary>
        /// <param name="axis"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override ApiResult<bool> StopMovement(ushort axis)
        {
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }
            int result = LTDMC.dmc_stop(config._CardID, axis,1);
            if (result != 0)
            {
                return ApiResult<bool>.CreateError($"停止运动失败，失败错误码：{result}");
            }
            return ApiResult<bool>.CreateSuccess();
        }

        /// <summary>
        /// 紧急停止
        /// </summary>
        /// <returns></returns>
        public override ApiResult<bool> EmergencyStop()
        {
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }

            short result = LTDMC.dmc_emg_stop(config._CardID);

            if (result != 0)
            {
                return ApiResult<bool>.CreateError($"急停请求失败，错误码：{result}");
            }


            return ApiResult<bool>.CreateSuccess();
        }

        /// <summary>
        /// 直线插补
        /// </summary>
        /// <param name="axisList"></param>
        /// <param name="distance"></param>
        /// <returns></returns>
        public override ApiResult<bool> LineInterpolation(ushort[] axisList, double[] distance)
        {
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }

            if (axisList.Length != distance.Length)
            {
                return ApiResult<bool>.CreateError("轴数量和距离数量不一致");
            }

            foreach (var item in axisList)
            {
                //检测指定轴的运动状态
                if (LTDMC.dmc_check_done(config._CardID, item)!=1)
                {
                    return ApiResult<bool>.CreateError("轴"+item+"正在运行,请等待运行结束");
                }
                LTDMC.dmc_set_equiv(config._CardID, item, config.Equiv); //设置 0 号轴脉冲当量为 100pulse/unit
            }

            LTDMC.dmc_set_vector_profile_unit(config._CardID, 0, config.StartSpeed, config.MaxSpeed, config.AccTime,config.DecTime,
            config.StopSpeed); //设置插补运动速度曲线
            LTDMC.dmc_line_unit(config._CardID,0, (ushort)axisList.Length,axisList , distance,
            1); //执行两轴直线插补运动

            return ApiResult<bool>.CreateSuccess();

        }

        /// <summary>
        /// 回原点
        /// </summary>
        /// <param name="axisList"></param>
        /// <returns></returns>
        public override ApiResult<bool> BackHome(ushort[] axisList)
        {
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }

            foreach (var item in axisList)
            {
                //检测指定轴的运动状态
                if (LTDMC.dmc_check_done(config._CardID, item) != 1)
                {
                    return ApiResult<bool>.CreateError("轴" + item + "正在运行,请等待运行结束");
                }
            }

            foreach (var item in axisList)
            {
                // 设置原点信号
                short result = LTDMC.dmc_set_home_pin_logic(
                    config._CardID, item, config.HomeOriginLogic, 0);

                if (result != 0)
                {
                    return ApiResult<bool>.CreateError($"设置原点信号失败：{result}");
                }

                // 设置脉冲输出方式
                result = LTDMC.dmc_set_pulse_outmode(config._CardID, item, 0);

                if (result != 0)
                {
                    return ApiResult<bool>.CreateError($"设置脉冲输出失败：{result}");
                }

                // 设置回原速度参数
                result = LTDMC.dmc_set_profile(
                    config._CardID, item,
                    config.HomeLowSpeed, config.HomeHighSpeed,
                    config.AccTime, config.DecTime, config.StopSpeed);

                if (result != 0)
                {
                    return ApiResult<bool>.CreateError($"设置回原速度失败：{result}");
                }

                // 设置回原方向、速度模式、回原模式
                result = LTDMC.dmc_set_homemode(
                    config._CardID, item, config.HomeDirection,
                    config.HomeSpeedMode, (ushort)config.HomeBackMode, 0);

                if (result != 0)
                {
                    return ApiResult<bool>.CreateError($"设置回原模式失败：{result}");
                }

                // 执行回原点运动
                result = LTDMC.dmc_home_move(config._CardID, item);

                if (result != 0)
                {
                    return ApiResult<bool>.CreateError($"轴{item}回原启动失败：{result}");
                }
            }

            return ApiResult<bool>.CreateSuccess();

        }

        /// <summary>
        /// 设置轴卡位置为0
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override ApiResult<bool> AxisZERO(ushort[] axisList = null)
        {
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }

            for(ushort i=0;i<config.AxisCount;i++)
            {
                // 跳过没有选中的轴
                if (axisList != null && !axisList.Contains(i))
                {
                    continue;
                }
                  
                LTDMC.dmc_set_position_unit(config._CardID, i, 0); //设置指定轴的当前指令位置值
                LTDMC.dmc_set_encoder_unit(config._CardID, i, 0);
            }
            return ApiResult<bool>.CreateSuccess();


        }


        /// <summary>
        /// 定长运动
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="pos_tag"></param>
        /// <returns></returns>
        public override ApiResult<bool> MoveByPoint(ushort axis, int pos_tag)
        {
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }

            List<short> axisList = new List<short>();
            axisList.Add(LTDMC.dmc_set_equiv(config._CardID, axis, config.Equiv));  //设置脉冲当量
            axisList.Add(LTDMC.dmc_set_profile_unit(config._CardID, axis, config.StartSpeed, config.MaxSpeed, config.AccTime, config.DecTime, config.StopSpeed));//设置速度参数
            axisList.Add(LTDMC.dmc_set_s_profile(config._CardID, axis, 0, config.STime));//设置S段速度参数
            axisList.Add(LTDMC.dmc_set_dec_stop_time(config._CardID, axis, config.StopSpeed)); //设置减速停止时间
            axisList.Add(LTDMC.dmc_pmove_unit(config._CardID, axis, pos_tag,1));//连续运动

            short result = axisList.FindAll(x => x != 0).FirstOrDefault();
            if (result != 0)
            {
                return ApiResult<bool>.CreateError($"连续运动失败，失败错误码：{result}");
            }

            return ApiResult<bool>.CreateSuccess();

        }

        /// <summary>
        /// 等待轴停止
        /// </summary>
        /// <param name="axisList"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override ApiResult<bool> WaitAxisStop(ushort[] axisList)
        {
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }

            while(true)
            {
                //检测轴是否停止 true表示所以轴停止
                bool isStop = true;

                foreach (var item in axisList)
                {
                    //检测指定轴的运动状态 0：指定轴正在运行，1：指定轴已停止
                    short statue = LTDMC.dmc_check_done(config._CardID, item);
                    if (statue != 1)
                    {
                        isStop = false;
                        break;
                    }
                }
                    if (isStop)
                    {
                        return ApiResult<bool>.CreateSuccess();
                    }

                    //刷新界面
                    Application.DoEvents();
                    Thread.Sleep(100);
                
            }
        }

        /// <summary>
        /// 获取输入
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public override ApiResult<bool> GetInput(ushort indexIo, out bool value)
        {
            value =false;
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }

            value = LTDMC.dmc_read_inbit(config._CardID, indexIo) == 0;

            return ApiResult<bool>.CreateSuccess();
        }

        /// <summary>
        /// 获取输出
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public override ApiResult<bool> GetOut(ushort indexIo, out bool value)
        {
            value = false;
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }

            short level = LTDMC.dmc_read_outbit(config._CardID, indexIo);
            if (level != 0 && level != 1)
            {
                return ApiResult<bool>.CreateError($"读取OUT{indexIo}电平失败，返回值：{level}");
            }

            value = level == 0;

            return ApiResult<bool>.CreateSuccess();
        }

        /// <summary>
        /// 设置输出
        /// </summary>
        /// <param name="indexIo"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public override ApiResult<bool> SetOut(ushort indexIo,  bool value)
        {
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }
            short result = LTDMC.dmc_write_outbit(config._CardID, indexIo,(ushort)(value?0:1));
            return result == 0 ? ApiResult<bool>.CreateSuccess() : ApiResult<bool>.CreateError($"设置输出失败，失败错误码：{result}");

        }

        /// <summary>
        /// 获取Sevon
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override ApiResult<bool> GetSevon(out bool[] value)
        {
            value = new bool[config.AxisCount];
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }
            //使能
            for (ushort i = 0; i < value.Length; i++)
            {
                value[i] = LTDMC.dmc_read_sevon_pin(config._CardID, i) == 0;
            }
            return ApiResult<bool>.CreateSuccess();
            

        }

        /// <summary>
        /// 获取ERC
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override ApiResult<bool> GetErc(out bool[] value)
        {

            value = new bool[config.AxisCount];
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }
            //使能
            for (ushort i = 0; i < value.Length; i++)
            {
                value[i] = LTDMC.dmc_read_erc_pin(config._CardID, i) == 0;
            }
            return ApiResult<bool>.CreateSuccess();
        }

        /// <summary>
        /// 获取运动状态
        /// </summary>
        public override ApiResult<bool> GetMotionState()
        {
            if (!Enable)
                return ApiResult<bool>.CreateError("未找到卡");

            // 直线和圆弧插补都使用0号坐标系
            short state = LTDMC.dmc_check_done_multicoor(config._CardID, 0);
            if (state == 0)
                return ApiResult<bool>.CreateSuccess(true);
            string error = state == 1 ? null : "读取插补状态失败";

            // 检查X、Y、Z和旋转轴，任意轴正在运动就返回true
            for (ushort i = 0; i < config.AxisCount; i++)
            {
                state = LTDMC.dmc_check_done(config._CardID, i);
                if (state == 0)
                    return ApiResult<bool>.CreateSuccess(true);
                if (state != 1)
                    error = $"读取轴{i}运动状态失败";
            }

            // 有轴状态未知时，不能判断为全部停止
            if (error != null)
                return ApiResult<bool>.CreateError(error);

            return ApiResult<bool>.CreateSuccess(false);
        }

        /// <summary>
        /// 获取当前轴位置
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="distance"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override ApiResult<bool> GetCurrentPosition(ushort[] axisList, out double[] distance)
        {
            distance = new double [axisList.Length];
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }

            try
            {
                for (int i = 0; i < axisList.Length; i++)
                {
                    distance[i] = LTDMC.dmc_get_position(config._CardID, axisList[i]);
                }

            }
            catch (Exception ex)
            {

                return ApiResult<bool>.CreateError($"获取轴位置失败，失败错误码：{ex.Message}");
            }

            return ApiResult<bool>.CreateSuccess();
        }

        /// <summary>
        /// 等待插补停止
        /// </summary>
        /// <param name="crd"></param>
        /// <returns></returns>
        public override ApiResult<bool> WaitLineStop(ushort crd)
        {
            //检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }

            Stopwatch sw = Stopwatch.StartNew();

            while (true)
            {
                //检查插补运动状态 0：正在运动 1：运动完成
                short state = LTDMC.dmc_check_done_multicoor(config._CardID, crd);

                if (state == 1)
                {
                    return ApiResult<bool>.CreateSuccess();
                }
                //状态异常或等待超过30毫秒
                if (state !=0 || sw.ElapsedMilliseconds > 30000)
                {
                    return ApiResult<bool>.CreateError("插补运动异常或超时！");
                }

                Thread.Sleep(10);
            }
            
        }

        /// <summary>
        /// 在线变速
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="speed"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override ApiResult<bool> ChangeSpeed(ushort axis, double speed)
        {
            // 检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }

            // 获取轴运动模式
            ushort mode = 0;
            short result = LTDMC.dmc_get_axis_run_mode(
                config._CardID, axis, ref mode);

            if (result != 0)
            {
                return ApiResult<bool>.CreateError("获取轴运动模式失败");
            }

            // 检查是否正在进行点位运动
            if (mode != 1)
            {
                return ApiResult<bool>.CreateError(
                    "轴" + axis + "未进行点位运动");
            }

            // 检查速度
            if (double.IsNaN(speed) || double.IsInfinity(speed)
                || speed <= 0 || speed > config.MaxSpeed)
            {
                return ApiResult<bool>.CreateError("速度超出允许范围");
            }

            // 执行在线变速
            result = LTDMC.dmc_change_speed_unit(
                config._CardID, axis, speed, config.AccTime);

            if (result != 0)
            {
                return ApiResult<bool>.CreateError(
                    $"在线变速失败，错误码：{result}");
            }

            return ApiResult<bool>.CreateSuccess();
        }

        /// <summary>
        /// 在线变位
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override ApiResult<bool> ChangePosition(ushort axis, double position)
        {
            // 检查卡是否初始化
            if (!Enable)
            {
                return ApiResult<bool>.CreateError("未找到卡");
            }

            // 获取轴运动模式
            ushort mode = 0;
            short result = LTDMC.dmc_get_axis_run_mode(
                config._CardID, axis, ref mode);

            if (result != 0)
            {
                return ApiResult<bool>.CreateError("获取轴运动模式失败");
            }

            // 检查是否正在进行点位运动
            if (mode != 1)
            {
                return ApiResult<bool>.CreateError(
                    "轴" + axis + "未进行点位运动");
            }

            // 检查目标位置
            if (double.IsNaN(position) || double.IsInfinity(position))
            {
                return ApiResult<bool>.CreateError("目标位置无效");
            }

            // 执行在线变位
            result = LTDMC.dmc_reset_target_position_unit(
                config._CardID, axis, position);

            if (result != 0)
            {
                return ApiResult<bool>.CreateError(
                    $"在线变位失败，错误码：{result}");
            }

            return ApiResult<bool>.CreateSuccess();
        }
    }
}
