import userManager from "../auth/auth-service";

const LoginButton = () => {
  const handleLogin = () => {
    userManager.signinRedirect();
  };

  return <button onClick={handleLogin}>Login</button>;
};

export default LoginButton;
