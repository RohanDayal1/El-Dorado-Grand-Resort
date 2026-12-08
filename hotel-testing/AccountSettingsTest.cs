namespace HotelTesting;


[TestClass]
public class AccountSettingsTest
{
    private readonly AccountSettingsLogic logic = new AccountSettingsLogic();
    private readonly DateTime today = new DateTime(2026, 12, 7);


    [DataTestMethod]
    [DataRow("John")]
    [DataRow("Al")]
    [DataRow("Emma")]
    public void ValidateField_ValidName_NoError(string name)
    {
        Assert.IsNull(logic.ValidateField(AccountSettingsField.FirstName, name, today));
        Assert.IsNull(logic.ValidateField(AccountSettingsField.LastName, name, today));
    }


    [DataTestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void ValidateField_EmptyName_Error(string name)
    {
        Assert.IsNotNull(logic.ValidateField(AccountSettingsField.FirstName, name, today));
        Assert.IsNotNull(logic.ValidateField(AccountSettingsField.LastName, name, today));
    }


    [DataTestMethod]
    [DataRow("J")]
    [DataRow("John1")]
    [DataRow("J@hn")]
    public void ValidateField_InvalidName_Error(string name)
    {
        Assert.IsNotNull(logic.ValidateField(AccountSettingsField.FirstName, name, today));
    }

    [TestMethod]
    public void ValidateField_PhoneFilledIn_NoError()
    {
        Assert.IsNull(logic.ValidateField(AccountSettingsField.Phone, "0612345678", today));
    }


    [DataTestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void ValidateField_EmptyPhone_Error(string phone)
    {
        Assert.IsNotNull(logic.ValidateField(AccountSettingsField.Phone, phone, today));
    }


    [DataTestMethod]
    [DataRow("2008-12-07")]
    [DataRow("1990-05-20")]
    public void ValidateField_AdultDateOfBirth_NoError(string dateOfBirth)
    {
        Assert.IsNull(logic.ValidateField(AccountSettingsField.DateOfBirth, dateOfBirth, today));
    }


    [DataTestMethod]
    [DataRow("2027-01-01")]
    [DataRow("2008-12-08")]
    [DataRow("07-12-1990")]
    [DataRow("not a date")]
    [DataRow("")]
    public void ValidateField_InvalidDateOfBirth_Error(string dateOfBirth)
    {
        Assert.IsNotNull(logic.ValidateField(AccountSettingsField.DateOfBirth, dateOfBirth, today));
    }


    [TestMethod]
    public void ValidateNewPassword_ValidAndMatching_NoErrors()
    {
        List<string> errors = logic.ValidateNewPassword("Welkom123!", "Welkom123!");

        Assert.AreEqual(0, errors.Count);
    }


    [DataTestMethod]
    [DataRow("Ab1!")]
    [DataRow("welkom123!")]
    [DataRow("Welkom!!!!")]
    [DataRow("Welkom1234")]
    public void ValidateNewPassword_BreaksRules_Error(string password)
    {
        List<string> errors = logic.ValidateNewPassword(password, password);

        Assert.AreEqual(1, errors.Count);
    }


    [TestMethod]
    public void ValidateNewPassword_NotMatching_Error()
    {
        List<string> errors = logic.ValidateNewPassword("Welkom123!", "Welkom123?");

        Assert.AreEqual(1, errors.Count);
    }
}
