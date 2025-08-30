using Demo01;
using Demo01.Data;
using System.ComponentModel.DataAnnotations;
using static Demo01.ListGenerator;
namespace LinqDemo
{
    internal class Program
    {
        #region LINQ - Transformation Operations
            #region q1
        var productNames = from p in products
                           select p.ProductName;
        #endregion

            #region q2
        string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

        var upperLower = from w in words
                         select new { Upper = w.ToUpper(), Lower = w.ToLower() };

        foreach (var item in upperLower)
            Console.WriteLine(item);
        #endregion

            #region q3
        int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
        int[] numbersB = { 1, 3, 5, 7, 8 };

        var pairs = from a in numbersA
                    from b in numbersB
                    where a < b
                    select new { A = a, B = b };

        foreach (var pair in pairs)
            Console.WriteLine($"{pair.A} is less than {pair.B}");
	    #endregion

            #region q4
        var smallOrders = from o in orders
                          where o.Total < 500.00m
                          select o;
        #endregion

            #region q5
        int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

        var matches = Arr.Select((num, index) => new { Num = num, Index = index, Match = (num == index) });

        foreach (var item in matches)
            Console.WriteLine($"{item.Num}: {item.Match}");
        #endregion
	    #endregion

        #region LINQ - Restriction Operators
            #region q6
            var outOfStock = from p in products
                             where p.UnitsInStock == 0
                             select p;
            #endregion

            #region q7
            var inStockExpensive = from p in products
                                   where p.UnitsInStock > 0 && p.UnitPrice > 3.00m
                                   select p;
            #endregion

            #region q8
        int[] Arr = { 3, 4, 2, 0, 1, 5, 6 };

        var matches = Arr.Select((num, index) => new { Num = num, Index = index })
                         .Where(x => x.Num == x.Index);

        foreach (var match in matches)
            Console.WriteLine($"{match.Num} matches position {match.Index}");
        #endregion

            #region q9
            var productInfo = from p in products
                              select new { p.ProductName, Price = p.UnitPrice };
            #endregion

            #region q10
             var orders1998 = from o in orders
                             where o.OrderDate.Year >= 1998
                             select o;
        #endregion
        #endregion

        #region Order Operations
        #region q1
        var sortedByName = from p in products
                           orderby p.ProductName
                           select p;
        #endregion
        #region q2
        var sortedByStock = from p in products
                            orderby p.UnitsInStock descending
                            select p;
        #endregion
        #region q3
        string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

        var sortedDigits = from d in Arr
                           orderby d.Length, d
                           select d;
        #endregion
        #region q4
        var sortedProducts = from p in products
                             orderby p.Category, p.UnitPrice descending
                             select p;
        #endregion
        #region q5
        string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

        var sortedWords = from w in Arr
                          orderby w.Length, w.ToLower() descending
                          select w;
        #endregion
        #region q6
        string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

        var secondLetterI = (from d in Arr
                             where d.Length > 1 && d[1] == 'i'
                             select d).Reverse();

        foreach (var digit in secondLetterI)
            Console.WriteLine(digit);
        #endregion
        #endregion
    }
}
