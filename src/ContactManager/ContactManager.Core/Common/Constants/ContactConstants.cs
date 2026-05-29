namespace ContactManager.Core.Common.Constants;

public static class ContactConstants
{
	public const int NameMaxLength = 50;
	public static readonly string NameMaxLengthErrorMessage = $"Максимальная длина {NameMaxLength}";

	public const int JobTitleMaxLength = 100;
	public static readonly string JobTitleMaxLengthErrorMessage = $"Максимальная длина {JobTitleMaxLength}";

	public const int MobilePhoneMaxLength = 20;
	public static readonly string MobilePhoneMaxLengthErrorMessage = $"Максимальная длина {MobilePhoneMaxLength}";
	public const string MobilePhonePattern = "^\\+\\d+$";
	public const string MobilePhoneWrongPatternMessage = "Неверный формат номера";
	public const string ContactWithThisMobilePhoneAlreadyExists = "Контакт с данным номером уже существует";

	public const string BirthDateGreaterThanNowErrorMessage = "Дата рождения не может быть позже текущей даты";

	public const string NotEmptyFieldErrorMessage = "Заполните поле";
}
