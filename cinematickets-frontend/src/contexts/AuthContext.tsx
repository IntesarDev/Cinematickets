import {
  createContext,
  useContext,
  useEffect,
  useState,
  ReactNode,
} from "react";
import userManager from "../auth/auth-service";

type AuthContextType = {
  userName: string | null;
  role: string | null;
  isAuthenticated: boolean;
};

const AuthContext = createContext<AuthContextType>({
  userName: null,
  role: null,
  isAuthenticated: false,
});

type CustomClaims = {
  name?: string;
  preferred_username?: string;
  given_name?: string;
  role?: string;
  UserRoleType?: string;
};

export const AuthProvider = ({ children }: { children: ReactNode }) => {
  const [userName, setUserName] = useState<string | null>(null);
  const [role, setRole] = useState<string | null>(null);
  const [isAuthenticated, setIsAuthenticated] = useState(false);

  useEffect(() => {
    userManager.getUser().then((user) => {
      if (user && !user.expired) {
        const profile = user.profile as CustomClaims;
        

        // 🧾 طباعة كاملة للمستخدم
        console.log("🧾 Full user object:", user);
        // 🔐 طباعة الـ claims داخل التوكن
        console.log("🔐 User claims:", profile);

        const extractedName =
          profile.name ||
          profile.preferred_username ||
          profile.given_name ||
          null;

        const extractedRole = profile.role || profile.UserRoleType || null;

        setUserName(extractedName);
        setRole(extractedRole);
        setIsAuthenticated(true);
      } else {
        console.log("❌ No valid user or token expired");
      }
    });
  }, []);

  return (
    <AuthContext.Provider value={{ userName, role, isAuthenticated }}>
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => useContext(AuthContext);
