import { Link } from "react-router-dom";
import { useState } from "react";

const Header = () => {
  // حالة وهمية لتجربة تسجيل الدخول (غيّرها حسب التطبيق الحقيقي)
  const [user, setUser] = useState<{ name: string } | null>(null);

  return (
    <header className="bg-blue-600 text-white py-4">
      <div className="container mx-auto flex items-center justify-between px-4">
        {/* يسار */}
        <div className="flex items-center space-x-6">
          <Link to="/" className="hover:underline text-lg">
            Home
          </Link>
          <Link to="/shows" className="hover:underline text-lg">
            Shows
          </Link>
        </div>

        {/* وسط */}
        <div className="text-2xl font-bold text-center flex-1">
          MovieBooking
        </div>

        {/* يمين */}
        <div>
          {user ? (
            <span className="text-lg font-semibold">{user.name}</span>
          ) : (
            <Link to="/login" className="hover:underline text-lg">
              Login
            </Link>
          )}
        </div>
      </div>
    </header>
  );
};

export default Header;
