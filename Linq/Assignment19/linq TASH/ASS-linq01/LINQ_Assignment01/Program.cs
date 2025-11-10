namespace LINQ_Assignment01
{
    internal class Program
    {

        static void Main(string[] args)
        {
            // Sample dictionary_english.txt content for demonstration
            string[] dictionaryWords = {
                "apple", "application", "apply", "appropriate", "approach", "area", "argue",
                "arm", "army", "around", "arrive", "art", "article", "artist", "as", "ask",
                "aspect", "assessment", "asset", "assign", "assist", "assume", "at", "attack",
                "attempt", "attend", "attention", "attitude", "attract", "audience", "author",
                "authority", "available", "average", "avoid", "away", "baby", "back", "bad",
                "bag", "balance", "ball", "bank", "bar", "base", "basic", "basis", "battle",
                "be", "beat", "beautiful", "because", "become", "bed", "bedroom", "beer",
                "before", "begin", "beginning", "behaviour", "behind", "belief", "believe",
                "benefit", "best", "better", "between", "beyond", "big", "bill", "billion"
            };

            Console.WriteLine("=== LINQ Assignment Solutions ===\n");

            #region LINQ - Restriction Operators

            Console.WriteLine("=== LINQ - Restriction Operators ===");

            // 1. Find all products that are out of stock
            Console.WriteLine("1. Products out of stock:");
            var outOfStockProducts = ListGenerators.ProductList.Where(p => p.UnitsInStock == 0);
            foreach (var product in outOfStockProducts)
            {
                Console.WriteLine($"   {product.ProductName} - Stock: {product.UnitsInStock}");
            }

            // 2. Find all products that are in stock and cost more than 3.00 per unit
            Console.WriteLine("\n2. Products in stock and cost more than 3.00:");
            var inStockExpensive = ListGenerators.ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);
            foreach (var product in inStockExpensive)
            {
                Console.WriteLine($"   {product.ProductName} - Price: {product.UnitPrice}, Stock: {product.UnitsInStock}");
            }

            // 3. Returns digits whose name is shorter than their value
            Console.WriteLine("\n3. Digits whose name is shorter than their value:");
            string[] digitNames = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var shortDigitNames = digitNames.Where((name, index) => name.Length < index);
            foreach (var name in shortDigitNames)
            {
                int index = Array.IndexOf(digitNames, name);
                Console.WriteLine($"   {name} (length: {name.Length}) < {index}");
            }

            #endregion

            #region LINQ - Element Operators

            Console.WriteLine("\n=== LINQ - Element Operators ===");

            // 1. Get first Product out of Stock
            Console.WriteLine("1. First product out of stock:");
            var firstOutOfStock = ListGenerators.ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine($"   {firstOutOfStock?.ProductName ?? "No product found"}");

            // 2. Return the first product whose Price > 1000, unless there is no match
            Console.WriteLine("\n2. First product with price > 1000:");
            var expensiveProduct = ListGenerators.ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine($"   {expensiveProduct?.ProductName ?? "No product found"}");

            // 3. Retrieve the second number greater than 5
            Console.WriteLine("\n3. Second number greater than 5:");
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondGreaterThan5 = numbers.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine($"   {secondGreaterThan5}");

            #endregion

            #region LINQ - Aggregate Operators

            Console.WriteLine("\n=== LINQ - Aggregate Operators ===");

            // 1. Count of odd numbers in array
            Console.WriteLine("1. Count of odd numbers:");
            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            int oddCount = arr.Count(n => n % 2 == 1);
            Console.WriteLine($"   {oddCount}");

            // 2. List of customers and how many orders each has
            Console.WriteLine("\n2. Customers and their order counts:");
            var customerOrderCounts = ListGenerators.CustomerList.Select(c => new
            {
                CustomerName = c.Name,
                OrderCount = c.Orders?.Length ?? 0
            });
            foreach (var customer in customerOrderCounts)
            {
                Console.WriteLine($"   {customer.CustomerName}: {customer.OrderCount} orders");
            }

            // 3. List of categories and how many products each has
            Console.WriteLine("\n3. Categories and product counts:");
            var categoryProductCounts = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() });
            foreach (var category in categoryProductCounts)
            {
                Console.WriteLine($"   {category.Category}: {category.Count} products");
            }

            // 4. Total of numbers in array
            Console.WriteLine("\n4. Total of numbers in array:");
            int total = arr.Sum();
            Console.WriteLine($"   {total}");

            // 5. Total number of characters of all words in dictionary
            Console.WriteLine("\n5. Total characters in dictionary words:");
            int totalChars = dictionaryWords.Sum(word => word.Length);
            Console.WriteLine($"   {totalChars}");

            // 6. Total units in stock for each product category
            Console.WriteLine("\n6. Total units in stock per category:");
            var categoryStockTotals = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, TotalStock = g.Sum(p => p.UnitsInStock) });
            foreach (var category in categoryStockTotals)
            {
                Console.WriteLine($"   {category.Category}: {category.TotalStock} units");
            }

            // 7. Length of shortest word in dictionary
            Console.WriteLine("\n7. Length of shortest word:");
            int shortestLength = dictionaryWords.Min(word => word.Length);
            Console.WriteLine($"   {shortestLength}");

            // 8. Cheapest price among each category's products
            Console.WriteLine("\n8. Cheapest price per category:");
            var cheapestPrices = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, MinPrice = g.Min(p => p.UnitPrice) });
            foreach (var category in cheapestPrices)
            {
                Console.WriteLine($"   {category.Category}: {category.MinPrice:C}");
            }

            // 9. Products with cheapest price in each category (Use Let)
            Console.WriteLine("\n9. Products with cheapest price per category:");
            var cheapestProducts = from p in ListGenerators.ProductList
                                   group p by p.Category into categoryGroup
                                   let minPrice = categoryGroup.Min(p => p.UnitPrice)
                                   from product in categoryGroup
                                   where product.UnitPrice == minPrice
                                   select new { product.Category, product.ProductName, product.UnitPrice };
            foreach (var product in cheapestProducts)
            {
                Console.WriteLine($"   {product.Category}: {product.ProductName} - {product.UnitPrice:C}");
            }

            // 10. Length of longest word in dictionary
            Console.WriteLine("\n10. Length of longest word:");
            int longestLength = dictionaryWords.Max(word => word.Length);
            Console.WriteLine($"   {longestLength}");

            // 11. Most expensive price among each category's products
            Console.WriteLine("\n11. Most expensive price per category:");
            var expensivePrices = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, MaxPrice = g.Max(p => p.UnitPrice) });
            foreach (var category in expensivePrices)
            {
                Console.WriteLine($"   {category.Category}: {category.MaxPrice:C}");
            }

            // 12. Products with most expensive price in each category
            Console.WriteLine("\n12. Most expensive products per category:");
            var mostExpensiveProducts = from p in ListGenerators.ProductList
                                        group p by p.Category into categoryGroup
                                        let maxPrice = categoryGroup.Max(p => p.UnitPrice)
                                        from product in categoryGroup
                                        where product.UnitPrice == maxPrice
                                        select new { product.Category, product.ProductName, product.UnitPrice };
            foreach (var product in mostExpensiveProducts)
            {
                Console.WriteLine($"   {product.Category}: {product.ProductName} - {product.UnitPrice:C}");
            }

            // 13. Average length of words in dictionary
            Console.WriteLine("\n13. Average length of words in dictionary:");
            double avgLength = dictionaryWords.Average(word => word.Length);
            Console.WriteLine($"   {avgLength:F2}");

            // 14. Average price of each category's products
            Console.WriteLine("\n14. Average price per category:");
            var avgPrices = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, AvgPrice = g.Average(p => p.UnitPrice) });
            foreach (var category in avgPrices)
            {
                Console.WriteLine($"   {category.Category}: {category.AvgPrice:C}");
            }

            #endregion

            #region LINQ - Ordering Operators

            Console.WriteLine("\n=== LINQ - Ordering Operators ===");

            // 1. Sort a list of products by name
            Console.WriteLine("1. Products sorted by name:");
            var sortedByName = ListGenerators.ProductList.OrderBy(p => p.ProductName).Take(5);
            foreach (var product in sortedByName)
            {
                Console.WriteLine($"   {product.ProductName}");
            }

            // 2. Case-insensitive sort of words in array
            Console.WriteLine("\n2. Case-insensitive sort of words:");
            string[] wordsArray = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var sortedWords = wordsArray.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            foreach (var word in sortedWords)
            {
                Console.WriteLine($"   {word}");
            }

            // 3. Sort products by units in stock from highest to lowest
            Console.WriteLine("\n3. Products sorted by stock (highest to lowest):");
            var sortedByStock = ListGenerators.ProductList.OrderByDescending(p => p.UnitsInStock).Take(5);
            foreach (var product in sortedByStock)
            {
                Console.WriteLine($"   {product.ProductName}: {product.UnitsInStock} units");
            }

            // 4. Sort digits by length of name, then alphabetically
            Console.WriteLine("\n4. Digits sorted by name length, then alphabetically:");
            var sortedDigits = digitNames.OrderBy(name => name.Length).ThenBy(name => name);
            foreach (var name in sortedDigits)
            {
                Console.WriteLine($"   {name} (length: {name.Length})");
            }

            // 5. Sort by word length then case-insensitive
            Console.WriteLine("\n5. Words sorted by length, then case-insensitive:");
            var sortedByLengthThenAlpha = wordsArray.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
            foreach (var word in sortedByLengthThenAlpha)
            {
                Console.WriteLine($"   {word} (length: {word.Length})");
            }

            // 6. Sort products by category, then by unit price (highest to lowest)
            Console.WriteLine("\n6. Products sorted by category, then price (highest to lowest):");
            var sortedByCategoryThenPrice = ListGenerators.ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice)
                .Take(10);
            foreach (var product in sortedByCategoryThenPrice)
            {
                Console.WriteLine($"   {product.Category}: {product.ProductName} - {product.UnitPrice:C}");
            }

            // 7. Sort by word length then case-insensitive descending
            Console.WriteLine("\n7. Words sorted by length, then case-insensitive descending:");
            var sortedByLengthThenDescAlpha = wordsArray
                .OrderBy(w => w.Length)
                .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
            foreach (var word in sortedByLengthThenDescAlpha)
            {
                Console.WriteLine($"   {word} (length: {word.Length})");
            }

            // 8. Create list of digits whose second letter is 'i', reversed
            Console.WriteLine("\n8. Digits with second letter 'i', reversed order:");
            var digitsWithSecondI = digitNames
                .Where(name => name.Length > 1 && name[1] == 'i')
                .Reverse();
            foreach (var name in digitsWithSecondI)
            {
                Console.WriteLine($"   {name}");
            }

            #endregion

            #region LINQ - Transformation Operators

            Console.WriteLine("\n=== LINQ - Transformation Operators ===");

            // 1. Sequence of just product names
            Console.WriteLine("1. Product names:");
            var productNames = ListGenerators.ProductList.Select(p => p.ProductName).Take(5);
            foreach (var name in productNames)
            {
                Console.WriteLine($"   {name}");
            }

            // 2. Uppercase and lowercase versions of each word
            Console.WriteLine("\n2. Uppercase and lowercase versions:");
            string[] transformWords = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var upperLowerWords = transformWords.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            foreach (var word in upperLowerWords)
            {
                Console.WriteLine($"   Upper: {word.Upper}, Lower: {word.Lower}");
            }

            // 3. Product properties with UnitPrice renamed to Price
            Console.WriteLine("\n3. Product properties with renamed Price:");
            var renamedProducts = ListGenerators.ProductList
                .Select(p => new { p.ProductID, p.ProductName, p.Category, Price = p.UnitPrice, p.UnitsInStock })
                .Take(5);
            foreach (var product in renamedProducts)
            {
                Console.WriteLine($"   {product.ProductName}: {product.Price:C}");
            }

            // 4. Determine if array values match their positions
            Console.WriteLine("\n4. Numbers matching their position:");
            int[] positionArray = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var positionCheck = positionArray.Select((number, index) => new
            {
                Number = number,
                InPlace = number == index
            });
            foreach (var item in positionCheck)
            {
                Console.WriteLine($"   {item.Number}: {item.InPlace}");
            }

            // 5. Pairs where numbersA < numbersB
            Console.WriteLine("\n5. Pairs where a < b:");
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };
            var pairs = from a in numbersA
                        from b in numbersB
                        where a < b
                        select new { A = a, B = b };
            foreach (var pair in pairs.Take(10)) // Show first 10 pairs
            {
                Console.WriteLine($"   {pair.A} is less than {pair.B}");
            }

            // 6. Orders where total < 500.00
            Console.WriteLine("\n6. Orders with total < 500:");
            var smallOrders = ListGenerators.CustomerList
                .SelectMany(c => c.Orders)
                .Where(o => o.Total < 500.00);
            foreach (var order in smallOrders)
            {
                Console.WriteLine($"   Order {order.Id}: {order.Total:C}");
            }

            // 7. Orders made in 1998 or later
            Console.WriteLine("\n7. Orders from 1998 or later:");
            var recentOrders = ListGenerators.CustomerList
                .SelectMany(c => c.Orders)
                .Where(o => o.OrderDate.Year >= 1998);
            foreach (var order in recentOrders)
            {
                Console.WriteLine($"   Order {order.Id}: {order.OrderDate.ToShortDateString()}");
            }

            #endregion

            #region LINQ - Partitioning Operators

            Console.WriteLine("\n=== LINQ - Partitioning Operators ===");

            // 1. First 3 orders from customers in Washington
            Console.WriteLine("1. First 3 orders from Washington customers:");
            var washingtonOrders = ListGenerators.CustomerList
                .Where(c => c.Region == "WA")
                .SelectMany(c => c.Orders)
                .Take(3);
            foreach (var order in washingtonOrders)
            {
                Console.WriteLine($"   Order {order.Id}: {order.Total:C}");
            }

            // 2. All but first 2 orders from Washington customers
            Console.WriteLine("\n2. All but first 2 orders from Washington customers:");
            var washingtonOrdersSkip2 = ListGenerators.CustomerList
                .Where(c => c.Region == "WA")
                .SelectMany(c => c.Orders)
                .Skip(2);
            foreach (var order in washingtonOrdersSkip2)
            {
                Console.WriteLine($"   Order {order.Id}: {order.Total:C}");
            }

            // 3. Elements until number < position
            Console.WriteLine("\n3. Elements until number < position:");
            int[] partitionNumbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var takeWhileResult = partitionNumbers.TakeWhile((n, index) => n >= index);
            foreach (var number in takeWhileResult)
            {
                Console.WriteLine($"   {number}");
            }

            // 4. Elements starting from first divisible by 3
            Console.WriteLine("\n4. Elements starting from first divisible by 3:");
            var skipWhileResult = partitionNumbers.SkipWhile(n => n % 3 != 0);
            foreach (var number in skipWhileResult)
            {
                Console.WriteLine($"   {number}");
            }

            // 5. Elements starting from first less than position
            Console.WriteLine("\n5. Elements starting from first less than position:");
            var skipWhileLessResult = partitionNumbers.SkipWhile((n, index) => n >= index);
            foreach (var number in skipWhileLessResult)
            {
                Console.WriteLine($"   {number}");
            }

            #endregion

            #region LINQ - Quantifiers

            Console.WriteLine("\n=== LINQ - Quantifiers ===");

            // 1. Any word contains 'ei'
            Console.WriteLine("1. Any word contains 'ei':");
            bool containsEI = dictionaryWords.Any(word => word.Contains("ei"));
            Console.WriteLine($"   {containsEI}");

            // 2. Categories with at least one out of stock product
            Console.WriteLine("\n2. Categories with at least one out of stock product:");
            var categoriesWithOutOfStock = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Where(g => g.Any(p => p.UnitsInStock == 0))
                .Select(g => new { Category = g.Key, Products = g.ToList() });
            foreach (var category in categoriesWithOutOfStock)
            {
                Console.WriteLine($"   {category.Category}");
            }

            // 3. Categories with all products in stock
            Console.WriteLine("\n3. Categories with all products in stock:");
            var categoriesAllInStock = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Where(g => g.All(p => p.UnitsInStock > 0))
                .Select(g => new { Category = g.Key, Products = g.ToList() });
            foreach (var category in categoriesAllInStock)
            {
                Console.WriteLine($"   {category.Category}");
            }

            #endregion

            Console.WriteLine("\n=== End of LINQ Assignment ===");
            Console.ReadLine();
        }
    }
}
  