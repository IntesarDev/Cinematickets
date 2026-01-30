import { useEffect } from "react";
import userManager from "../auth/auth-service";


const AuthCallbackPage = () => {
  useEffect(() => {
    userManager.signinRedirectCallback().then(() => {
      window.location.href = "/";
    });
  }, []);

  return <p>Signing you in...</p>;
};

export default AuthCallbackPage;
