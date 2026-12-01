namespace HotelTesting;

[TestClass]
public class GuestValidatorTest
{

    // H1: All guest details are valid.
    [DataTestMethod]
    [DataRow("John", "Smith", "john@gmail.com", "0612345678", 25)]
    [DataRow("Emma", "Brown", "emma@hotmail.com", "0687654321", 30)]
    [DataRow("David", "Jones", "david@outlook.com", "0611223344", 40)]
    [DataRow("Sarah", "Wilson", "sarah@gmail.com", "0698765432", 18)]
    public void ValidateGuestDetails_ValidDetails_NoErrors(string firstName, string lastName, string email, string phone, int age)
    {
        UserModel user = new UserModel(firstName, lastName, email, phone, DateTime.Today.AddYears(-age));

        var errors = GuestValidator.ValidateGuestDetails(user, DateTime.Today);

        Assert.AreEqual(0, errors.Count);
    }

    // H2: A person who is at least 18 years old can make a reservation.
    [DataTestMethod]
    [DataRow(18)]
    [DataRow(25)]
    [DataRow(40)]
    [DataRow(65)]
    public void ValidateGuestDetails_ValidAge_NoErrors(int age)
    {
        UserModel user = new UserModel("John", "Smith", "john@gmail.com", "0612345678", DateTime.Today.AddYears(-age));

        var errors = GuestValidator.ValidateGuestDetails(user, DateTime.Today);

        Assert.AreEqual(0, errors.Count);
    }

    // H3: Valid combinations of adults and children.
    [DataTestMethod]
    [DataRow(1, 0)]
    [DataRow(2, 3)]
    [DataRow(4, 0)]
    [DataRow(2, 1)]
    public void ValidateGuestCount_ValidGuestCount_NoErrors(int adults, int children)
    {
        var errors = GuestValidator.ValidateGuestCount(adults, children);

        Assert.AreEqual(0, errors.Count);
    }

    // S1: First name is required.
    [DataTestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void ValidateGuestDetails_EmptyFirstName_FirstNameRequired(string firstName)
    {
        UserModel user = new UserModel(firstName, "Smith", "john@gmail.com", "0612345678", DateTime.Today.AddYears(-25));

        var errors = GuestValidator.ValidateGuestDetails(user, DateTime.Today);

        Assert.AreEqual(GuestDetailsErrors.FirstNameRequired, errors[0]);
        Assert.AreEqual(1, errors.Count);
    }

    // S2: First name must contain only letters and be between 2 and 40 characters.
    [DataTestMethod]
    [DataRow("J")]
    [DataRow("John123")]
    [DataRow("John!")]
    [DataRow("JonathanJonathanJonathanJonathanJonathann")]
    public void ValidateGuestDetails_InvalidFirstName_FirstNameInvalid(string firstName)
    {
        UserModel user = new UserModel(firstName, "Smith", "john@gmail.com", "0612345678", DateTime.Today.AddYears(-25));

        var errors = GuestValidator.ValidateGuestDetails(user, DateTime.Today);

        Assert.AreEqual(GuestDetailsErrors.FirstNameInvalid, errors[0]);
        Assert.AreEqual(1, errors.Count);
    }

    // S3: Last name is required.
    [DataTestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void ValidateGuestDetails_EmptyLastName_LastNameRequired(string lastName)
    {
        UserModel user = new UserModel("John", lastName, "john@gmail.com", "0612345678", DateTime.Today.AddYears(-25));

        var errors = GuestValidator.ValidateGuestDetails(user, DateTime.Today);

        Assert.AreEqual(GuestDetailsErrors.LastNameRequired, errors[0]);
        Assert.AreEqual(1, errors.Count);
    }

    // S4: Last name must contain only letters and be between 2 and 40 characters.
    [DataTestMethod]
    [DataRow("S")]
    [DataRow("Smith123")]
    [DataRow("Smith!")]
    [DataRow("SmithSmithSmithSmithSmithSmithSmithSmithh")]
    public void ValidateGuestDetails_InvalidLastName_LastNameInvalid(string lastName)
    {
        UserModel user = new UserModel("John", lastName, "john@gmail.com", "0612345678", DateTime.Today.AddYears(-25));

        var errors = GuestValidator.ValidateGuestDetails(user, DateTime.Today);

        Assert.AreEqual(GuestDetailsErrors.LastNameInvalid, errors[0]);
        Assert.AreEqual(1, errors.Count);
    }

    // S5: Email address must be valid.
    [DataTestMethod]
    [DataRow("invalid-email")]
    [DataRow("john@")]
    [DataRow("john smith@gmail.com")]
    [DataRow("")]
    public void ValidateGuestDetails_InvalidEmail_InvalidEmail(string email)
    {
        UserModel user = new UserModel("John", "Smith", email, "0612345678", DateTime.Today.AddYears(-25));

        var errors = GuestValidator.ValidateGuestDetails(user, DateTime.Today);

        Assert.AreEqual(GuestDetailsErrors.InvalidEmail, errors[0]);
        Assert.AreEqual(1, errors.Count);
    }

    // S6: Phone number is required.
    [DataTestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void ValidateGuestDetails_EmptyPhone_PhoneRequired(string phone)
    {
        UserModel user = new UserModel("John", "Smith", "john@gmail.com", phone, DateTime.Today.AddYears(-25));

        var errors = GuestValidator.ValidateGuestDetails(user, DateTime.Today);

        Assert.AreEqual(GuestDetailsErrors.PhoneRequired, errors[0]);
        Assert.AreEqual(1, errors.Count);
    }

    // S7: Date of birth is required.
    [TestMethod]
    public void ValidateGuestDetails_MissingDateOfBirth_DateOfBirthRequired()
    {
        UserModel user = new UserModel
        {
            FirstName = "John",
            LastName = "Smith",
            Email = "john@gmail.com",
            Phone = "0612345678",
            DateOfBirth = null
        };

        var errors = GuestValidator.ValidateGuestDetails(user, DateTime.Today);

        Assert.AreEqual(GuestDetailsErrors.DateOfBirthRequired, errors[0]);
        Assert.AreEqual(1, errors.Count);
    }

    // S8: Date of birth cannot be in the future.
    [DataTestMethod]
    [DataRow(1)]
    [DataRow(30)]
    [DataRow(365)]
    public void ValidateGuestDetails_FutureDateOfBirth_DateOfBirthInFuture(int days)
    {
        UserModel user = new UserModel("John", "Smith", "john@gmail.com", "0612345678", DateTime.Today.AddDays(days));

        var errors = GuestValidator.ValidateGuestDetails(user, DateTime.Today);

        Assert.AreEqual(GuestDetailsErrors.DateOfBirthInFuture, errors[0]);
        Assert.AreEqual(1, errors.Count);
    }

    // S9: Booker must be at least 18 years old.
    [DataTestMethod]
    [DataRow(17)]
    [DataRow(16)]
    [DataRow(10)]
    public void ValidateGuestDetails_Under18_BookerUnder18(int age)
    {
        UserModel user = new UserModel("John", "Smith", "john@gmail.com", "0612345678", DateTime.Today.AddYears(-age));

        var errors = GuestValidator.ValidateGuestDetails(user, DateTime.Today);

        Assert.AreEqual(GuestDetailsErrors.BookerUnder18, errors[0]);
        Assert.AreEqual(1, errors.Count);
    }

    // S10: A reservation must have at least one adult.
    [DataTestMethod]
    [DataRow(0, 2)]
    [DataRow(0, 0)]
    [DataRow(-1, 2)]
    public void ValidateGuestCount_NoAdults_NoAdultsError(int adults, int children)
    {
        var errors = GuestValidator.ValidateGuestCount(adults, children);

        Assert.AreEqual(GuestCountErrors.NoAdults, errors[0]);
        Assert.AreEqual(1, errors.Count);
    }

    // S11: Number of children cannot be negative.
    [DataTestMethod]
    [DataRow(2, -1)]
    [DataRow(2, -5)]
    [DataRow(1, -2)]
    public void ValidateGuestCount_NegativeChildren_NegativeChildrenError(int adults, int children)
    {
        var errors = GuestValidator.ValidateGuestCount(adults, children);

        Assert.AreEqual(GuestCountErrors.NegativeChildren, errors[0]);
        Assert.AreEqual(1, errors.Count);
    }
}