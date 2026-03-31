/*----------------------------------------------------------------
// Copyright (C) 2016 北京  畅游
//
// 模块名：带随机种子的随机函数
// 创建者：springhao123
// 修改者列表：
// 创建日期：2016.03.18
// 模块描述：随机函数
//----------------------------------------------------------------*/
using System;
public class RandomCy
{

    private const long multiplier = 0x5DEECE66DL;

    private const long addend = 0xBL;

    private const long mask = (1L << 48) - 1;
    /**
	 * 默认的随机种子 是 -1
	 */
    private long seed = -1;

    public RandomCy()
    {
        seed = -1;
    }
    /**
	 * 设置随机种子
	 * @param seed
	 */
    public RandomCy(int seed)
    {
        this.seed = seed;
    }
    /**
	 * 设置随机种子
	 * @param seed
	 */
    public void setSpeed(int seed)
    {
        this.seed = seed;
    }
    /**
	 * 获取lang 类型的随机数
	 * @return
	 */
    public long nextLong()
    {
        return ((long)(next(32)) << 32) + next(32);
    }
    /**
	 * 获取int 类型的随机数
	 * @return
	 */
    public int nextInt()
    {
        return next(32);
    }
    /**
	 * 运算
	 * @param step
	 * @return
	 */
    protected int next(int step)
    {
        long nextSeed = 0;
        seed = (seed * multiplier + addend) & mask;
        nextSeed = seed;
        return (int)(nextSeed >> (48 - step));
    }

    /// <summary>
    /// 获得一百以内的随机数
    /// </summary>
    /// <returns></returns>
    public int nextHundred()
    {
        return Math.Abs(nextInt()) % 100;
    }

    /// <summary>
    /// 获得一定范围的随机数
    /// </summary>
    /// <param name="range">范围值（0，正整数），range小于等于0时按100处理</param>
    /// <returns></returns>
    public int nextRange(int range)
    {
        if(range <= 0)
        {
            range = 100;
        }
        return Math.Abs(nextInt()) % range;
    }

	/**
	 * 通过随机种子 加上随机 第几次来 生成唯一的 随机值
	 * @param seed
	 * @param step
	 * @return
	 */
	public int getRandom(int seed, int step)
	{
		long newStep = (step * multiplier + addend) & mask;
		this.seed = seed + newStep;
		this.seed = (this.seed * multiplier + addend) & mask;
		return Math.Abs(nextInt());
	}
}
