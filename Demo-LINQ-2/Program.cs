using System.Collections;
using System.Text.RegularExpressions;
using static Demo_LINQ_2.ListGenerator;

namespace Demo_LINQ_2

{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Element Operator - Immediate Exceptions [ Valid Only With Fluent Syntax ]


            #region [ First , Last , FirstOrDefault , LastOrDefault ]

            // var result = ProductList.First();        // و هيرجع صف كامل ProductList اول عنصر في ال
            // var result = ProductList.Last();        // و هيرجع صف كامل ProductList اخر عنصر في ال

            //--- --------   First Or Default -----------

            //var result = ProductList.FirstOrDefault();    // error  فاضيه ميطلعشProductListدي استخدمها احسن عشان لو ال
            //cvar result = ProductList.LastOrDefault();   // error  فاضيه ميطلعشProductListدي استخدمها احسن عشان لو ال

            // Console.WriteLine(result);

            ///---------------- if List is Empty  ---------------

            // List<Product> listtest = new List<Product>();

            //var result = listtest.First();            //  error becouse -> listtest  is null
            // var result = ProductList.Last();       //  error becouse -> listtest  is null


            //var result = listtest.FirstOrDefault();   // فاضيه listtest دي مش هتطلع ايرور هتطبعها فاضيه لو
            //var result = ProductList.LastOrDefault();


            //Console.WriteLine(result?.ProductName ?? " Not Found" );



            // ---------------- ( Fisrt in Deleget )------------------------ 

            //( product => product.UnitsInStock == 0); هتروج تجيب العنصر اللي بينطبق عليه الشرط و تطبعو 

            // var result = ProductList.First( product => product.UnitsInStock == 0);
            // var result = ProductList.Last( product => product.UnitsInStock == 0);

            //var result = listtest.FirstOrDefault(product => product.UnitsInStock == 0); 
            //var result = ProductList.LastOrDefault(product => product.UnitsInStock == 0);

            // Console.WriteLine(result);

            #endregion


            #region [ ElementAt , ElementAtOrDefault , Single , SingleOrDefault

            // index = 10 الي ال Element هيروح يجيب ال

            //var result = ProductList.ElementAt(10);

            //// فاضيه ProductList دي امانه اكتر عشان لو ال
            //var result = ProductList.ElementAtOrDefault(10);


            // // من الاخر هعمل كدا index = 10 لو عاوز اجيب ال

            //var result = ProductList.ElementAt(new Index(10, true));


            //Console.WriteLine(result);


            // ------------------- Single , SingleOrDefault --------------------


            // // Single -> فاضيه او لو فيها اكتر من عنصر واحد list لو ال Exception هتطلع 
            // // SingleOrDefault -> لو فيها اكتر من عنصر واحد Exception فاضيه لاكن هتطلع list لو ال null هتطلع 

            //List<Product> products = new List<Product>();

            // var result = products.Single();      // -> Exception
            // var result = ProductList.Single();     //  -> Exception

            /// ----------------- Single in Deleget -------------------------

            //product => product.UnitsInStock == 0  هتطلع ايرور لوفيه اكتر من عنصر بينطبق عليه الشرط دا

            //var result = ProductList.Single(product => product.UnitsInStock == 0);
            //var result = ProductList.SingleOrDefault(product => product.UnitsInStock == 0);



            //  var result = products.SingleOrDefault();    // -> error
            //  var result = ProductList.SingleOrDefault();     //  -> Exception



            //Console.WriteLine(result);




            #endregion


            #region  Element Operator With Query Expression [ Hybird Syntax ]

            // UnitsInStock == 0 يكون  product اول 

            //var result = (from product in ProductList
            //             where product.UnitsInStock == 0
            //             select product).FirstOrDefault();
            //Console.WriteLine(result);

            #endregion


            #endregion


            #region Aggregate Oprator -> [ Immediate Execution ]


            #region Count

            // var result = ProductList.Count;  // -> كلهم ProductList هتجيب عدد ال

            // UnitsInStock == 0 هتجيب عدد العناصر الي ال

            //  var result = ProductList.Count(Product => Product.UnitsInStock == 0);

            // var result = ProductList.LongCount();  // -> كلهم ProductList هتجيب عدد ال


            // Console.WriteLine(result);

            #endregion

            #region Max and Min 

            //// --------------- return single value ----------------

            //var result = ProductList.Max( product => product.UnitPrice);
            // var result = ProductList.Min(product => product.UnitPrice);


            //// --------------- [ MaxBy - MinBy ] ------------------

            //  // -------------- return row [ بترجع صف كامل ] -----------------

            //var result = ProductList.MaxBy( product => product.UnitPrice);
            // var result = ProductList.MinBy(product => product.UnitPrice);

            // Console.WriteLine(result);


            #endregion

            #region Sum and Avarege 

            //// ----------------- return Single Valuev [  بترجع القيمه فقط] ------------

            //var result = ProductList.Sum(Product => Product.UnitPrice);

            //var result = ProductList.Average(Product => Product.UnitPrice);

            //Console.WriteLine(result);

            #endregion

            #region Aggregate 

            //// ABI مهم اووي في ال

            //string[] names = ["Ali", "Ahmed", "Sayed", "Mahmoud"];

            //var result = names.Aggregate("Message" ,(str1 , str2) => $" {str1} {str2}");

            //Console.WriteLine(result);   //output => Message Ali Ahmed Sayed Mahmoud

            #endregion


            #endregion


            #region Casting Operator [  Immediate Execution ] 

            // var result = ProductList.Where(product => product.UnitsInStock == 0).ToList();
            //var result = ProductList.Where(product => product.UnitsInStock == 0).ToArray();

            //UnitsInStock == 0 بتاع ال ProductName و ProductID لو عاوز ال

            //var result = ProductList.Where(product => product.UnitsInStock == 0)
            //               .ToDictionary(x => x.ProductID , x => x.ProductName);

            //foreach (var product in result) 
            //    Console.WriteLine(product);


            // ---------------- OfType<int>() ----------------------

            //--------- بس اعمل اي ؟ int لو عاوز اجيب الحجات ال-------------

            //ArrayList arrayList = new ArrayList()
            //{
            //    "Ali",
            //    "Ahmed",
            //    20,
            //    30,
            //    "Sayed"

            //};

            //var integars = arrayList.OfType<int>();

            //foreach (int item in integars)
            //    Console.WriteLine(item);

            // ------------// بس اعمل اي ؟ String لو عاوز اجيب الحجات ال


            //ArrayList arrayList = new ArrayList()
            //{
            //    "Ali",
            //    "Ahmed",
            //    20,
            //    30,
            //    "Sayed"

            //};

            //var stringes = arrayList.OfType<string>();

            //foreach (string item in stringes)
            //    Console.WriteLine(item);

            #endregion


            #region Generation Operators [ Deferred Exception ] 


            // ------ Range , Repeat , Empty --------

            /// range 
            //var result = Enumerable.Range(0, 100);      // 0 .. 99

            // Repeat 
            //var result = Enumerable.Repeat("Ahmed", 10); //   10  <-  Ahmed هيكرر اسم 


            // Empty 
            //var result = Enumerable.Empty<Product>();   // فاضيه

            //IEnumerable<Product> products = new List<Product>(); // زيها زي اللي فوق 



            //foreach (var item in result) 
            //    Console.WriteLine(item);

            #endregion


            #region Set Operator [ Union Family ] Deferred Exception

            //var seq01 = Enumerable.Range(0 , 100);  // 0 .. 99 
            //var seq02 = Enumerable.Range(50, 100);  // 50 .. 149 

            // ---------------- ( Union ) -> Rmove Duplications 

            // var result = seq01.Union(seq02);      // -> بيمسح التكرار


            //----------------- ( Concat ) -> Cannot Remve Duplications 

            // var result = seq01.Concat(seq01);  // بتجيب التكرار عادي بس لو جيت كتبت كدا في الاخر  

            //  var result = seq01.Concat(seq01).Distinct(); // بتمسح التكرار <- Distinct()


            // --------------------  ( Intersect ) ----------------------------
            // بتجيب المشترك بس

            //   var result = seq01.Intersect(seq02); 



            // --------------------  ( Except ) ----------------------------
            // هتجيب كل اللي موجود علي الشمال ومش موجود علي اليمين

            //  var result = seq01.Except(seq02);




            //foreach (var item in result) 
            //    Console.Write($"{item} , ");


            #endregion


            #region Quantifier Operator -> Return boolean 

            // -------------- Any()  ---------------

            //true واحد علي الاقل هترجع  element فيها  list لو ال
            // false فاضيه هيرجع list انما و ال
            //true بينطبق عليها الشرط؟ لو فسه هسرجع  element كدا معناها بقولو هل ؟ فيه  Deleget خدت Any لو ال


            //  bool flag = ProductList.Any();   // -> True 

            // bool flag = ProductList.Any( x => x.UnitsInStock == 0);  // => true




            // ------------ ( All ) --------------------------
            // true هترجع  Deleget بينطبق عليها الشرط اللي في ال element لو كل ال
            // true فاضيه بردو هترجع list لو ال
            // False غير كدا هترجع

            //  bool flag = ProductList.All(x => x.UnitsInStock >= 0);  // => True

            //  bool flag = ProductList.All(x => x.UnitsInStock >= 1110);  // => False



            //// ------------------- ( SquenceEqual ) ---------------
            //// True يكون متساوي و اول رقم يساوي اول رقم و تاني رقم يساوي تاني رقم و خكذا في الحاله دي هيرجع Lenghth لازم الارقام يبقي قد بعض يعني ال
            //// False غير كدا هيرجع 

            //var seq01 = Enumerable.Range(0, 100);  // 0 .. 99 
            //var seq02 = Enumerable.Range(50, 100);  // 50 .. 149 

            //bool flag = seq01.SequenceEqual(seq02);    // False




            // Console.WriteLine(flag);


            #endregion


            #region Zipping Operator - ZIP 

            //// هو اقل حاجه ب 3 char بتاخد الحجم بتاعها بناءنا علي اقل حاجه هنا زي ال
            //// مش شرط يكونو كلهم نفس التوع
            ////


            //string[] names = { "Ali", "Ahmed", "Aya", "Sayed" };
            //int[] numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9];
            //char[] chars = { 'A', 'B', 'C' };

            ////  var result = names.Zip(chars, numbers);   // => (Ali, A, 1)



            //// output فيه شكل تاني ليها لو عاوز اغير شكل ال

            //var result = names.Zip(numbers, (name, number) => $" Index = {number} , Name = {name}"); //  Index = 1 , Name = Ali

            //foreach (var c in result) 
            //    Console.WriteLine(c);

            #endregion


            #region Grouping Operator

            #region Get Products Grouping By Category



            //var result = ProductList.GroupBy( x => x.Category);


            //result = from product in ProductList
            //         group product by product.Category;



            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);
            //    foreach (var item2 in item)
            //        Console.WriteLine(item2);

            //    Console.WriteLine(" =================== ");
            //}




            #endregion


            #region Get Product in stock Grouping By Category


            //var result = ProductList.Where(product => product.UnitsInStock > 0)
            //                        .GroupBy(product => product.Category);


            //result = from product in ProductList
            //         where product.UnitsInStock > 0
            //         group product by product.Category;



            //foreach (var item in result )
            //{
            //    Console.WriteLine(item.Key);

            //    foreach(var item2 in item )
            //        Console.WriteLine(item2);


            //    Console.WriteLine(" ==================== ");
            //}

            #endregion


            #region Get Product in stock Grouping By Category That Contains More Than 10 Product

            //var result = ProductList.Where(product => product.UnitsInStock > 0)
            //                        .GroupBy(product => product.Category)
            //                        .Where(productGroup => productGroup.Count() > 10);


            //result = from product in ProductList
            //         where product.UnitsInStock > 0
            //         group product by product.Category
            //         into productGroup 
            //         where productGroup.Count() > 10
            //         select productGroup;


            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);

            //    foreach (var item2 in item)
            //        Console.WriteLine(item2);


            //    Console.WriteLine(" ==================== ");
            //}

            #endregion


            #region Get Category Name Of Product In Stock That Contains More Than 10 Product and Number Of Product In Each Category

            //var result = ProductList.Where(product => product.UnitsInStock > 0)
            //                        .GroupBy(product => product.Category)
            //                        .Where(productGroup => productGroup.Count() > 10)
            //                        .Select(productGroup => new
            //                        {
            //                            CategoryName = productGroup.Key,
            //                            Count = productGroup.Count()

            //                        });


            //result = from product in ProductList
            //         where product.UnitsInStock > 0
            //         group product by product.Category
            //         into productGroup 
            //         where productGroup.Count() > 10
            //         select  new
            //         {
            //          CategoryName = productGroup.Key,
            //            Count = productGroup.Count()

            //         };


            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}




            #endregion


            #endregion


            #region Partitioning Operator

            //  --------------------- Take , TakeLast -----------------------

            //// unitInstock == 0 لو عاوز اجيب اول و اخر اتنين


            //var result = ProductList.Where(product => product.UnitsInStock == 0).Take(2);

            //var result = ProductList.Where(product => product.UnitsInStock == 0).TakeLast(2);


            //foreach (var product in result) 
            //    Console.WriteLine(product);

            //  --------------------- Skip , SkipLast -----------------------

            //// unitInstock == 0 لو عاوز كل حاجه معادا اول و اخر اتنبن

            // var result = ProductList.Where(product => product.UnitsInStock == 0).Skip(2);

            //var result = ProductList.Where(product => product.UnitsInStock == 0).SkipLast(2);

            //foreach (var product in result)
            //    Console.WriteLine(product);




            // ----------------------- ( Pagination ) ---------------------------

            //int pageIndex = 1;
            //int pageSize = 7;

            //// و اخليها تساوي 2 و هكذا pageIndex كدا هيجيب اول 7 لو عاوز تاني 7 هروح اغير 

            //var result = ProductList.Skip((pageIndex - 1) * pageSize).Take(pageSize);

            //foreach ( var item in result )
            //    Console.WriteLine(item);




            //// -------------------- ( Take While ) ----------------------------------

            //// بتاعها index عاوز الارقام اللي اكبر من ال

            //int[] numbers = [5, 4, 1, 3, 9, 8, 6, 7, 2, 0];

            //// بتاعو في الحاله دي هيقف index  هيفضي شغال لحد ما يلاقي رقم اقل من ال

            //var result = numbers.TakeWhile((number , index) => number > index);

            //foreach (var number in result)
            //    Console.WriteLine(number);




            //// -------------------- ( Skip While ) ----------------------------------

            ////   عاوز اطبع من اول رقم يقبل القسمه علي 3 لحد الاخر

            //int[] numbers = [5, 4, 1, 3, 9, 8, 6, 7, 2, 0];

            ////  هيفضل شغال عادي لحد ما يلاقي رقم بيقبل القسمه علي 3 و هيطبع كل الارقام من اول الرقم دا لحد الاخر                 

            //var result = numbers.SkipWhile(number => number % 3 != 0 );   // => 3 .... 0

            //foreach (var number in result)
            //    Console.WriteLine(number);


            #endregion


            #region Let and Into [ valid with Query Syntax Only ] 

            // و اطبع اللي فيه اكتر من 3 حروف string.Empty عاوز استبدل الحروف المتحركه ب 

            List<string> names = ["Ahmed", "Ali", "Sally", "Mohamed", "Omar"];

            // --------------- into -------------------------

            //var result = from name in names
            //             select Regex.Replace(name, "[aoieuAOIEU]", string.Empty)
            //             into newname
            //             where newname.Length > 3
            //             select newname;


            // --------------- Let -------------------------

            //var result = from name in names
            //             let newname = Regex.Replace(name, "[aoieuAOIEU]", string.Empty)
            //             where newname.Length > 3
            //             select newname;


            // الاتنين زي بعض في الناتج عادي اتعامل ب اي واحده


            //foreach ( var name in result )
            //    Console.WriteLine(name);




            #endregion
        }
    }
}