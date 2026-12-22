using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionMotionPlatform.Config
{
    public enum MotionHomeModeEnum
    {
        /// <summary>
        /// 一次回零
        /// </summary>
        OnceHome = 0,

        /// <summary>
        /// 一次回零加回找
        /// </summary>
        OnceHomeThenBack = 1,

        /// <summary>
        /// 二次回零
        /// </summary>
        TwoTimeHome = 2,

        /// <summary>
        /// 原点加同向EZ
        /// </summary>
        HomeAndSameDirectionEz = 3,

        /// <summary>
        /// 单独记一个EZ
        /// </summary>
        OnceEz = 4,

        /// <summary>
        /// 原点加反向EZ
        /// </summary>
        HomeAndReverseDirectionEz = 5,

        /// <summary>
        /// 原点锁存
        /// </summary>
        HomeLatch = 6,

        /// <summary>
        /// 原点锁存加同向EZ锁存
        /// </summary>
        HomeLatchAndSameDirectionEz = 7,

        /// <summary>
        /// 单独记一个 EZ 锁存
        /// </summary>
        EzLatch = 8,

        /// <summary>
        /// 原点锁存加反向EZ锁存
        /// </summary>
        HomeLatchAndReverseDirectionEz = 9
    }
}
