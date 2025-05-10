import { UserManagerSettings } from "oidc-client-ts";

const authConfig: UserManagerSettings = {
  authority: "https://localhost:5001",
  client_id: "react-frontend-client",
  redirect_uri: "http://localhost:5173/callback",
  response_type: "code",
  scope: "openid profile cinematickets.movieshow.api.write roles",
  post_logout_redirect_uri: "http://localhost:5173/",
};

export default authConfig;
