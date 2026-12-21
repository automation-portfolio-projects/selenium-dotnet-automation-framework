namespace Gideon.Automation.Selenium.Domain.Login;

public class LoginContext(
	ILoginSteps loginSteps) : ILoginContext
{
	private readonly ILoginSteps _loginSteps = loginSteps;

	public void OpenAndLogin(UserInformation user)
	{
		_loginSteps.OpenLoginPage();
		Login(user);
	}

	private void Login(UserInformation user)
	{
		_loginSteps.SetEmail(user.Email);
		_loginSteps.SetPassword(user.Password);
		_loginSteps.Login();
	}
}
