

public class AccountSettingsLogic
{
    private const string DateFormat = "yyyy-MM-dd";
    private const int MinimumAge = 18;

    public UserModel? GetUserDetails(AccountModel account)
    {
        return UserAccess.GetById(account.UserId);
    }


    public string? ValidateField(AccountSettingsField field, string newValue, DateTime today)
    {
        switch (field)
        {
            case AccountSettingsField.FirstName:
                return ValidateName("First name", newValue);
            case AccountSettingsField.LastName:
                return ValidateName("Last name", newValue);
            case AccountSettingsField.Phone:
                return ValidatePhone(newValue);
            case AccountSettingsField.DateOfBirth:
                return ValidateDateOfBirth(newValue, today);
            default:
                return "This field can't be changed.";
        }
    }


    public bool UpdateField(AccountModel account, AccountSettingsField field, string newValue)
    {
        if (ValidateField(field, newValue, DateTime.Today) != null)
            return false;

        UserModel? user = UserAccess.GetById(account.UserId);
        if (user == null)
            return false;

        newValue = newValue.Trim();

        switch (field)
        {
            case AccountSettingsField.FirstName:
                user.FirstName = newValue;
                account.FirstName = newValue;
                break;
            case AccountSettingsField.LastName:
                user.LastName = newValue;
                account.LastName = newValue;
                break;
            case AccountSettingsField.Phone:
                user.Phone = newValue;
                break;
            case AccountSettingsField.DateOfBirth:
                user.DateOfBirth = DateTime.ParseExact(newValue, DateFormat, null);
                break;
        }

        UserAccess.Update(user);
        return true;
    }

    public bool CheckCurrentPassword(AccountModel account, string currentPassword)
    {
        AccountModel? storedAccount = AccountsAccess.GetById(account.Id);
        return storedAccount != null && storedAccount.Password == currentPassword;
    }


    public List<string> ValidateNewPassword(string newPassword, string repeatedPassword)
    {
        List<string> errors = new List<string>();

        if (!AccountsLogic.ValidatePassword(newPassword))
            errors.Add("The new password does not meet the password requirements.");
        if (newPassword != repeatedPassword)
            errors.Add("The two new passwords do not match.");

        return errors;
    }

    public bool ChangePassword(AccountModel account, string currentPassword, string newPassword, string repeatedPassword)
    {
        if (!CheckCurrentPassword(account, currentPassword))
            return false;
        if (ValidateNewPassword(newPassword, repeatedPassword).Count > 0)
            return false;

        AccountModel? storedAccount = AccountsAccess.GetById(account.Id);
        if (storedAccount == null)
            return false;

        storedAccount.Password = newPassword;
        AccountsAccess.Update(storedAccount);
        account.Password = newPassword;
        return true;
    }

    private string? ValidateName(string label, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return $"{label} can't be empty.";


        if (!GuestValidator.IsValidName(name.Trim()))
            return $"{label} must be 2 to 40 letters, without spaces, numbers or symbols.";

        return null;
    }

    private string? ValidatePhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return "Phone number can't be empty.";

        return null;
    }

    private string? ValidateDateOfBirth(string input, DateTime today)
    {
        if (!DateTime.TryParseExact(input?.Trim(), DateFormat, null, System.Globalization.DateTimeStyles.None, out DateTime dateOfBirth))
            return "Date of birth must be a valid date in the format yyyy-MM-dd.";

        if (dateOfBirth.Date > today.Date)
            return "Date of birth can't be in the future.";

        if (dateOfBirth.Date > today.Date.AddYears(-MinimumAge))
            return $"You must be at least {MinimumAge} years old.";

        return null;
    }
}
