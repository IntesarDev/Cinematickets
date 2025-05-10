import { UserManager, WebStorageStateStore } from "oidc-client-ts";
import authConfig from "./auth-config";

const userManager = new UserManager({
  ...authConfig,
  userStore: new WebStorageStateStore({ store: window.localStorage }),
});

export default userManager;
