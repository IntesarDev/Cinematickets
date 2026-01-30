import { useEffect } from "react";
import userManager from "../auth/auth-service";

const CallbackPage = () => {
  useEffect(() => {
    userManager.signinRedirectCallback().then(() => {
      window.location.href = "/";
    });
  }, []);

  return <div>Logging in...</div>;
};

export default CallbackPage;
