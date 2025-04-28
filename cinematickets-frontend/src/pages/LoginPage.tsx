import { useState } from "react";

const LoginPage = () => {
  const [isRegistering, setIsRegistering] = useState(false);

  return (
    <div className="max-w-md mx-auto mt-8 p-6 border rounded shadow-md">
      <h2 className="text-2xl font-bold mb-4 text-center">
        {isRegistering ? "Register" : "Login"}
      </h2>

      <form className="space-y-4">
        {isRegistering && (
          <div>
            <label className="block mb-1">Name</label>
            <input
              type="text"
              className="w-full border px-3 py-2 rounded"
              placeholder="Enter your name"
            />
          </div>
        )}
        <div>
          <label className="block mb-1">Email</label>
          <input
            type="email"
            className="w-full border px-3 py-2 rounded"
            placeholder="Enter your email"
          />
        </div>
        <div>
          <label className="block mb-1">Password</label>
          <input
            type="password"
            className="w-full border px-3 py-2 rounded"
            placeholder="Enter your password"
          />
        </div>

        {isRegistering && (
          <div>
            <label className="block mb-1">Confirm Password</label>
            <input
              type="password"
              className="w-full border px-3 py-2 rounded"
              placeholder="Confirm your password"
            />
          </div>
        )}

        <button
          type="submit"
          className="w-full bg-blue-600 text-white py-2 rounded hover:bg-blue-700 font-bold"
        >
          {isRegistering ? "Register" : "Login"}
        </button>
      </form>

      {/* زر التبديل بين تسجيل الدخول وتسجيل حساب */}
      <div className="text-center mt-4">
        {isRegistering ? (
          <p className="text-gray-600">
            Already have an account?{" "}
            <button
              onClick={() => setIsRegistering(false)}
              className="text-blue-600 hover:underline font-semibold"
            >
              Login
            </button>
          </p>
        ) : (
          <p className="text-gray-600">
            Don't have an account?{" "}
            <button
              onClick={() => setIsRegistering(true)}
              className="text-blue-600 hover:underline font-semibold"
            >
              Register
            </button>
          </p>
        )}
      </div>
    </div>
  );
};

export default LoginPage;
