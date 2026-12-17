using Microsoft.Data.Sqlite;
using Dapper;
using System.Data;

public static class DiscountCodeAccess
{
    public static List<DiscountCodeModel> GetAllDiscountCode()
    {
        using var connection = DatabaseInitializer.Connect();

        const string sql = @"SELECT DiscountCodeId,
                            DiscountCode,
                            Percentage,
                            ExpirationDate,
                            Status
                            FROM Discount_Code";

        List<DiscountCodeModel> discountCodes = connection.Query<DiscountCodeModel>(sql).ToList();
        return discountCodes;
    }

    public static DiscountCodeModel? GetDiscountCode(string code)
    {
        using var connection = DatabaseInitializer.Connect();

        const string sql = @"SELECT DiscountCodeId,
                            DiscountCode,
                            Percentage,
                            ExpirationDate,
                            Status
                            FROM Discount_Code
                            WHERE DiscountCode = @Code";

        DiscountCodeModel? discount = connection.QueryFirstOrDefault<DiscountCodeModel>(sql, new {Code = code});
        return discount;
    }

    public static void SaveDiscountCode(DiscountCodeModel discount)
    {
        using var connection = DatabaseInitializer.Connect();

        connection.Execute(@"INSERT INTO Discount_Code (DiscountCode, Percentage, ExpirationDate)
                            VALUES (@DiscountCode, @Percentage, @ExpirationDate)", 
                            new
                            {
                                discount.DiscountCode,
                                discount.Percentage,
                                discount.ExpirationDate
                            });
    }

    public static void SaveEditDiscountCode(DiscountCodeModel discount)
    {
        using var connection = DatabaseInitializer.Connect();

        connection.Execute(@"UPDATE Discount_Code
                            SET Percentage = @Percentage,
                            ExpirationDate = @ExpirationDate
                            WHERE DiscountCode = @DiscountCode
                            ", new 
                                {
                                    discount.Percentage, 
                                    discount.ExpirationDate,
                                    discount.DiscountCode
                                });
    }

    public static void DeactivateDiscountCode(string discountcode)
    {
        using var connection = DatabaseInitializer.Connect();

        connection.Execute(@"UPDATE Discount_Code 
                            SET Status = @Status 
                            WHERE DiscountCode = @Discountcode",
                            new
                            {
                                Status = "inactive",
                                Discountcode = discountcode
                            });
    }

    public static void ActivateDiscountCode(string discountcode)
    {
        using var connection = DatabaseInitializer.Connect();

        connection.Execute(@"UPDATE Discount_Code 
                            SET Status = @Status 
                            WHERE DiscountCode = @Discountcode",
                            new
                            {
                                Status = "active",
                                Discountcode = discountcode
                            });
    }
}