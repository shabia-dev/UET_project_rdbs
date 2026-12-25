-- Run these in SQL Server Management Studio after the application has created the database.
-- 1. Recent orders
SELECT TOP 20 Id, CustomerName, OrderType, Status, CreatedAt, Total
FROM Orders
ORDER BY CreatedAt DESC;

-- 2. Revenue by day (last 7 days)
SELECT CAST(CreatedAt AS date) AS OrderDate, SUM(Total) AS DailyRevenue, COUNT(*) AS OrderCount
FROM Orders
WHERE CreatedAt >= DATEADD(day, -6, CAST(GETDATE() AS date))
  AND Status <> 'Cancelled'
GROUP BY CAST(CreatedAt AS date)
ORDER BY OrderDate;

-- 3. Best-selling menu items
SELECT m.Name, SUM(oi.Quantity) AS QuantitySold,
       SUM(oi.Quantity * oi.UnitPrice) AS SalesRevenue
FROM OrderItems oi
INNER JOIN MenuItems m ON m.Id = oi.MenuItemId
GROUP BY m.Name
ORDER BY QuantitySold DESC;

-- 4. Ingredients that need replenishment
SELECT Name, QuantityInStock, ReorderLevel, Unit
FROM Ingredients
WHERE QuantityInStock <= ReorderLevel
ORDER BY Name;
