namespace Gideon.Automation.Selenium.Domain.Login;

public record UserInformation(string Email, string Password);

public interface ILoginContext
{
	void OpenAndLogin(UserInformation user);
}

public interface ILoginSteps
{
	void OpenLoginPage();
	void SetEmail(string email);
	void SetPassword(string password);
	void Login();
}
