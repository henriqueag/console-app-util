using System.Runtime.CompilerServices;

namespace ConsoleAppUtil;

public static class HashCodeHelper
{
    public static int CalculateGeneric<T1, T2, T3>(T1 o1, T2 o2, T3 o3)
    {
        return Calculate(GetHashCode<T1>(o1), GetHashCode<T2>(o2), GetHashCode<T3>(o3));
    }
    
    public static int CalculateGenericList<T>(IList<T> listOfObjects)
    {
        return Finish(StartGenericList(listOfObjects));
    }
    
    public static int Calculate(int h1, int h2, int h3)
    {
        return Finish(Combine(448839895, h1, h2, h3));
    }

    private static int Start() => 448839895;

    private static int Finish(int hashState)
    {
        return Murmur.FinalisationFunc2(hashState);
    }

    private static int StartGenericList<T>(IList<T> listOfObjects)
    {
        return CombineGenericList<T>(Start(), listOfObjects);
    }

    private static int CombineGenericList<T>(int hashState, IList<T> listOfObjects)
    {
        return CombineGenericListCore<T>(hashState, listOfObjects) ^ listOfObjects.Count * 4;
    }

    private static int CombineGenericListCore<T>(int hashState, IList<T> listOfObjects)
    {
        return listOfObjects.Aggregate(hashState, CombineGeneric);
    }

    private static int CombineGeneric<T1>(int hashState, T1 o1)
    {
        return Combine(hashState, GetHashCode(o1));
    }

    private static int Combine(int hashState, int h1)
    {
        return Murmur.CompressionFunc2(hashState, h1);
    }
    
    public static int Combine(int hashState, int h1, int h2, int h3)
    {
        return Combine(Combine(Combine(hashState, h1), h2), h3);
    }

    private static int GetHashCode<T>(T obj)
    {
        return GetHashCodeHolder<T>.GetHashCodeFunc(obj);
    }

    private static class Murmur
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int CompressionFunc2(int prev, int next)
        {
            var num1 = (uint)prev;
            var num2 = (uint)next * 1540483477U;
            var num3 = (num2 ^ num2 >> 24) * 1540483477U;
            return (int)(num1 * 1540483477U ^ num3);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FinalisationFunc2(int hashState)
        {
            var num1 = (uint)hashState;
            var num2 = (num1 ^ num1 >> 13) * 1540483477U;
            return (int)(num2 ^ num2 >> 15);
        }
    }

    private static class GetHashCodeHolder<T>
    {
        public static readonly Func<T, int> GetHashCodeFunc = CreateFuncForObject();

        private static Func<T, int> CreateFuncForObject()
        {
            return val => val != null ? val.GetHashCode() : 62043647;
        }

        // private static Func<T, int> CreateFuncForStruct() => val => val!.GetHashCode();
        //
        // private static Func<T, int> CreateFuncForNullable<S>() where S: struct
        // {
        //     return (Func<T, int>) (val => !val.HasValue ? 62043647 : val.GetValueOrDefault().GetHashCode());
        // }
        //
        // private static Func<T, int> CreateFuncForEnumOrNullableEnum()
        // {
        //     return (Func<T, int>)(val => EqualityComparer<T>.Default.GetHashCode(val));
        // }
        //
        // private static Func<T, int> CreateFunc()
        // {
        //     var type = typeof(T);
        //     if (!type.IsValueType) return CreateFuncForObject();
        //     
        //     Type boxedType = NullableHelpers.GetBoxedType(type);
        //     if (boxedType.IsEnum)
        //         return HashCodeHelper._GetHashCodeHolder<T>.CreateFuncForEnumOrNullableEnum();
        //     if (!NullableHelpers.IsNullableValueType(type))
        //         return HashCodeHelper._GetHashCodeHolder<T>.CreateFuncForStruct();
        //     return ((Expression<Func<Func<T, int>>>)(() => Expression.Call(typeof(HashCodeHelper._GetHashCodeHolder<T>), "CreateFuncForNullable", new Type[1]
        //     {
        //         boxedType
        //     }, (Expression[])null))).Compile()();
        // }
    }
}