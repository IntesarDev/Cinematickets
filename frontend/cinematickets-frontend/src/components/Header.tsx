import { Link } from "react-router-dom";
import { useAuth } from "../contexts/AuthContext";
import userManager from "../auth/auth-service";

const Header = () => {
  const { userName, role, isAuthenticated } = useAuth();

  const handleLogin = () => {
    userManager.signinRedirect();
  };

  const handleLogout = () => {
    userManager.signoutRedirect();
  };

  return (
    <header className="bg-blue-600 text-white py-4">
      <div className="container mx-auto flex items-center justify-between px-4">
        {/* يسار */}
        <div className="flex items-center space-x-6">
          <Link to="/" className="hover:underline text-lg">
            Home
          </Link>
          {role === "Admin" && (
            <Link to="/admin" className="hover:underline text-lg">
              Admin Panel
            </Link>
          )}
        </div>

        {/* وسط */}
        <div className="text-2xl font-bold text-center flex-1">MovieBooking</div>

        {/* يمين */}
        <div className="flex items-center space-x-4">
          {isAuthenticated ? (
            <>
              <span className="font-semibold">{userName}</span>
              <button onClick={handleLogout} className="hover:underline text-lg">
                Logout
              </button>
            </>
          ) : (
            <button onClick={handleLogin} className="hover:underline text-lg">
              Login
            </button>
          )}
        </div>
      </div>
    </header>
  );
};

export default Header;
