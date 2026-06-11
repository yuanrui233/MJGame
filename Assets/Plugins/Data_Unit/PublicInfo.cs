namespace DataUnit
{

    public enum PublicInfo : byte
    {
     

        loginDataEntityCode,
        userInfoDataEntityCode,

        roomCreatOrJoinCode,
        roomUserCode,
        /// <summary>
        /// 房间信息
        /// </summary>
        roomTalkCode,
        /// <summary>
        /// 用户信息
        /// </summary>
        MJRoundSECode,
        MJRoundSTCode,
        MJRoundSACCode,
        /// <summary>
        /// 错误及提示信息
        /// </summary>
        systemErrorCode =128,
        ///128
    }

    public class quickTalk
    {
      public static string [] messsgae= {"搞快准备嘛，都等起的撒", "你这么整要不要得哦", "几哈打起走撒，不要紧到悬", "不得虚，闷到底","你这个牌有点大哦！","我信都不得信你哈！","要不得，跑老跑老","是不是哦！","这个牌是不是洗得有问题哦","凶还是你凶！", "莫跑，再来！" };
    }
}
