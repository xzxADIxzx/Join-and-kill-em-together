namespace Jaket.Tools;

using System;
using System.Collections.Generic;

/// <summary> Set of different tools for simplifying life and systematization of code. </summary>
public static class Enums
{
    #region add

    /// <summary> Adds the object to the sequence. </summary>
    public static IEnumerable<T> Add<T>(this IEnumerable<T> seq, T add)
    {
        foreach (var obj in seq ?? []) yield return obj;
        yield return add;
    }

    /// <summary> Adds the objects to the sequence. </summary>
    public static IEnumerable<T> Add<T>(this IEnumerable<T> seq, params T[] add)
    {
        foreach (var obj in seq ?? []) yield return obj;
        foreach (var obj in add ?? []) yield return obj;
    }

    #endregion
    #region get

    /// <summary> Gets the object in the sequence at the specified index. </summary>
    public static T At<T>(this IEnumerable<T> seq, int index, Prov<T> @default = null)
    {
        if (index >= 0x0) foreach (var obj in seq ?? [])
        {
            if (index-- <= 0) return obj;
        }
        return @default is null ? default : @default();
    }

    /// <summary> Gets the object in the sequence that matches the given predicate. </summary>
    public static T Find<T>(this IEnumerable<T> seq, Pred<T> pred, Prov<T> @default = null)
    {
        if (pred != null) foreach (var obj in seq ?? [])
        {
            if (pred(obj)) return obj;
        }
        return @default is null ? default : @default();
    }

    #endregion
    #region has

    /// <summary> Whether all objects in the sequence match the given predicate. </summary>
    public static bool All<T>(this IEnumerable<T> seq, Pred<T> pred)
    {
        if (pred != null) foreach (var obj in seq ?? [])
        {
            if (!pred(obj)) return false;
        }
        return true;
    }

    /// <summary> Whether any objects in the sequence match the given predicate. </summary>
    public static bool Any<T>(this IEnumerable<T> seq, Pred<T> pred)
    {
        if (pred != null) foreach (var obj in seq ?? [])
        {
            if (pred(obj)) return true;
        }
        return false;
    }

    /// <summary> Whether no objects in the sequence match the given predicate. </summary>
    public static bool None<T>(this IEnumerable<T> seq, Pred<T> pred) => !seq.Any(pred);

    /// <summary> Whether no objects in the sequence match the given object. </summary>
    public static bool Lacks<T>(this IEnumerable<T> seq, T none) => !seq.Has(none);

    /// <summary> Whether any objects in the sequence match the given object. </summary>
    public static bool Has<T>(this IEnumerable<T> seq, T has)
    {
        var comparer = EqualityComparer<T>.Default;
        return seq.Any(obj => comparer.Equals(obj, has));
    }

    #endregion
    #region remove

    /// <summary> Removes the objects from the sequence. </summary>
    public static IEnumerable<T> Remove<T>(this IEnumerable<T> seq, Pred<T> pred)
    {
        foreach (var obj in seq ?? [])
        {
            if (pred is null || !pred(obj)) yield return obj;
        }
    }

    /// <summary> Removes the object from the sequence. </summary>
    public static IEnumerable<T> Remove<T>(this IEnumerable<T> seq, T remove)
    {
        var comparer = EqualityComparer<T>.Default;
        return seq.Remove(obj => comparer.Equals(obj, remove));
    }

    #endregion
    #region each

    /// <summary> Iterates all objects in the sequence. </summary>
    public static void Each<T>(this IEnumerable<T> seq, Cons<T> cons)
    {
        foreach (var obj in seq ?? []) cons(obj);
    }

    /// <summary> Iterates all objects in the sequence that match the given predicate. </summary>
    public static void Each<T>(this IEnumerable<T> seq, Pred<T> pred, Cons<T> cons)
    {
        foreach (var obj in seq ?? []) if (pred is not null && pred(obj)) cons(obj);
    }

    #endregion
    #region cast

    /// <summary> Casts all objects in the sequence. </summary>
    public static IEnumerable<K> Cast<T, K>(this IEnumerable<T> seq, Func<T, K> cast)
    {
        foreach (var obj in seq ?? []) yield return cast(obj);
    }

    /// <summary> Casts all objects in the sequence that match the given predicate. </summary>
    public static IEnumerable<K> Cast<T, K>(this IEnumerable<T> seq, Pred<T> pred, Func<T, K> cast)
    {
        foreach (var obj in seq ?? []) if (pred is not null && pred(obj)) yield return cast(obj);
    }

    #endregion
    #region extr

    /// <summary> Gets the minimum value in the sequence. </summary>
    public static int? Min(this IEnumerable<int> seq)
    {
        int? min = null;
        foreach (var obj in seq ?? []) if (min is null || obj < min) min = obj;
        return min;
    }

    /// <summary> Gets the maximum value in the sequence. </summary>
    public static int? Max(this IEnumerable<int> seq)
    {
        int? max = null;
        foreach (var obj in seq ?? []) if (max is null || obj > max) max = obj;
        return max;
    }

    #endregion
    #region count

    /// <summary> Counts the number of objects in the sequence. </summary>
    public static int Count<T>(this IEnumerable<T> seq)
    {
        int number = 0;
        foreach (var obj in seq ?? []) number++;
        return number;
    }

    /// <summary> Counts the number of objects in the sequence that match the given predicate. </summary>
    public static int Count<T>(this IEnumerable<T> seq, Pred<T> pred)
    {
        int amount = 0;
        foreach (var obj in seq ?? []) if (pred is not null && pred(obj)) amount++;
        return amount;
    }

    #endregion
    #region index

    /// <summary> Gets the index of the object that matches the given predicate. </summary>
    public static int IndexOf<T>(this IEnumerable<T> seq, Pred<T> pred)
    {
        int index = 0;
        foreach (var obj in seq ?? [])
        {
            if (pred is not null && pred(obj)) return index;
            index++;
        }
        return -1;
    }

    /// <summary> Gets the index of the object that matches the given object. </summary>
    public static int IndexOf<T>(this IEnumerable<T> seq, T of)
    {
        var comparer = EqualityComparer<T>.Default;
        return seq.IndexOf(obj => comparer.Equals(obj, of));
    }

    #endregion
    #region array

    /// <summary> Inserts the object to the sequence at the specified index. </summary>
    public static void Insert<T>(ref T[] seq, int index, params T[] obj)
    {
        if (index == -1) index = seq.Length;

        Array.Resize(ref seq, seq.Length + obj.Length);
        Array.Copy(seq, index, seq, index + obj.Length, seq.Length - obj.Length - index);
        Array.Copy(obj, 0, seq, index, obj.Length);
    }

    /// <summary> Empties the sequence. </summary>
    public static void Clear<T>(this T[] seq) => Array.Clear(seq, 0, seq.Length);

    #endregion
}
